using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.Rendering;										   
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Orders;
using Nop.Web.CustomCode.Factories;
using Nop.Web.CustomCode.Pdf;

namespace Nop.Web.CustomCode.Controllers
{
    /// <summary>
    /// Storefront cart controller for the custom UI. Registered against the
    /// "/cart" route at higher priority than the core ShoppingCartController
    /// (see Infrastructure/RouteProvider.cs) - the core controller and its
    /// views remain completely untouched on disk.
    /// </summary>
    public partial class CustomShoppingCartController : Controller
    {
        #region Fields

        private readonly ICustomCartModelFactory _customCartModelFactory;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly IPdfService _pdfService;
        private readonly IOrderTotalCalculationService _orderTotalCalculationService;
        private readonly ILocalizationService _localizationService;
        private readonly ICustomerService _customerService;
		private readonly ICompositeViewEngine _viewEngine;
        private readonly ITempDataProvider _tempDataProvider;
        											  
        #endregion

        #region Ctor
        public CustomShoppingCartController(
           ICustomCartModelFactory customCartModelFactory,
           IShoppingCartService shoppingCartService,
           IWorkContext workContext,
           IStoreContext storeContext,
           IPdfService pdfService,
           IOrderTotalCalculationService orderTotalCalculationService,
           ILocalizationService localizationService,
           ICustomerService customerService,
           ICompositeViewEngine viewEngine,
           ITempDataProvider tempDataProvider)
        {
            _customCartModelFactory = customCartModelFactory;
            _shoppingCartService = shoppingCartService;
            _workContext = workContext;
            _storeContext = storeContext;
            _pdfService = pdfService;
            _orderTotalCalculationService = orderTotalCalculationService;
            _localizationService = localizationService;
            _customerService = customerService;
				       _viewEngine = viewEngine;
            _tempDataProvider = tempDataProvider;					 
        }
        #endregion

        /// <summary>
        /// Renders a partial view to an HTML string, for building the
        /// multi-part JSON response SelectShippingOption returns (updated
        /// options list + updated order totals in one AJAX round trip).
        /// Local helper - no assumption is made about a pre-existing
        /// framework extension for this.
        /// </summary>
        private async Task<string> RenderPartialViewToStringAsync(string viewPath, object model)
        {
            ViewData.Model = model;

            await using var writer = new StringWriter();

            var viewResult = _viewEngine.GetView(executingFilePath: null, viewPath: viewPath, isMainPage: false);
            if (!viewResult.Success)
            {
                var message = await _localizationService.GetResourceAsync("ViewNotFound");
                throw new InvalidOperationException($"{message}: {viewPath}");
            }            

            var viewContext = new ViewContext(
                ControllerContext,
                viewResult.View,
                ViewData,
                new TempDataDictionary(HttpContext, _tempDataProvider),
                writer,
                new HtmlHelperOptions());

            await viewResult.View.RenderAsync(viewContext);
            return writer.ToString();
        }
        #region Methods

        [HttpGet]
        public virtual async Task<IActionResult> Cart()
        {
            var model = await _customCartModelFactory.PrepareCustomCartModelAsync();
            return View("~/CustomCode/Views/CustomShoppingCart/Cart.cshtml", model);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> UpdateQuantity(int itemId, int quantity)
        {
            if (quantity < 1)
                return BadRequest();

            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();
            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer, ShoppingCartType.ShoppingCart, store.Id);

            var item = cart.FirstOrDefault(x => x.Id == itemId);
            if (item == null)
                return NotFound();

            var warnings = await _shoppingCartService.UpdateShoppingCartItemAsync(
                customer, itemId, item.AttributesXml, item.CustomerEnteredPrice,
                item.RentalStartDateUtc, item.RentalEndDateUtc, quantity, resetCheckoutData: true);

            if (warnings.Any())
                return Json(new { success = false, message = string.Join(" ", warnings) });

            var model = await _customCartModelFactory.PrepareCustomCartModelAsync();
            var updated = model.Items.FirstOrDefault(x => x.Id == itemId);

            return Json(new
            {
                success = true,
                unitPrice = updated?.UnitPriceExclTax,
                lineTotal = updated?.SubTotalExclTax
            });
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> RemoveItem(int itemId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            await _shoppingCartService.DeleteShoppingCartItemAsync(
                await GetCartItemAsync(customer, itemId));

            // Detect whether the cart is now empty using the same
            // GetShoppingCartAsync call already used throughout this
            // controller/factory to read the cart - no new detection
            // logic.
            var remainingCart = await _shoppingCartService.GetShoppingCartAsync(
                customer, ShoppingCartType.ShoppingCart, store.Id);

            if (remainingCart.Any())
                return Json(new { success = true, cartEmpty = false });

            // Cart is now empty - clear any applied coupon(s) so a new
            // cart/order doesn't retain the previous discount (reuses
            // the same coupon-removal helper used by "Remove coupon" in
            // the Order Summary panel).
            await _customCartModelFactory.ClearAppliedCouponsAsync(customer);

            return Json(new
            {
                success = true,
                cartEmpty = true,
                redirectUrl = Url.RouteUrl("Homepage")
            });
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> RemoveAllItems()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();
            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer, ShoppingCartType.ShoppingCart, store.Id);

            foreach (var item in cart.ToList())
                await _shoppingCartService.DeleteShoppingCartItemAsync(item);

            return Json(new { success = true });
        }

