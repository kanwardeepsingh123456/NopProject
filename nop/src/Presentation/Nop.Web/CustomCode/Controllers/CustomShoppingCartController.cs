using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Services.Catalog;
using Nop.Services.Localization;
using Nop.Services.Orders;
using Nop.Web.CustomCode.Factories;
using Nop.Web.Framework.Mvc.Filters;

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
        private readonly ICustomCartModelFactory _customCartModelFactory;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly IProductService _productService;
        private readonly ILocalizationService _localizationService;

        public CustomShoppingCartController(
            ICustomCartModelFactory customCartModelFactory,
            IShoppingCartService shoppingCartService,
            IWorkContext workContext,
            IStoreContext storeContext,
            IProductService productService,
            ILocalizationService localizationService)
        {
            _customCartModelFactory = customCartModelFactory;
            _shoppingCartService = shoppingCartService;
            _workContext = workContext;
            _storeContext = storeContext;
            _productService = productService;
            _localizationService = localizationService;
        }

        [HttpGet]
        public virtual async Task<IActionResult> Cart()
        {
            var model = await _customCartModelFactory.PrepareCustomCartModelAsync();
            return View("~/CustomCode/Views/CustomShoppingCart/Cart.cshtml", model);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken] // called via fetch(); add token handling if CSRF policy requires it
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
            await _shoppingCartService.DeleteShoppingCartItemAsync(
                await GetCartItemAsync(customer, itemId));

            return Json(new { success = true });
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> SaveForLater(int itemId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();
            var item = await GetCartItemAsync(customer, itemId);
            if (item == null)
                return NotFound();

            // Move: add to Wishlist, then remove from Cart - both via core service,
            // matching exactly what the stock "Save for later" link does.
            var warnings = await _shoppingCartService.AddToCartAsync(
                customer, await _productService.GetProductByIdAsync(item.ProductId),
                ShoppingCartType.Wishlist, store.Id, item.AttributesXml,
                item.CustomerEnteredPrice, item.RentalStartDateUtc, item.RentalEndDateUtc,
                item.Quantity);

            if (warnings.Any())
                return Json(new { success = false, message = string.Join(" ", warnings) });

            await _shoppingCartService.DeleteShoppingCartItemAsync(item);
            return Json(new { success = true });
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

            // Re-renders the SAME partial used on initial page load - one
            // markup source for both server-rendered and AJAX-refreshed states.
            return PartialView("~/CustomCode/Views/Shared/Components/ShippingMethod/Default.cshtml", shippingModel);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> SelectShippingMethod(string method)
        {
            // Selecting "Use Own Transport" / "Click and Collect" clears the
            // address-dependent fields and recalculates with a zero carrier
            // fee via the same factory method used for the delivered option.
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

            return PartialView("~/CustomCode/Views/Shared/Components/OrderSummary/Default.cshtml", summaryModel);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> ApplyCoupon(
            string couponCode, string method, string city, int? stateProvinceId, string zipPostalCode, int? countryId)
        {
            if (!Enum.TryParse<Models.CustomFulfillmentMethod>(method, true, out var parsedMethod))
                parsedMethod = Models.CustomFulfillmentMethod.HaveOrderDelivered;

            var shippingModel = await _customCartModelFactory.PrepareShippingEstimateModelAsync(
                parsedMethod, city, stateProvinceId, zipPostalCode, countryId);
            var summaryModel = await _customCartModelFactory.ApplyCouponCodeAsync(couponCode, shippingModel);

            return PartialView("~/CustomCode/Views/Shared/Components/OrderSummary/Default.cshtml", summaryModel);
        }

        //[HttpGet]
        //public virtual async Task<IActionResult> DownloadPdf()
        //{
        //    var model = await _customCartModelFactory.PrepareCustomCartModelAsync();

        //    // Simple tabular PDF export using the iText7 libraries already
        //    // referenced by nopCommerce core (Nop.Services.Pdf) - no new
        //    // third-party dependency introduced, no core PDF service edited.
        //    using var stream = new MemoryStream();
        //    CustomCartPdfBuilder.Build(stream, model);
        //    return File(stream.ToArray(), "application/pdf", "shopping-cart.pdf");
        //}

        private async Task<ShoppingCartItem> GetCartItemAsync(Core.Domain.Customers.Customer customer, int itemId)
        {
            var store = await _storeContext.GetCurrentStoreAsync();
            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer, ShoppingCartType.ShoppingCart, store.Id);
            return cart.FirstOrDefault(x => x.Id == itemId);
        }
    }
}
