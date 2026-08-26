using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Shipping;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Web.CustomCode.Factories;
using Nop.Web.CustomCode.Models;
using Nop.Web.Factories;

namespace Nop.Web.CustomCode.Controllers
{
    /// <summary>
    /// Custom four-step checkout shell.
    ///
    /// IMPORTANT:
    /// This controller does NOT replace nopCommerce's checkout save logic.
    ///
    /// Actual checkout state is still saved by the standard nopCommerce
    /// CheckoutController actions:
    ///
    /// OpcSaveBilling
    /// OpcSaveShipping
    /// OpcSaveShippingMethod
    /// OpcSavePaymentMethod
    /// OpcSavePaymentInfo
    /// OpcConfirmOrder
    ///
    /// This controller only prepares the real nopCommerce models and renders
    /// them inside the custom four-step checkout.
    /// </summary>
    public partial class CustomCheckoutController : Controller
    {
        #region Fields
        private readonly ICustomCheckoutModelFactory _customCheckoutModelFactory;
        private readonly ICustomCartModelFactory _customCartModelFactory;
        private readonly ICheckoutModelFactory _checkoutModelFactory;
        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly ICustomerService _customerService;
        private readonly IAddressService _addressService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IPaymentPluginManager _paymentPluginManager;
        private readonly ICountryService _countryService;
        private readonly IStateProvinceService _stateProvinceService;
        protected readonly ILocalizationService _localizationService;
        #endregion

        #region Ctor

        public CustomCheckoutController(
            ICustomCheckoutModelFactory customCheckoutModelFactory,
            ICustomCartModelFactory customCartModelFactory,
            ICheckoutModelFactory checkoutModelFactory,
            IWorkContext workContext,
            IStoreContext storeContext,
            IShoppingCartService shoppingCartService,
            ICustomerService customerService,
            IAddressService addressService,
            IGenericAttributeService genericAttributeService,
            IPaymentPluginManager paymentPluginManager,
            ICountryService countryService,
            IStateProvinceService stateProvinceService,
            ILocalizationService localizationService)
        {
            _customCheckoutModelFactory = customCheckoutModelFactory;
            _customCartModelFactory = customCartModelFactory;
            _checkoutModelFactory = checkoutModelFactory;
            _workContext = workContext;
            _storeContext = storeContext;
            _shoppingCartService = shoppingCartService;
            _customerService = customerService;
            _addressService = addressService;
            _genericAttributeService = genericAttributeService;
            _paymentPluginManager = paymentPluginManager;
            _countryService = countryService;
            _stateProvinceService = stateProvinceService;
            _localizationService = localizationService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Custom checkout page.
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> Index()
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

            // Reset checkout data from previous attempts to prevent stale data
            await _customerService.ResetCheckoutDataAsync(customer, store.Id);

            var model =
                await _customCheckoutModelFactory.PrepareCustomCheckoutModelAsync();

            return View(
                "~/CustomCode/Views/CustomCheckout/Index.cshtml",
                model);
        }

        /// <summary>
        /// Refreshes Step 2's shipping panel (the same ShippingMethod
        /// ViewComponent used on the cart page and rendered at initial
        /// page load) using whatever shipping address the customer just
        /// saved via the real OpcSaveShipping action.
        ///
        /// THIS IS THE MISSING PIECE that made Step 2 stay stuck on
        /// whatever was server-rendered at the very first GET
        /// /onepagecheckout - which, for a customer with no previously
        /// saved default shipping address, is an empty "please provide an
        /// address" state that never got refreshed after Step 1 completed.
        ///
        /// Reuses the exact same real pipeline the cart page's own
        /// Estimate Shipping widget uses
        /// (ICustomCartModelFactory.PrepareShippingEstimateModelAsync ->
        /// IShippingService.GetShippingOptionsAsync). No parallel shipping
        /// system is introduced.
        /// </summary>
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

            // Same address source the real OpcSaveShipping action just
            // persisted in Step 1, and the same one
            // GetCustomerShippingAddressAsync/PrepareCustomCheckoutModelAsync
            // uses at initial page load - one consistent source of truth.
            var shippingAddress = await _customerService.GetCustomerShippingAddressAsync(customer);

            var shippingModel = await _customCartModelFactory.PrepareShippingEstimateModelAsync(
                CustomFulfillmentMethod.HaveOrderDelivered,
                shippingAddress?.City,
                shippingAddress?.StateProvinceId,
                shippingAddress?.ZipPostalCode,
                shippingAddress?.CountryId);


            shippingModel.DisplayMode = Models.ShippingDisplayMode.Inline;

            // Renders the SAME EstimateShipping ViewComponent the cart page
            // uses (Popup mode there, Inline mode here) and the SAME
            // options-list partial - not a different/duplicate template.								 
										 
