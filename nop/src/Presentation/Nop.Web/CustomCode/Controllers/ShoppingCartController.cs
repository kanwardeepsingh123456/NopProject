using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Nop.Core.Domain.Orders;
using Nop.Core.Infrastructure;
using Nop.Services.Common;
using Nop.Services.Orders;
using Nop.Web.CustomCode.Pdf;

namespace Nop.Web.Controllers
{ 
    public partial class ShoppingCartController
    { 
        private readonly IPdfService _pdfService = EngineContext.Current.Resolve<IPdfService>();
        private readonly IOrderTotalCalculationService _orderTotalCalculationService = EngineContext.Current.Resolve<IOrderTotalCalculationService>();
        private readonly ICompositeViewEngine _viewEngine = EngineContext.Current.Resolve<ICompositeViewEngine>();
        private readonly ITempDataProvider _tempDataProvider = EngineContext.Current.Resolve<ITempDataProvider>();

        #region Utilities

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

        private async Task<ShoppingCartItem> GetCartItemAsync(Core.Domain.Customers.Customer customer, int itemId)
        {
            var store = await _storeContext.GetCurrentStoreAsync();
            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer, ShoppingCartType.ShoppingCart, store.Id);
            return cart.FirstOrDefault(x => x.Id == itemId);
        }

        #endregion

        #region Methods

        [HttpGet]
        public virtual async Task<IActionResult> Cart()
        {
            var model = await _shoppingCartModelFactory.PrepareCustomCartModelAsync();
            return View(model);
        }

        [HttpPost("/cart/update-quantity")]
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

            var model = await _shoppingCartModelFactory.PrepareCustomCartModelAsync();
            var updated = model.Items.FirstOrDefault(x => x.Id == itemId);

            return Json(new
            {
                success = true,
                unitPrice = updated?.UnitPriceExclTax,
                lineTotal = updated?.SubTotalExclTax
            });
        }

        [HttpPost("/cart/remove-item")]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> RemoveItem(int itemId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            await _shoppingCartService.DeleteShoppingCartItemAsync(
                await GetCartItemAsync(customer, itemId));

            var remainingCart = await _shoppingCartService.GetShoppingCartAsync(
                customer, ShoppingCartType.ShoppingCart, store.Id);

            if (remainingCart.Any())
                return Json(new { success = true, cartEmpty = false });

            await _shoppingCartModelFactory.ClearAppliedCouponsAsync(customer);

            return Json(new
            {
                success = true,
                cartEmpty = true,
                redirectUrl = Url.RouteUrl("Homepage")
            });
        }

        [HttpPost("/cart/remove-all")]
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

        [HttpPost("/cart/estimate-shipping")]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> EstimateShipping(
           string method, string city, int? stateProvinceId, string zipPostalCode, int? countryId)
        {
            if (!Enum.TryParse<Nop.Web.CustomCode.Models.CustomFulfillmentMethod>(method, true, out var parsedMethod))
                parsedMethod = Nop.Web.CustomCode.Models.CustomFulfillmentMethod.HaveOrderDelivered;

            var shippingModel = await _shoppingCartModelFactory.PrepareShippingEstimateModelAsync(
                parsedMethod, city, stateProvinceId, zipPostalCode, countryId);

            shippingModel.DisplayMode = Nop.Web.CustomCode.Models.ShippingDisplayMode.Inline;

            //return PartialView(
            //    "~/CustomCode/Views/Shared/Components/EstimateShipping/_ShippingOptionsList.cshtml",
            //    shippingModel);

            return PartialView(shippingModel);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> SelectShippingOption(
            string combinedValue, string city, int? stateProvinceId, string zipPostalCode, int? countryId)
        {
            var shippingModel = await _shoppingCartModelFactory.SelectShippingOptionAsync(
                combinedValue, city, stateProvinceId, zipPostalCode, countryId);

            var summaryModel = await _shoppingCartModelFactory.PrepareOrderSummaryModelAsync(shippingModel);

            return Json(new
            {
                success = true,
                optionsHtml = await RenderPartialViewToStringAsync(
                    "~/Themes/Views/Shared/Components/ShoppingCartEstimateShipping/_ShippingOptionsList.cshtml",
                    shippingModel),
                orderTotalsHtml = await RenderPartialViewToStringAsync(
                    "~/Themes/Views/Shared/Components/OrderSummary/Default.cshtml",
                    summaryModel)
            });
        }


        [HttpPost("/cart/select-shipping-method")]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> SelectShippingMethod(string method)
        {
            return await EstimateShipping(method, city: null, stateProvinceId: null, zipPostalCode: null, countryId: null);
        }

        [HttpPost("/cart/order-summary")]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> OrderSummary(
            string method, string city, int? stateProvinceId, string zipPostalCode, int? countryId)
        {
            if (!Enum.TryParse<Nop.Web.CustomCode.Models.CustomFulfillmentMethod>(method, true, out var parsedMethod))
                parsedMethod = Nop.Web.CustomCode.Models.CustomFulfillmentMethod.HaveOrderDelivered;

            var shippingModel = await _shoppingCartModelFactory.PrepareShippingEstimateModelAsync(
                parsedMethod, city, stateProvinceId, zipPostalCode, countryId);
            var summaryModel = await _shoppingCartModelFactory.PrepareOrderSummaryModelAsync(shippingModel);

            return PartialView("~/Themes/DefaultClean/Views/Shared/Components/OrderSummary/Default.cshtml", summaryModel);
        }

        [HttpPost("/cart/apply-coupon")]
        [IgnoreAntiforgeryToken] 
        public virtual async Task<IActionResult> ApplyCoupon(
                      string couponCode,
                      string method,
                      string city,
                      int? stateProvinceId,
                      string zipPostalCode,
                      int? countryId)
        {
            if (!Enum.TryParse<Nop.Web.CustomCode.Models.CustomFulfillmentMethod>(
                method,
                true,
                out var parsedMethod))
            {
                parsedMethod =
                    Nop.Web.CustomCode.Models.CustomFulfillmentMethod.HaveOrderDelivered;
            }

            var shippingModel =
                await _shoppingCartModelFactory
                    .PrepareShippingEstimateModelAsync(
                        parsedMethod,
                        city,
                        stateProvinceId,
                        zipPostalCode,
                        countryId);

            var summaryModel =
                await _shoppingCartModelFactory
                    .ApplyCouponCodeAsync(
                        couponCode,
                        shippingModel);

            return PartialView(summaryModel);
        }
        
        [HttpGet("cart/download-pdf")]
        public virtual async Task<IActionResult> DownloadPdf()
        {
            var model =
                await _shoppingCartModelFactory.PrepareCustomCartModelAsync();

            if (model?.Items == null || !model.Items.Any())
                return BadRequest(await _localizationService.GetResourceAsync("EmptyShoppingCart"));

            await _shoppingCartModelFactory.PrepareCartPdfMetadataAsync(model);
														  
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
