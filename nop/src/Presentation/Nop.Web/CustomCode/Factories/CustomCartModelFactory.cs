using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Media;
using Nop.Core.Domain.Orders;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Services.Catalog;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Orders;
using Nop.Services.Shipping;
using Nop.Web.CustomCode.Models;
using Nop.Web.Models.ShoppingCart;
using Nop.Services.Common;
using Nop.Core.Domain.Shipping;
using Nop.Services.Messages;
using Nop.Core.Domain.Messages;							

namespace Nop.Web.CustomCode.Factories
{
    public partial class CustomCartModelFactory : ICustomCartModelFactory
    {    
        #region Fields

        private const decimal FreeShippingThreshold = 500.00m;

        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly Nop.Web.Factories.IShoppingCartModelFactory _coreShoppingCartModelFactory;
        private readonly IProductService _productService;
        private readonly IPictureService _pictureService;
        private readonly IPriceFormatter _priceFormatter;
        private readonly ILocalizationService _localizationService;
        private readonly IShippingService _shippingService;
        private readonly IOrderTotalCalculationService _orderTotalCalculationService;
        private readonly IAddressService _addressService;
        private readonly ICountryService _countryService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly ICustomerService _customerService;
        private readonly MediaSettings _mediaSettings;
        private readonly AddressSettings _addressSettings;
        protected readonly IWarehouseService _warehouseService;
        private readonly IGenericAttributeService _genericAttributeService;
		private readonly Nop.Services.Payments.IPaymentPluginManager _paymentPluginManager;
        private readonly Nop.Core.Domain.Messages.EmailAccountSettings _emailAccountSettings;
        private readonly Nop.Services.Messages.IEmailAccountService _emailAccountService;																				   

        #endregion

        #region Ctor

        public CustomCartModelFactory(
            IWorkContext workContext,
            IStoreContext storeContext,
            IShoppingCartService shoppingCartService,
            Nop.Web.Factories.IShoppingCartModelFactory coreShoppingCartModelFactory,
            IProductService productService,
            IPictureService pictureService,
            IPriceFormatter priceFormatter,
            ILocalizationService localizationService,
            IShippingService shippingService,
            IOrderTotalCalculationService orderTotalCalculationService,
            IAddressService addressService,
            ICountryService countryService,
            IStateProvinceService stateProvinceService,
            ICustomerService customerService,
            MediaSettings mediaSettings,
            AddressSettings addressSettings,
            IWarehouseService warehouseService,
            IGenericAttributeService genericAttributeService,
            Nop.Services.Payments.IPaymentPluginManager paymentPluginManager,
            Nop.Core.Domain.Messages.EmailAccountSettings emailAccountSettings,
            Nop.Services.Messages.IEmailAccountService emailAccountService)
       {
            _workContext = workContext;
            _storeContext = storeContext;
            _shoppingCartService = shoppingCartService;
            _coreShoppingCartModelFactory = coreShoppingCartModelFactory;
            _productService = productService;
            _pictureService = pictureService;
            _priceFormatter = priceFormatter;
            _localizationService = localizationService;
            _shippingService = shippingService;
            _orderTotalCalculationService = orderTotalCalculationService;
            _addressService = addressService;
            _countryService = countryService;
            _stateProvinceService = stateProvinceService;
            _customerService = customerService;
            _mediaSettings = mediaSettings;
            _addressSettings = addressSettings;
            _warehouseService = warehouseService;
            _genericAttributeService = genericAttributeService;
			_paymentPluginManager = paymentPluginManager;
            _emailAccountSettings = emailAccountSettings;
            _emailAccountService = emailAccountService;											 
        }

        #endregion

        #region Methods

        public virtual async Task<CustomCartModel> PrepareCustomCartModelAsync()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            // Reuse the CORE cart items (stock validation, prices, discounts,
            // tax all already applied).
            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer, ShoppingCartType.ShoppingCart, store.Id);

            // Reuse the core factory to get a fully-populated stock model -
            // this guarantees identical price/warning/discount logic to the
            // default cart page. We only read from it, never recompute.
            var coreModel = new ShoppingCartModel();
            coreModel = await _coreShoppingCartModelFactory.PrepareShoppingCartModelAsync(
                coreModel, cart, validateCheckoutAttributes: false);

