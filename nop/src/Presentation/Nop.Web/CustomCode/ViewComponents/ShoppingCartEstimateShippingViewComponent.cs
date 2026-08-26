using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Orders;
using Nop.Core.Infrastructure;
using Nop.Services.Customers;
using Nop.Web.CustomCode.Models;
using Nop.Web.Framework.Components;

namespace Nop.Web.Components
{
    public partial  class ShoppingCartEstimateShippingViewComponent : NopViewComponent
    {       
        private readonly ICustomerService _customerService = EngineContext.Current.Resolve<ICustomerService>();
       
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

                shippingModel = await _shoppingCartModelFactory.PrepareShippingEstimateModelAsync(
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
