using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Misc.CustomTax.Models;
using Nop.Plugin.Misc.CustomTax.Services;
using Nop.Plugin.Misc.CustomTax.Settings;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Orders;
using Nop.Services.Stores;
using Nop.Core.Domain.Directory;
using Nop.Services.Directory;
using Nop.Services.Localization;

namespace Nop.Plugin.Misc.CustomTax.Services;

public class CustomTaxService : ICustomTaxService
{
    private readonly IPriceCalculationService _priceCalculationService;
    private readonly ISettingService _settingService;
    protected readonly IShoppingCartService _shoppingCartService;
    protected readonly IStoreService _storeService;
    protected readonly IProductService _productService;
    protected readonly IWorkContext _workContext;
    protected readonly ICurrencyService _currencyService;
    protected readonly ILocalizationService _localizationService;
    protected readonly ICustomTaxContext _customTaxContext;

    public CustomTaxService(
        IPriceCalculationService priceCalculationService,
        ISettingService settingService,
        IShoppingCartService shoppingCartService,
        IStoreService storeService,
        IProductService productService,
        IWorkContext workContext,
        ICurrencyService currencyService,
        ILocalizationService localizationService,
        ICustomTaxContext customTaxContext)
    {
        _priceCalculationService = priceCalculationService;
        _settingService = settingService;
        _shoppingCartService = shoppingCartService;
        _storeService = storeService;
        _productService = productService;
        _workContext = workContext;
        _currencyService = currencyService;
        _localizationService = localizationService;
        _customTaxContext = customTaxContext;
    }

    //public async Task<CustomTaxResultModel> CalculateCustomTaxAsync(
    //    Customer customer,
    //    IList<ShoppingCartItem> cart)
    //{
    //    var noTax = new CustomTaxResultModel();

    //    var settings = await _settingService.LoadSettingAsync<CustomTaxSettings>();

    //    // Rule 1: Plugin disabled
    //    if (!settings.Enabled)
    //        return noTax;

    //    // Rule 3: Empty cart
    //    if (cart is null || cart.Count == 0)
    //        return noTax;

    //    // Rule 2: More than one distinct product
    //    var distinctProductIds = cart
    //        .Where(item => item.ShoppingCartType == ShoppingCartType.ShoppingCart)
    //        .Select(item => item.ProductId)
    //        .Distinct()
    //        .ToList();

    //    if (distinctProductIds.Count != 1)
    //        return noTax;

    //    // Rule 4: Exactly one product — calculate base price
    //    var cartItem = cart
    //        .First(item => item.ShoppingCartType == ShoppingCartType.ShoppingCart);

    //    var unitPriceExclTax = await _shoppingCartService.GetUnitPriceAsync(
    //        cartItem, includeDiscounts: true);

    //    // We need the price excluding tax for the base calculation
    //    var (finalPriceExclTax, _, _, _) = await _priceCalculationService.GetFinalPriceAsync(
    //        cartItem.Product,
    //        customer,
    //        cartItem.ShoppingCartType,
    //        cartItem.StoreId,
    //        includeDiscounts: true,
    //        quantity: cartItem.Quantity);

    //    var productBasePrice = finalPriceExclTax * cartItem.Quantity;

    //    var calculatedTax = productBasePrice * settings.TaxPercent / 100m;

    //    // Rule 5: Cap at MaxTax
    //    var appliedTax = Math.Min(calculatedTax, settings.MaxTax);

    //    return new CustomTaxResultModel
    //    {
    //        CustomTaxAmount = Math.Round(appliedTax, 2),
    //        TaxPercent = settings.TaxPercent,
    //        AppliedTaxPercent = calculatedTax > settings.MaxTax
    //            ? Math.Round(settings.MaxTax / productBasePrice * 100m, 4)
    //            : settings.TaxPercent,
    //        MaxTax = settings.MaxTax,
    //        ProductPrice = Math.Round(productBasePrice, 2),
    //        IsTaxApplied = appliedTax > 0
    //    };
    //}

    public async Task<CustomTaxResultModel> CalculateCustomTaxAsync(
         Customer customer,
         IList<ShoppingCartItem> cart)
    {
        var noTax = new CustomTaxResultModel();

        var settings = await _settingService.LoadSettingAsync<CustomTaxSettings>();

        // Rule 1: Plugin disabled
        if (!settings.Enabled)
            return noTax;

        // Rule 3: Empty cart
        if (cart is null || cart.Count == 0)
            return noTax;

        // Rule 2: More than one distinct product
        var distinctProductIds = cart
            .Where(item => item.ShoppingCartType == ShoppingCartType.ShoppingCart)
            .Select(item => item.ProductId)
            .Distinct()
            .ToList();

        if (distinctProductIds.Count != 1)
            return noTax;

        // Rule 4: Exactly one product — calculate base price
        var cartItem = cart
            .First(item => item.ShoppingCartType == ShoppingCartType.ShoppingCart);

        // Fetch the Product entity using the ProductId
        var product = await _productService.GetProductByIdAsync(cartItem.ProductId);
        if (product is null)
            return noTax;

        // Get the store associated with the cart item
        var store = await _storeService.GetStoreByIdAsync(cartItem.StoreId);

        // Call GetFinalPriceAsync with the correct parameters
        var finalPriceResult = await _priceCalculationService.GetFinalPriceAsync(
            product,              // <-- Fixed: Use the fetched 'product' entity
            customer,
            store,
            null,                 // overriddenProductPrice
            0m,                   // additionalCharge
            true,                 // includeDiscounts
            cartItem.Quantity,
            null,                 // rentalStartDate
            null);                // rentalEndDate

        decimal finalPriceExclTax = finalPriceResult.finalPrice;

        var productBasePrice = finalPriceExclTax * cartItem.Quantity;

        var calculatedTax = productBasePrice * settings.TaxPercent / 100m;

        // Rule 5: Cap at MaxTax
        var appliedTax = Math.Min(calculatedTax, settings.MaxTax);

        return new CustomTaxResultModel
        {
            CustomTaxAmount = Math.Round(appliedTax, 2),
            TaxPercent = settings.TaxPercent,
            AppliedTaxPercent = calculatedTax > settings.MaxTax
                ? Math.Round(settings.MaxTax / productBasePrice * 100m, 4)
                : settings.TaxPercent,
            MaxTax = settings.MaxTax,
            ProductPrice = Math.Round(productBasePrice, 2),
            IsTaxApplied = appliedTax > 0
        };
    }
    public Task<decimal> GetCustomTaxAsync()
    {
        // Return the custom tax amount stored in the context during decorator call
        return Task.FromResult(_customTaxContext.CurrentResult?.CustomTaxAmount ?? 0m);
    }

    public async Task<string> GetFormattedCustomTaxAsync()
    {
        // Get the tax amount from context
        var taxAmount = _customTaxContext.CurrentResult?.CustomTaxAmount ?? 0m;

        if (taxAmount <= 0)
            return string.Empty;

        // Get the current store's working currency
        var currency = await _workContext.GetWorkingCurrencyAsync();
        if (currency is null)
            return taxAmount.ToString("N2");

        // Format using nopCommerce's currency formatting
        var formattedAmount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(
            taxAmount,
            currency);

        return formattedAmount.ToString("N2");
    }

}

