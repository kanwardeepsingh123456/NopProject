using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Shipping;
using Nop.Services.Customers;
using Nop.Services.Orders;
using Nop.Web.CustomCode.Factories;
using Nop.Web.CustomCode.Models;

namespace Nop.Web.CustomCode.ViewComponents
{
    /// <summary>
    /// Estimate Shipping  
    /// </summary>
    public class EstimateShippingViewComponent : ViewComponent
    {
        #region Fields

        private readonly ICustomCartModelFactory _customCartModelFactory;
        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly ICustomerService _customerService;
        private readonly ShippingSettings _shippingSettings;

        #endregion

        #region Ctor

        public EstimateShippingViewComponent(
            ICustomCartModelFactory customCartModelFactory,
            IWorkContext workContext,
            IStoreContext storeContext,
            IShoppingCartService shoppingCartService,
            ICustomerService customerService,
            ShippingSettings shippingSettings)
        {
            _customCartModelFactory = customCartModelFactory;
            _workContext = workContext;
            _storeContext = storeContext;
            _shoppingCartService = shoppingCartService;
            _customerService = customerService;
            _shippingSettings = shippingSettings;
        }

        #endregion

        #region Methods

        public async Task<IViewComponentResult> InvokeAsync(
            CustomShippingEstimateModel shippingModel = null,
            ShippingDisplayMode displayMode = ShippingDisplayMode.Inline)
        { 
            if (displayMode == ShippingDisplayMode.Inline && !_shippingSettings.EstimateShippingCartPageEnabled)
                return Content(string.Empty);

            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer, ShoppingCartType.ShoppingCart, store.Id);

            if (!cart.Any())
                return Content(string.Empty);
             
            if (shippingModel == null)
            { 

                var address = await _customerService.GetCustomerShippingAddressAsync(customer);

                shippingModel = await _customCartModelFactory.PrepareShippingEstimateModelAsync(
                    CustomFulfillmentMethod.HaveOrderDelivered,
                    address?.City,
                    address?.StateProvinceId,
                    address?.ZipPostalCode,
                    address?.CountryId);
            }
            shippingModel.DisplayMode = displayMode;

            return View("Inline", shippingModel);
        }

        #endregion
    }
}