            return ViewComponent("EstimateShipping", new { shippingModel, displayMode = Models.ShippingDisplayMode.Inline });
        }

        /// <summary>
        /// Returns the REAL nopCommerce shipping-method model.
        ///
        /// PrepareShippingMethodModelAsync loads all available shipping
        /// options from the configured nopCommerce shipping providers.
        /// </summary>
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

            return PartialView(
                "~/CustomCode/Views/CustomCheckout/ShippingMethod.cshtml",
                model);
        }

        /// <summary>
        /// Returns the REAL nopCommerce payment-method model.
        ///
        /// Payment methods are loaded dynamically from active payment
        /// plugins by ICheckoutModelFactory.
        /// </summary>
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

            return PartialView("~/CustomCode/Views/CustomCheckout/PaymentMethod.cshtml",model);
        }

        /// <summary>
        /// Returns the custom-styled Step 4 (Confirm Order) partial.
        ///
        /// ConfirmModel comes straight from the REAL
        /// ICheckoutModelFactory.PrepareConfirmOrderModelAsync (min-order
        /// warning, terms-of-service flag, captcha flag) - identical to
        /// what core's own OpcConfirmOrder/OpcLoadStepAfter* actions use.
        ///
        /// Everything else on this page is a read-only recap of what the
        /// real Opc* actions already saved in Steps 1-3 (billing/shipping
        /// address, selected ShippingOption, selected payment method
        /// system name) plus the real committed Order Summary totals from
        /// IOrderTotalCalculationService. No order data is computed or
        /// duplicated here - "Confirm Order" still posts to the real
        /// OpcConfirmOrder action (see customcheckout.js), which still owns
        /// PlaceOrderAsync and the entire order-processing pipeline.
        /// </summary>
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
            var cartModel = await _customCartModelFactory.PrepareCustomCartModelAsync();
            model.Items = cartModel.Items;

            // "Use Own Transport" pickup recap - shown whenever no real
            // carrier ShippingOption was saved (i.e. the customer picked
            // one of the two pickup-style fulfillment methods in Step 2,
            // which - per the existing architecture - don't have a
            // backing ShippingOption to read a name from). Reuses
            // PrimaryBranchName exactly as the cart page already computes
            // it, plus the same warehouse list source
            // (PrepareShippingEstimateModelAsync) already used by the
            // ShippingMethod panel - no new lookup is introduced.
            if (model.ShippingRequired && string.IsNullOrEmpty(model.ShippingMethodName))
            {
                model.ShowPickupDetails = true;
                model.PrimaryBranchName = cartModel.PrimaryBranchName;

                var pickupShippingModel = await _customCartModelFactory.PrepareShippingEstimateModelAsync(
                    CustomFulfillmentMethod.UseOwnTransport, null, null, null, null);

                model.PrimaryBranchPickupAddress = pickupShippingModel.Warehouses.FirstOrDefault()?.FormattedAddress;
            }

            // --- Real, committed Order Summary totals ---
            model.OrderSummary = await _customCartModelFactory.PrepareOrderSummaryModelForConfirmOrderAsync();

            return PartialView(
                "~/CustomCode/Views/CustomCheckout/ConfirmOrder.cshtml",
                model);
        }

        /// <summary>
        /// Adds or updates a customer address book entry (shared by both
        /// the Billing Address and Shipping Address selectors on
        /// /onepagecheckout), and returns the customer's full, up-to-date
        /// address list as JSON so the calling page can refresh both
        /// dropdowns/cards without a full page reload.
        ///
        /// Reuses the SAME IAddressService / ICustomerService the real
        /// nopCommerce address book (CustomerController.AddressAdd /
        /// AddressEdit) uses - no parallel address system is introduced.
        /// addressId == 0 -> insert; addressId > 0 -> update that address.
        /// </summary>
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

        /// <summary>
        /// Estimates the shipping cost for the specified destination and
        /// returns the shipping estimate partial view.
        /// </summary>
        /// <param name="city">The destination city.</param>
        /// <param name="stateProvinceId">The destination state/province identifier.</param>
        /// <param name="zipPostalCode">The destination ZIP/postal code.</param>
        /// <param name="countryId">The destination country identifier.</param>
        /// <returns>The shipping estimate partial view.</returns>
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> EstimateShipping(
            string city,
            int? stateProvinceId,
            string zipPostalCode,
            int? countryId)
        {
            var shippingModel =
                await _customCartModelFactory.PrepareShippingEstimateModelAsync(
                    CustomFulfillmentMethod.HaveOrderDelivered,
                    city,
                    stateProvinceId,
                    zipPostalCode,
                    countryId);

                return PartialView(
                "~/CustomCode/Views/Shared/Components/EstimateShipping/Default.cshtml",
                shippingModel);
        }
        #endregion
    }
}
