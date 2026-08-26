using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Shipping;
using Nop.Core.Infrastructure;
using Nop.Services.Directory; 
using Nop.Web.CustomCode.Models;
using Nop.Web.Factories;

namespace Nop.Web.Controllers
{
    public partial class CheckoutController 
    { 
        private readonly IShoppingCartModelFactory _shoppingCartModelFactory = EngineContext.Current.Resolve<IShoppingCartModelFactory>();
        private readonly IStateProvinceService _stateProvinceService = EngineContext.Current.Resolve<IStateProvinceService>();

        #region Utilities
        private async Task<string> FormatAddressAsync(Nop.Core.Domain.Common.Address address)
        {
            if (address == null)
                return null;

            var stateName = address.StateProvinceId.HasValue
                ? (await _stateProvinceService.GetStateProvinceByIdAsync(address.StateProvinceId.Value))?.Name
                : null;

            var countryName = address.CountryId.HasValue
                ? (await _countryService.GetCountryByIdAsync(address.CountryId.Value))?.Name
                : null;

            var lines = new[]
            {
                address.Company,
                address.Address1,
                address.Address2,
                string.Join(", ", new[] { address.City, stateName, address.ZipPostalCode }
                    .Where(part => !string.IsNullOrWhiteSpace(part))),
                countryName,
                address.PhoneNumber,
                address.Email
            };

            return string.Join("\n", lines.Where(part => !string.IsNullOrWhiteSpace(part)));
        }
        #endregion

        #region Methods

        [HttpGet]
        public virtual async Task<IActionResult> OnePageCheckout()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer,
                ShoppingCartType.ShoppingCart,
                store.Id);

            if (!cart.Any())
                return RedirectToRoute("ShoppingCart");

            if (await _customerService.IsGuestAsync(customer))
                return RedirectToRoute("Login");

            await _customerService.ResetCheckoutDataAsync(customer, store.Id);

            var model =
                await _checkoutModelFactory.PrepareCustomCheckoutModelAsync();

