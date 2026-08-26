using Nop.Core.Domain.Orders;
using Nop.Core.Infrastructure;
using Nop.Web.CustomCode.Models;
using Nop.Web.Models.Checkout;

namespace Nop.Web.Factories
{
    public partial class CheckoutModelFactory
    {
        private readonly IShoppingCartModelFactory _shoppingCartModelFactory = EngineContext.Current.Resolve<IShoppingCartModelFactory>();
        
        #region Methods

        public virtual async Task<CustomCheckoutModel> PrepareCustomCheckoutModelAsync()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer,
                ShoppingCartType.ShoppingCart,
                store.Id);

            var model = new CustomCheckoutModel
            {
                ShippingRequired = await _shoppingCartService
                    .ShoppingCartRequiresShippingAsync(cart),

                BillingAddress = new CheckoutBillingAddressModel(),
                ShippingAddress = new CheckoutShippingAddressModel()
            };

            await PrepareBillingAddressModelAsync(
                model.BillingAddress,
                cart,
                prePopulateNewAddressWithCustomerFields: true);

            if (model.ShippingRequired)
            {
                await PrepareShippingAddressModelAsync(
                    model.ShippingAddress,
                    cart,
                    prePopulateNewAddressWithCustomerFields: true);

                var shippingAddress = await _customerService.GetCustomerShippingAddressAsync(customer);
                if (shippingAddress != null)
                {
                    model.ShippingMethod = await PrepareShippingMethodModelAsync(
                        cart,
                        shippingAddress);
                }

                model.ShippingEstimate = await _shoppingCartModelFactory.PrepareShippingEstimateModelAsync(
                    CustomFulfillmentMethod.HaveOrderDelivered,
                    shippingAddress?.City,
                    shippingAddress?.StateProvinceId,
                    shippingAddress?.ZipPostalCode,
                    shippingAddress?.CountryId);
            }

            return model;
        }

        #endregion        
    }
}