         [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> EstimateShipping(
            string method, string city, int? stateProvinceId, string zipPostalCode, int? countryId)
        {
            if (!Enum.TryParse<Models.CustomFulfillmentMethod>(method, true, out var parsedMethod))
                parsedMethod = Models.CustomFulfillmentMethod.HaveOrderDelivered;

            var shippingModel = await _customCartModelFactory.PrepareShippingEstimateModelAsync(
                parsedMethod, city, stateProvinceId, zipPostalCode, countryId);

            shippingModel.DisplayMode = Models.ShippingDisplayMode.Inline;
             
            return PartialView(
                "~/CustomCode/Views/Shared/Components/EstimateShipping/_ShippingOptionsList.cshtml",
                shippingModel);
        }

        /// <summary>
        /// Persists which specific shipping RATE the customer picked from
        /// the Estimate Shipping options table ("Apply" only recomputes the
        /// list for an address; this is the per-row selection). Reuses
        /// ICustomCartModelFactory.SelectShippingOptionAsync, which itself
        /// reuses PrepareShippingEstimateModelAsync and the stock
        /// IGenericAttributeService - no new rate-calculation logic is
        /// introduced here.
        /// </summary>
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> SelectShippingOption(
            string combinedValue, string city, int? stateProvinceId, string zipPostalCode, int? countryId)
        {
            var shippingModel = await _customCartModelFactory.SelectShippingOptionAsync(
                combinedValue, city, stateProvinceId, zipPostalCode, countryId);

            var summaryModel = await _customCartModelFactory.PrepareOrderSummaryModelAsync(shippingModel);

            return Json(new
            {
                success = true,
                optionsHtml = await RenderPartialViewToStringAsync(
                    "~/CustomCode/Views/Shared/Components/EstimateShipping/_ShippingOptionsList.cshtml",
                    shippingModel),
                orderTotalsHtml = await RenderPartialViewToStringAsync(
                    "~/CustomCode/Views/Shared/Components/CustomOrderSummary/Default.cshtml",
                    summaryModel)
            });
        }


        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> SelectShippingMethod(string method)
        {
            return await EstimateShipping(method, city: null, stateProvinceId: null, zipPostalCode: null, countryId: null);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> OrderSummary(
            string method, string city, int? stateProvinceId, string zipPostalCode, int? countryId)
        {
            if (!Enum.TryParse<Models.CustomFulfillmentMethod>(method, true, out var parsedMethod))
                parsedMethod = Models.CustomFulfillmentMethod.HaveOrderDelivered;

            var shippingModel = await _customCartModelFactory.PrepareShippingEstimateModelAsync(
                parsedMethod, city, stateProvinceId, zipPostalCode, countryId);
            var summaryModel = await _customCartModelFactory.PrepareOrderSummaryModelAsync(shippingModel);

            return PartialView("~/CustomCode/Views/Shared/Components/CustomOrderSummary/Default.cshtml", summaryModel);
        }
               

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> ApplyCoupon(
                      string couponCode,
                      string method,
                      string city,
                      int? stateProvinceId,
                      string zipPostalCode,
                      int? countryId)
        {
            if (!Enum.TryParse<Models.CustomFulfillmentMethod>(
                method,
                true,
                out var parsedMethod))
            {
                parsedMethod =
                    Models.CustomFulfillmentMethod.HaveOrderDelivered;
            }

            var shippingModel =
                await _customCartModelFactory
                    .PrepareShippingEstimateModelAsync(
                        parsedMethod,
                        city,
                        stateProvinceId,
                        zipPostalCode,
                        countryId);

            var summaryModel =
                await _customCartModelFactory
                    .ApplyCouponCodeAsync(
                        couponCode,
                        shippingModel);

            return PartialView(
                "~/CustomCode/Views/Shared/Components/CustomOrderSummary/Default.cshtml",
                summaryModel);
        }
        private async Task<ShoppingCartItem> GetCartItemAsync(Core.Domain.Customers.Customer customer, int itemId)
        {
            var store = await _storeContext.GetCurrentStoreAsync();
            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer, ShoppingCartType.ShoppingCart, store.Id);
            return cart.FirstOrDefault(x => x.Id == itemId);
        }

        [HttpGet]
        public virtual async Task<IActionResult> DownloadPdf()
        {
            var model =
                await _customCartModelFactory.PrepareCustomCartModelAsync();

            if (model?.Items == null || !model.Items.Any())
                return BadRequest(await _localizationService.GetResourceAsync("EmptyShoppingCart"));

            await _customCartModelFactory.PrepareCartPdfMetadataAsync(model);
														  
            await using var pdfStream = new MemoryStream();

            await CustomCartPdfBuilder.BuildAsync(
                pdfStream,
                model, _localizationService);

            var pdfBytes = pdfStream.ToArray();

            return File(
                pdfBytes,
                "application/pdf",
                "shopping-cart.pdf");
        }
            
        #endregion
    }
}