            return View(model);
        }

        [HttpGet]
        public virtual async Task<IActionResult> RefreshShippingMethod()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer,
                ShoppingCartType.ShoppingCart,
                store.Id);

            if (!cart.Any())
                return Json(new { error = true, message = await _localizationService.GetResourceAsync("CartIsEmpty") });
                        
            var shippingAddress = await _customerService.GetCustomerShippingAddressAsync(customer);

            var shippingModel = await _shoppingCartModelFactory.PrepareShippingEstimateModelAsync(
                CustomFulfillmentMethod.HaveOrderDelivered,
                shippingAddress?.City,
                shippingAddress?.StateProvinceId,
                shippingAddress?.ZipPostalCode,
                shippingAddress?.CountryId);

            shippingModel.DisplayMode = Nop.Web.CustomCode.Models.ShippingDisplayMode.Inline;							 
										 
            return ViewComponent("ShoppingCartEstimateShipping", new { shippingModel, displayMode = Nop.Web.CustomCode.Models.ShippingDisplayMode.Inline });
        }
                
        [HttpGet]
        public virtual async Task<IActionResult> ShippingMethod()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer,
                ShoppingCartType.ShoppingCart,
                store.Id);

            if (!cart.Any())
                return Json(new
                {
                    error = true,
                    message = await _localizationService.GetResourceAsync("CartIsEmpty")
                });

            if (!customer.ShippingAddressId.HasValue)
            {
                return Json(new
                {
                    error = true,
                    message = await _localizationService.GetResourceAsync("Shippingaddressrequired.")
                });
            }

            var shippingAddress =   await _addressService.GetAddressByIdAsync(customer.ShippingAddressId.Value);

            if (shippingAddress == null)
            {
                return Json(new
                {
                    error = true,
                    message = await _localizationService.GetResourceAsync("Shippingaddressnotfound")
                });
            }

            var model =   await _checkoutModelFactory.PrepareShippingMethodModelAsync(cart, shippingAddress);

            return PartialView(model);
        }

        [HttpGet]
        public virtual async Task<IActionResult> PaymentMethod()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer,
                ShoppingCartType.ShoppingCart,
                store.Id);

            if (!cart.Any())
                return Json(new
                {
                    error = true,
                    message = await _localizationService.GetResourceAsync("CartIsEmpty")
                });

            var filterByCountryId = 0;

            if (customer.BillingAddressId.HasValue)
            {
                var billingAddress =  await _addressService.GetAddressByIdAsync(customer.BillingAddressId.Value);

                if (billingAddress?.CountryId.HasValue == true)
                    filterByCountryId = billingAddress.CountryId.Value;
            }

            var model = await _checkoutModelFactory.PreparePaymentMethodModelAsync(cart,filterByCountryId);

            return PartialView(model);
        }

        [HttpGet]
        public virtual async Task<IActionResult> ConfirmOrder()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            var cart = await _shoppingCartService.GetShoppingCartAsync(customer,ShoppingCartType.ShoppingCart,store.Id);

            if (!cart.Any())
                return RedirectToRoute("ShoppingCart");

            var model = new CustomConfirmOrderModel
            {
                ConfirmModel = await _checkoutModelFactory.PrepareConfirmOrderModelAsync(cart),
                ShippingRequired = await _shoppingCartService.ShoppingCartRequiresShippingAsync(cart)
            };

            // --- Step 1 recap (billing / shipping addresses) ---

            if (customer.BillingAddressId.HasValue)
            {
                var billingAddress = await _addressService.GetAddressByIdAsync(customer.BillingAddressId.Value);
                model.BillingAddressName = billingAddress != null
                    ? $"{billingAddress.FirstName} {billingAddress.LastName}".Trim()
                    : null;
                model.BillingAddressFormatted = await FormatAddressAsync(billingAddress);
            }

            if (model.ShippingRequired)
            {
                model.ShipToSameAddress = customer.ShippingAddressId.HasValue &&
                    customer.ShippingAddressId == customer.BillingAddressId;

                if (!model.ShipToSameAddress && customer.ShippingAddressId.HasValue)
                {
                    var shippingAddress = await _addressService.GetAddressByIdAsync(customer.ShippingAddressId.Value);
                    model.ShippingAddressFormatted = await FormatAddressAsync(shippingAddress);
                }

                // --- Step 2 recap: the real, already-saved ShippingOption ---
                var selectedShippingOption = await _genericAttributeService.GetAttributeAsync<ShippingOption>(
                    customer, NopCustomerDefaults.SelectedShippingOptionAttribute, store.Id);

                model.ShippingMethodName = selectedShippingOption?.Name;
            }

            // --- Step 3 recap: the real, already-saved payment method ---
            var selectedPaymentMethodSystemName = await _genericAttributeService.GetAttributeAsync<string>(
                customer, NopCustomerDefaults.SelectedPaymentMethodAttribute, store.Id);

            if (!string.IsNullOrEmpty(selectedPaymentMethodSystemName))
            {
                var paymentMethod = await _paymentPluginManager.LoadPluginBySystemNameAsync(
                    selectedPaymentMethodSystemName, customer, store.Id);

                model.PaymentMethodName = paymentMethod?.PluginDescriptor?.FriendlyName
                    ?? selectedPaymentMethodSystemName;
            }

            // --- Cart items (same source as the cart page, reshaped for display only) ---
            var cartModel = await _shoppingCartModelFactory.PrepareCustomCartModelAsync();
            model.Items = cartModel.Items;

            if (model.ShippingRequired && string.IsNullOrEmpty(model.ShippingMethodName))
            {
                model.ShowPickupDetails = true;
                model.PrimaryBranchName = cartModel.PrimaryBranchName;

                var pickupShippingModel = await _shoppingCartModelFactory.PrepareShippingEstimateModelAsync(
                    CustomFulfillmentMethod.UseOwnTransport, null, null, null, null);

                model.PrimaryBranchPickupAddress = pickupShippingModel.Warehouses.FirstOrDefault()?.FormattedAddress;
            }

            // --- Real, committed Order Summary totals ---
            model.OrderSummary = await _shoppingCartModelFactory.PrepareOrderSummaryModelForConfirmOrderAsync();

            return PartialView(model);
        }
               
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> SaveAddress(Nop.Web.Models.Common.AddressModel model, int addressId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (string.IsNullOrWhiteSpace(model?.FirstName) ||
                string.IsNullOrWhiteSpace(model?.LastName) ||
                string.IsNullOrWhiteSpace(model?.Email))
            {
                return Json(new { error = true, message = await _localizationService.GetResourceAsync("AllFieldsRequired")});
            }

            Nop.Core.Domain.Common.Address address = null;

            if (addressId > 0)
                address = await _addressService.GetAddressByIdAsync(addressId);

            var isNew = address == null;

            if (isNew)
                address = new Nop.Core.Domain.Common.Address { CreatedOnUtc = DateTime.UtcNow };

            address.FirstName = model.FirstName;
            address.LastName = model.LastName;
            address.Email = model.Email;
            address.Company = model.Company;
            address.CountryId = model.CountryId > 0 ? model.CountryId : null;
            address.StateProvinceId = model.StateProvinceId > 0 ? model.StateProvinceId : null;
            address.City = model.City;
            address.Address1 = model.Address1;
            address.Address2 = model.Address2;
            address.ZipPostalCode = model.ZipPostalCode;
            address.PhoneNumber = model.PhoneNumber;
            address.FaxNumber = model.FaxNumber;

            if (isNew)
            {
                await _addressService.InsertAddressAsync(address);
                await _customerService.InsertCustomerAddressAsync(customer, address);
            }
            else
            {
                await _addressService.UpdateAddressAsync(address);
            }

            var addresses = await _customerService.GetAddressesByCustomerIdAsync(customer.Id);

            return Json(new
            {
                error = false,
                addressId = address.Id,
                addresses = addresses.Select(a => new
                {
                    id = a.Id,
                    firstName = a.FirstName,
                    lastName = a.LastName,
                    email = a.Email,
                    company = a.Company,
                    address1 = a.Address1,
                    address2 = a.Address2,
                    city = a.City,
                    zip = a.ZipPostalCode,
                    countryId = a.CountryId ?? 0,
                    stateProvinceId = a.StateProvinceId ?? 0,
                    phone = a.PhoneNumber,
                    fax = a.FaxNumber
                })
            });
        }        

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> EstimateShipping(
            string city,
            int? stateProvinceId,
            string zipPostalCode,
            int? countryId)
        {
            var shippingModel =
                await _shoppingCartModelFactory.PrepareShippingEstimateModelAsync(
                    CustomFulfillmentMethod.HaveOrderDelivered,
                    city,
                    stateProvinceId,
                    zipPostalCode,
                    countryId);

           return PartialView(shippingModel);
        }
        #endregion
    }
}
