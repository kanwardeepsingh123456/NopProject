using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Domain.Common;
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

namespace Nop.Web.CustomCode.Factories
{
    public partial class CustomCartModelFactory : ICustomCartModelFactory
    {
        // Business rule: spend threshold to unlock free shipping, as shown in
        // the screenshot ("$0 ... $500.00" bar). Stock nopCommerce has no
        // built-in "free shipping threshold" setting, and we're not allowed
        // to add a DB/settings entity for this task, so it's kept as a
        // constant here. Wire this to a real ShippingSettings property (or
        // appsettings.json section) when a persistent value is needed.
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
            IWarehouseService warehouseService)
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
        }

        public virtual async Task<CustomCartModel> PrepareCustomCartModelAsync()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            // Reuse the CORE cart items (stock validation, prices, discounts,
            // tax all already applied by the platform).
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
                //var product = await _productService.GetProductByIdAsync(coreItem.ProductId);
                //if (product == null)
                //    continue;

                //var (pictureUrl, _) = await _pictureService.GetPictureUrlAsync(
                //    (await _pictureService.GetProductPictureAsync(product, coreItem.AttributesInfo))?.Id ?? 0,
                //    _mediaSettings.CartThumbPictureSize);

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

                model.Items.Add(new CustomCartItemModel
                {
                    Id = coreItem.Id,
                    ProductId = coreItem.ProductId,
                    Sku = await _productService.FormatSkuAsync(product) ?? product.Sku,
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
                // Initial load defaults to the customer's saved shipping
                // address (same source the real checkout page uses) and the
                // "Have Order Delivered" method.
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

            // Dropdown data for the "Have Order Delivered" address form -
            // same source (ICountryService/IStateProvinceService) and same
            // AddressSettings.CityEnabled flag core's own Estimate Shipping
            // popup uses. Nothing new is configured here.
            shippingModel.UseCity = _addressSettings.CityEnabled;

            // NOTE: verify these two signatures against your installed
            // nopCommerce 4.90.x build - some point releases require an
            // explicit languageId/storeId, e.g.
            // GetAllCountriesForShippingAsync(languageId, storeId) and
            // GetStateProvincesByCountryIdAsync(countryId, languageId).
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

            // Warehouse list reused by both "Use Own Transport" and
            // "Click and Collect" options - sourced from IShippingService.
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
                        var cheapest = getShippingOptionResponse.ShippingOptions
                            .OrderBy(so => so.Rate)
                            .First();

                        shippingModel.RateAvailable = true;
                        shippingModel.RawShippingRate = cheapest.Rate;
                        shippingModel.ShippingOptionName = cheapest.Name;
                        shippingModel.EstimatedShippingRateFormatted =
                            await _priceFormatter.FormatShippingPriceAsync(cheapest.Rate, true);
                        shippingModel.EstimatedDeliveryText =
                            await _localizationService.GetResourceAsync("CustomCart.Delivery.NextDay");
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
                    shippingModel.HasRateError = true;
                    shippingModel.RateErrorMessage = await _localizationService.GetResourceAsync("CustomCart.Shipping.RateError");
                }
            }
            else
            {
                // Own Transport / Click and Collect - no carrier fee.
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

        public virtual async Task<CustomOrderSummaryModel> PrepareOrderSummaryModelAsync(CustomShippingEstimateModel shippingModel)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();
            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer, ShoppingCartType.ShoppingCart, store.Id);

            return await BuildOrderSummaryAsync(cart, shippingModel?.RawShippingRate);
        }

        public virtual async Task<CustomOrderSummaryModel> ApplyCouponCodeAsync(string couponCode, CustomShippingEstimateModel shippingModel)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();
            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer, ShoppingCartType.ShoppingCart, store.Id);

            if (string.IsNullOrWhiteSpace(couponCode))
            {
                var emptySummary = await BuildOrderSummaryAsync(cart, shippingModel?.RawShippingRate);
                emptySummary.DiscountApplied = false;
                emptySummary.DiscountMessage = await _localizationService.GetResourceAsync("CustomCart.Discount.Empty");
                return emptySummary;
            }

            // Reuse the SAME customer-coupon-code storage the core checkout
            // uses (generic-attribute backed), rather than a custom table.
            // NOTE: confirm the exact extension method name/signature
            // against your installed nopCommerce 4.90.x version.
            await _customerService.ApplyDiscountCouponCodeAsync(customer, couponCode.Trim());

            var summary = await BuildOrderSummaryAsync(cart, shippingModel?.RawShippingRate);
            summary.DiscountApplied = true;
            summary.DiscountCouponCode = couponCode.Trim();
            summary.DiscountMessage = await _localizationService.GetResourceAsync("CustomCart.Discount.Applied");

            return summary;
        }

        private async Task<CustomOrderSummaryModel> BuildOrderSummaryAsync(
            IList<ShoppingCartItem> cart, decimal? knownShippingRate)
        {
            var summary = new CustomOrderSummaryModel();

            var (_, _, subTotalWithoutDiscount, _, _) =
                await _orderTotalCalculationService.GetShoppingCartSubTotalAsync(cart, includingTax: false);
            summary.SubTotalFormatted = await _priceFormatter.FormatPriceAsync(subTotalWithoutDiscount, true, false);

            var (taxTotal, _) = await _orderTotalCalculationService.GetTaxTotalAsync(cart);
            summary.GstTaxFormatted = await _priceFormatter.FormatPriceAsync(taxTotal, true, false);

            summary.ShippingFeeIsTaxable = true;

            if (knownShippingRate.HasValue)
            {
                summary.ShippingFeeKnown = true;
                summary.ShippingFeeFormatted = await _priceFormatter.FormatShippingPriceAsync(knownShippingRate.Value, true);
                summary.TotalShippingKnown = true;
                summary.TotalShippingFormatted = summary.ShippingFeeFormatted;

                var total = subTotalWithoutDiscount + knownShippingRate.Value + taxTotal;
                summary.TotalFormatted = await _priceFormatter.FormatPriceAsync(total, true, false);
            }
            else
            {
                summary.ShippingFeeKnown = false;
                summary.ShippingFeeFormatted = "-";
                summary.TotalShippingKnown = false;
                summary.TotalShippingFormatted = await _localizationService.GetResourceAsync("CustomCart.Summary.CalculatedAtCheckout");

                // Matches screenshot: Total shown WITHOUT shipping until a
                // method/rate has been confirmed.
                var total = subTotalWithoutDiscount + taxTotal;
                summary.TotalFormatted = await _priceFormatter.FormatPriceAsync(total, true, false);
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
    }
}