            var model = new CustomCartModel
            {
                IsEditable = coreModel.IsEditable,
                ContinueShoppingUrl = "/",
                DownloadPdfUrl = "/cart/download-pdf"
            };

            var warehouses = await _warehouseService.GetAllWarehousesAsync();
            var primaryWarehouse = warehouses.FirstOrDefault();
            model.PrimaryBranchName = primaryWarehouse?.Name
                ?? await _localizationService.GetResourceAsync("CustomCart.Branch.Default");
            model.DeliveryEstimate = await _localizationService.GetResourceAsync("CustomCart.Delivery.NextDay");

            foreach (var coreItem in coreModel.Items)
            {
                var product = await _productService.GetProductByIdAsync(coreItem.ProductId);
                if (product == null)
                    continue;

                var productPicture = await _pictureService.GetProductPictureAsync(
                 product,
                 coreItem.AttributeInfo);

                var pictureUrl = (await _pictureService.GetPictureUrlAsync(
                    productPicture,
                    _mediaSettings.CartThumbPictureSize,
                    true)).Url;

                var itemWarehouseName = primaryWarehouse?.Name;
                if (product.WarehouseId > 0)
                {
                    var productWarehouse = await _warehouseService.GetWarehouseByIdAsync(product.WarehouseId);
                    if (productWarehouse != null)
                        itemWarehouseName = productWarehouse.Name;
                }															 
                model.Items.Add(new CustomCartItemModel
                {
                    Id = coreItem.Id,
                    ProductId = coreItem.ProductId,
                    Sku = await _productService.FormatSkuAsync(product) ?? product.Sku,
						 WarehouseName = itemWarehouseName,
                   							  
                    ProductName = coreItem.ProductName,
                    ProductSeName = coreItem.ProductSeName,
                    UnitOfMeasure = "EA",																		 
                    PictureUrl = pictureUrl,
                    PictureAlt = coreItem.ProductName,
                    UnitPriceExclTax = coreItem.UnitPrice,
                    SubTotalExclTax = coreItem.SubTotal,
                    Quantity = coreItem.Quantity,
                    MinOrderQuantity = product.OrderMinimumQuantity > 0 ? product.OrderMinimumQuantity : 1,
                    MaxOrderQuantity = product.OrderMaximumQuantity > 0 ? product.OrderMaximumQuantity : 10000,
                    EditUrl = $"/cart/edit/{coreItem.Id}",
                    AllowItemEditing = coreModel.IsEditable,
                    Warnings = coreItem.Warnings
                });
            }

            if (model.Items.Any())
            {
                var shippingAddress = customer.ShippingAddressId.HasValue
                    ? await _addressService.GetAddressByIdAsync(customer.ShippingAddressId.Value)
                    : null;

                model.ShippingEstimate = await PrepareShippingEstimateModelAsync(
                    CustomFulfillmentMethod.HaveOrderDelivered,
                    shippingAddress?.City,
                    shippingAddress?.StateProvinceId,
                    shippingAddress?.ZipPostalCode,
                    shippingAddress?.CountryId);

                model.OrderSummary = await PrepareOrderSummaryModelAsync(model.ShippingEstimate);
            }
 
