using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Services.Customers;
using Nop.Services.Orders;
using Nop.Web.CustomCode.Models;
using Nop.Web.Factories;
using Nop.Web.Models.Checkout;

namespace Nop.Web.CustomCode.Factories
{
    public partial class CustomCheckoutModelFactory : ICustomCheckoutModelFactory
    {
        #region Fields

        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly ICheckoutModelFactory _checkoutModelFactory;
        private readonly ICustomCartModelFactory _customCartModelFactory;
        private readonly ICustomerService _customerService;

        #endregion

        #region Ctor

        public CustomCheckoutModelFactory(
            IWorkContext workContext,
            IStoreContext storeContext,
            IShoppingCartService shoppingCartService,
            ICheckoutModelFactory checkoutModelFactory,
            ICustomCartModelFactory customCartModelFactory,
            ICustomerService customerService)
        {
            _workContext = workContext;
            _storeContext = storeContext;
            _shoppingCartService = shoppingCartService;
            _checkoutModelFactory = checkoutModelFactory;
            _customCartModelFactory = customCartModelFactory;
            _customerService = customerService;
        }
        #endregion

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

            await _checkoutModelFactory.PrepareBillingAddressModelAsync(
                model.BillingAddress,
                cart,
                prePopulateNewAddressWithCustomerFields: true);

            if (model.ShippingRequired)
            {
                await _checkoutModelFactory.PrepareShippingAddressModelAsync(
                    model.ShippingAddress,
                    cart,
                    prePopulateNewAddressWithCustomerFields: true);

                var shippingAddress = await _customerService.GetCustomerShippingAddressAsync(customer);
                if (shippingAddress != null)
                {
                    model.ShippingMethod = await _checkoutModelFactory.PrepareShippingMethodModelAsync(
                        cart,
                        shippingAddress);
                }

                model.ShippingEstimate = await _customCartModelFactory.PrepareShippingEstimateModelAsync(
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