            return model;
        }

        public virtual async Task<CustomShippingEstimateModel> PrepareShippingEstimateModelAsync(
            CustomFulfillmentMethod method, string city, int? stateProvinceId, string zipPostalCode, int? countryId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();
            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer, ShoppingCartType.ShoppingCart, store.Id);

            var shippingModel = new CustomShippingEstimateModel
            {
                SelectedMethod = method,
                City = city,
                StateProvinceId = stateProvinceId,
                ZipPostalCode = zipPostalCode,
                CountryId = countryId ?? 0
            };

            if (stateProvinceId.HasValue)
            {
                var state = await _stateProvinceService.GetStateProvinceByIdAsync(stateProvinceId.Value);
                shippingModel.StateProvinceName = state?.Name;
            }

            shippingModel.DisplayAddressLine = string.Join(", ",
                new[] { shippingModel.StateProvinceName, city, zipPostalCode }
                    .Where(part => !string.IsNullOrWhiteSpace(part)));

            shippingModel.UseCity = _addressSettings.CityEnabled;

            var countries = await _countryService.GetAllCountriesForShippingAsync();
            shippingModel.AvailableCountries = countries
                .Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString(), Selected = c.Id == countryId })
                .ToList();

            var resolvedCountryId = countryId ?? countries.FirstOrDefault()?.Id ?? 0;
            var states = resolvedCountryId > 0
                ? await _stateProvinceService.GetStateProvincesByCountryIdAsync(resolvedCountryId)
                : new List<Core.Domain.Directory.StateProvince>();

            shippingModel.AvailableStates = states
                .Select(s => new SelectListItem { Text = s.Name, Value = s.Id.ToString(), Selected = s.Id == stateProvinceId })
                .ToList();

            if (!shippingModel.AvailableStates.Any())
            {
                shippingModel.AvailableStates.Add(new SelectListItem
                {
                    Text = await _localizationService.GetResourceAsync("Address.OtherNonUS"),
                    Value = "0"
                });
            }

            var warehouses = await _warehouseService.GetAllWarehousesAsync();
            var codes = new[] { "T", "B" };
            for (var i = 0; i < warehouses.Count && i < codes.Length; i++)
            {
                var warehouse = warehouses[i];
                var address = warehouse.AddressId > 0
                    ? await _addressService.GetAddressByIdAsync(warehouse.AddressId)
                    : null;

                shippingModel.Warehouses.Add(new CustomWarehouseAddressModel
                {
                    Code = codes[i],
                    Label = warehouse.Name,
                    FormattedAddress = FormatWarehouseAddress(address)
                });
            }

            if (method == CustomFulfillmentMethod.HaveOrderDelivered)
            {
                if (countryId is > 0 && !string.IsNullOrWhiteSpace(zipPostalCode))
                {
                    // Transient, non-persisted address purely for the rate
                    // lookup - nothing written to the DB.
                    var estimateAddress = new Core.Domain.Common.Address
                    {
                        CountryId = countryId,
                        StateProvinceId = stateProvinceId,
                        City = city,
                        ZipPostalCode = zipPostalCode,
                        CreatedOnUtc = DateTime.UtcNow
                    };

                    // *** THE existing NopCommerce shipping pipeline - same
                    // call the real checkout page makes. No parallel rate
                    // engine is introduced. ***
                    var getShippingOptionResponse = await _shippingService.GetShippingOptionsAsync(
                        cart, estimateAddress, customer, string.Empty, store.Id);

                    if (getShippingOptionResponse.Success && getShippingOptionResponse.ShippingOptions.Any())
                    {
                        var orderedOptions = getShippingOptionResponse.ShippingOptions
                            .OrderBy(so => so.Rate)
                            .ToList();

                        var previouslySelected = shippingModel.ShippingOptions
                            .FirstOrDefault(o => o.Selected)?.CombinedValue;

                        var selectedCombinedValue = !string.IsNullOrEmpty(previouslySelected) &&
                            orderedOptions.Any(so => $"{so.Name}___{so.ShippingRateComputationMethodSystemName}" == previouslySelected)
                                ? previouslySelected
                                : $"{orderedOptions[0].Name}___{orderedOptions[0].ShippingRateComputationMethodSystemName}";

                        foreach (var option in orderedOptions)
                        {
                            var optionModel = new CustomShippingOptionModel
                            {
                                Name = option.Name, 
                                SystemName = option.ShippingRateComputationMethodSystemName,
                                Description = option.Description,
                                Rate = option.Rate,
                                RateFormatted = await _priceFormatter.FormatShippingPriceAsync(option.Rate, true),
                                TransitDays = option.TransitDays,
                                EstimatedDelivery = option.TransitDays.HasValue
                                    ? DateTime.Today.AddDays(option.TransitDays.Value).ToString("ddd, dd MMM")
                                    : string.Empty
                            };

                            optionModel.Selected = optionModel.CombinedValue == selectedCombinedValue;
                            shippingModel.ShippingOptions.Add(optionModel);
                        }

                        var selected = shippingModel.ShippingOptions.First(o => o.Selected);

                        shippingModel.RateAvailable = true;
                        shippingModel.RawShippingRate = selected.Rate;
                        shippingModel.ShippingOptionName = selected.Name;
                        shippingModel.EstimatedShippingRateFormatted = selected.RateFormatted;
                        shippingModel.EstimatedDeliveryText = selected.EstimatedDelivery;
                    }
                    else
                    {
                        shippingModel.HasRateError = true;
                        shippingModel.RateErrorMessage = getShippingOptionResponse.Errors.Any()
                            ? string.Join(" ", getShippingOptionResponse.Errors)
                            : await _localizationService.GetResourceAsync("CustomCart.Shipping.RateError");
                    }
                }
                else
                {
                }
            }
            else
            {
                shippingModel.RateAvailable = true;
                shippingModel.RawShippingRate = decimal.Zero;
                shippingModel.ShippingOptionName = method == CustomFulfillmentMethod.UseOwnTransport
                    ? await _localizationService.GetResourceAsync("CustomCart.ShippingMethod.OwnTransport.Title")
                    : await _localizationService.GetResourceAsync("CustomCart.ShippingMethod.ClickCollect.Title");
                shippingModel.EstimatedShippingRateFormatted = await _priceFormatter.FormatShippingPriceAsync(decimal.Zero, true);
            }

            // --- Free shipping progress (reuses cart subtotal from the same
            //     order-total service the checkout page uses) ---
            var (_, _, _, subTotalWithDiscount, _) =
                await _orderTotalCalculationService.GetShoppingCartSubTotalAsync(cart, includingTax: false);

            shippingModel.QualifiesForFreeShipping = subTotalWithDiscount >= FreeShippingThreshold;
            shippingModel.FreeShippingThresholdFormatted = await _priceFormatter.FormatPriceAsync(FreeShippingThreshold, true, false);
            var remaining = Math.Max(0, FreeShippingThreshold - subTotalWithDiscount);
            shippingModel.AmountRemainingForFreeShippingFormatted = await _priceFormatter.FormatPriceAsync(remaining, true, false);
            shippingModel.ProgressPercent = FreeShippingThreshold <= 0
                ? 100
                : (int)Math.Min(100, Math.Round(subTotalWithDiscount / FreeShippingThreshold * 100, 0));

            return shippingModel;
        }

        public virtual async Task<CustomShippingEstimateModel> SelectShippingOptionAsync(
            string combinedValue, string city, int? stateProvinceId, string zipPostalCode, int? countryId)
        {
            var shippingModel = await PrepareShippingEstimateModelAsync(
                CustomFulfillmentMethod.HaveOrderDelivered, city, stateProvinceId, zipPostalCode, countryId);

            var chosen = shippingModel.ShippingOptions
                .FirstOrDefault(o => o.CombinedValue == combinedValue);

            if (chosen == null)
                return shippingModel;

            foreach (var option in shippingModel.ShippingOptions)
                option.Selected = option.CombinedValue == combinedValue;

            shippingModel.RawShippingRate = chosen.Rate;
            shippingModel.ShippingOptionName = chosen.Name;
            shippingModel.EstimatedShippingRateFormatted = chosen.RateFormatted;
            shippingModel.EstimatedDeliveryText = chosen.EstimatedDelivery;

            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            var stockShippingOption = new ShippingOption
            {
                Name = chosen.Name,
                Description = chosen.Description,
                Rate = chosen.Rate,
                ShippingRateComputationMethodSystemName = chosen.SystemName,
                TransitDays = chosen.TransitDays
            };

            await _genericAttributeService.SaveAttributeAsync(
                customer,
                Core.Domain.Customers.NopCustomerDefaults.SelectedShippingOptionAttribute,
                stockShippingOption,
                store.Id);

            return shippingModel;
        }

			public virtual async Task PrepareCartPdfMetadataAsync(CustomCartModel model)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            model.OrderDate = DateTime.Now;
            model.OrderStatusText = "Not Yet Placed";
            var firstName = "FirstName";
            var lastName = "LastName";
            var billingAddress = await _customerService.GetCustomerBillingAddressAsync(customer);
            var shippingAddress = await _customerService.GetCustomerShippingAddressAsync(customer);
            var addressForContact = billingAddress ?? shippingAddress;

            var fullName = $"{firstName} {lastName}".Trim();
            if (string.IsNullOrWhiteSpace(fullName) && addressForContact != null)
                fullName = $"{addressForContact.FirstName} {addressForContact.LastName}".Trim();

            model.CustomerFullName = fullName;
            model.CustomerEmail = !string.IsNullOrWhiteSpace(customer.Email)
                ? customer.Email
                : addressForContact?.Email;
            model.CustomerPhone = addressForContact?.PhoneNumber;

            model.CustomerAddressLines = new List<string>();
            if (addressForContact != null)
            {
                if (!string.IsNullOrWhiteSpace(addressForContact.Address1))
                    model.CustomerAddressLines.Add(addressForContact.Address1);

                var state = addressForContact.StateProvinceId.HasValue
                    ? await _stateProvinceService.GetStateProvinceByIdAsync(addressForContact.StateProvinceId.Value)
                    : null;

                var cityStateZip = string.Join(", ", new[]
                {
                    addressForContact.City,
                    state?.Name,
                    addressForContact.ZipPostalCode
                }.Where(s => !string.IsNullOrWhiteSpace(s)));

                if (!string.IsNullOrWhiteSpace(cityStateZip))
                    model.CustomerAddressLines.Add(cityStateZip);
            }

            model.PaymentMethodText = await _localizationService.GetResourceAsync("CustomCart.Pdf.PaymentMethod");

            model.CompanyPhone = store.CompanyPhoneNumber;
            model.CompanyWebsite = store.Url?.TrimEnd('/');

            var emailAccount = await _emailAccountService.GetEmailAccountByIdAsync(_emailAccountSettings.DefaultEmailAccountId);
            model.CompanyEmail = emailAccount?.Email;
        }																									  
        public virtual async Task<CustomOrderSummaryModel> PrepareOrderSummaryModelAsync(CustomShippingEstimateModel shippingModel)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();
            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer, ShoppingCartType.ShoppingCart, store.Id);

            return await BuildOrderSummaryAsync(cart, shippingModel?.RawShippingRate);
        }

        public virtual async Task<CustomOrderSummaryModel> ApplyCouponCodeAsync(
                       string couponCode,
                       CustomShippingEstimateModel shippingModel)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (string.IsNullOrWhiteSpace(couponCode))
            {
                await ClearAppliedCouponsAsync(customer);

                var summary =
                    await PrepareOrderSummaryModelAsync(shippingModel);

                summary.DiscountApplied = false;
                summary.DiscountCouponCode = string.Empty;
                summary.DiscountMessage =
                    await _localizationService.GetResourceAsync(
                        "CustomCart.Discount.Empty");

                return summary;
            }

            couponCode = couponCode.Trim();

            // Save coupon code for the current customer
            await _customerService.ApplyDiscountCouponCodeAsync(
                customer,
                couponCode);
           
            var summaryModel =
                await PrepareOrderSummaryModelAsync(shippingModel);

            summaryModel.DiscountMessage = summaryModel.DiscountApplied
                ? await _localizationService.GetResourceAsync("CustomCart.Discount.Applied")
                : await _localizationService.GetResourceAsync("CustomCart.Discount.NotApplicable");

            return summaryModel;
        }
        public virtual async Task<CustomOrderSummaryModel> PrepareOrderSummaryModelForConfirmOrderAsync()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();
            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer, ShoppingCartType.ShoppingCart, store.Id);

            var shippingTotal = await _orderTotalCalculationService.GetShoppingCartShippingTotalAsync(cart);

            return await BuildOrderSummaryAsync(cart, shippingTotal);
        }

        public virtual async Task ClearAppliedCouponsAsync(Customer customer)
        {
            foreach (var appliedCode in await _customerService.ParseAppliedDiscountCouponCodesAsync(customer))
            {
                await _customerService.RemoveDiscountCouponCodeAsync(customer, appliedCode);
            }
        }

        private async Task<CustomOrderSummaryModel> BuildOrderSummaryAsync(
                    IList<ShoppingCartItem> cart,
                    decimal? knownShippingRate)
        {
            var summary = new CustomOrderSummaryModel();

            // SUBTOTAL

            var (
                discountAmountInclTax,
                discountAmountExclTax,
                appliedDiscounts,
                subTotalWithoutDiscountInclTax,
                subTotalWithoutDiscountExclTax,
                subTotalWithDiscountInclTax,
                subTotalWithDiscountExclTax,
                _
            ) = await _orderTotalCalculationService
                .GetShoppingCartSubTotalsAsync(cart);

            summary.SubTotalFormatted =
                await _priceFormatter.FormatPriceAsync(
                    subTotalWithoutDiscountExclTax,
                    true,
                    false);

            // TAX

            var (taxTotal, _) =
                await _orderTotalCalculationService
                    .GetTaxTotalAsync(cart);

            summary.GstTaxFormatted =
                await _priceFormatter.FormatPriceAsync(
                    taxTotal,
                    true,
                    false);


            // DISCOUNT

            // GetShoppingCartTotalAsync is important here because
            //  discount is "Assigned to order total".
            var (
                calculatedOrderTotal,
                orderDiscountAmount,
                orderAppliedDiscounts,
                appliedGiftCards,
                redeemedRewardPoints,
                redeemedRewardPointsAmount
            ) = await _orderTotalCalculationService
                .GetShoppingCartTotalAsync(cart);

            var discountAmount =
                orderDiscountAmount > decimal.Zero
                    ? orderDiscountAmount
                    : discountAmountExclTax;

            var customerForCoupon =
                await _workContext.GetCurrentCustomerAsync();

            var appliedCodes =
                await _customerService.ParseAppliedDiscountCouponCodesAsync(
                    customerForCoupon);

            if (appliedCodes.Any())
            {
                var genuinelyValidCodes =
                    orderAppliedDiscounts
                        .Where(d => !string.IsNullOrEmpty(d.CouponCode))
                        .Select(d => d.CouponCode)
                        .ToList();

                foreach (var code in appliedCodes)
                {
                    var stillValid =
                        genuinelyValidCodes.Any(
                            validCode => validCode.Equals(code, StringComparison.InvariantCultureIgnoreCase));

                    if (!stillValid)
                    {
                        await _customerService.RemoveDiscountCouponCodeAsync(
                            customerForCoupon,
                            code);
                    }
                }

                appliedCodes =
                    await _customerService.ParseAppliedDiscountCouponCodesAsync(
                        customerForCoupon);
            }


            summary.DiscountApplied =
                discountAmount > decimal.Zero;

            if (summary.DiscountApplied)
            {
                summary.DiscountAmountFormatted =
                    await _priceFormatter.FormatPriceAsync(
                        discountAmount,
                        true,
                        false);

                summary.DiscountCouponCode =
                    string.Join(", ", appliedCodes);
            }
            else
            {
                summary.DiscountAmountFormatted = "-";
            }

            // SHIPPING

            summary.ShippingFeeIsTaxable = true;


            if (knownShippingRate.HasValue)
            {
                summary.ShippingFeeKnown = true;

                summary.ShippingFeeFormatted =
                    await _priceFormatter.FormatShippingPriceAsync(
                        knownShippingRate.Value,
                        true);

                summary.TotalShippingKnown = true;

                summary.TotalShippingFormatted =
                    summary.ShippingFeeFormatted;

                // FINAL TOTAL

                var total =
                    subTotalWithoutDiscountExclTax
                    - discountAmount
                    + knownShippingRate.Value
                    + taxTotal;

                summary.TotalFormatted =
                    await _priceFormatter.FormatPriceAsync(
                        total,
                        true,
                        false);
            }
            else
            {
                summary.ShippingFeeKnown = false;

                summary.ShippingFeeFormatted = "-";

                summary.TotalShippingKnown = false;

                summary.TotalShippingFormatted =
                    await _localizationService.GetResourceAsync(
                        "CustomCart.Summary.CalculatedAtCheckout");

                // FINAL TOTAL WITHOUT SHIPPING

                var total =
                    subTotalWithoutDiscountExclTax
                    - discountAmount
                    + taxTotal;

                summary.TotalFormatted =
                    await _priceFormatter.FormatPriceAsync(
                        total,
                        true,
                        false);
            }
            return summary;
        }
        
        private static string FormatWarehouseAddress(Core.Domain.Common.Address address)
        {
            if (address == null)
                return string.Empty;

            return string.Join(", ",
                new[] { address.Address1, address.City, $"{address.ZipPostalCode}" }
                    .Where(part => !string.IsNullOrWhiteSpace(part)));
        }
        #endregion
    }
}
