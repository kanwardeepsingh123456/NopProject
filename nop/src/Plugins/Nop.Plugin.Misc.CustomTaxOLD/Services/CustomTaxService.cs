using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Misc.CustomTax.Models;
using Nop.Plugin.Misc.CustomTax.Services;
using Nop.Plugin.Misc.CustomTax.Settings;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Orders;
using Nop.Services.Stores;

namespace Nop.Plugin.Misc.CustomTax.Services;

public class CustomTaxService : ICustomTaxService
{
    #region Fields
    private readonly IPriceCalculationService _priceCalculationService;
    private readonly ISettingService _settingService;
    protected readonly IShoppingCartService _shoppingCartService;
    protected readonly IStoreService _storeService;
    protected readonly IProductService _productService;
    protected readonly IStoreContext _storeContext;
    protected readonly IPriceFormatter _priceFormatter;
    protected readonly ILocalizationService _localizationService;
    #endregion

    #region Ctor
    public CustomTaxService(
       IPriceCalculationService priceCalculationService,
       ISettingService settingService,
       IShoppingCartService shoppingCartService,
       IStoreService storeService,
       IProductService productService,
       IStoreContext storeContext,
       IPriceFormatter priceFormatter,
       ILocalizationService localizationService)
    {
        _priceCalculationService = priceCalculationService;
        _settingService = settingService;
        _shoppingCartService = shoppingCartService;
        _storeService = storeService;
        _productService = productService;
        _storeContext = storeContext;
        _priceFormatter = priceFormatter;
        _localizationService = localizationService;
    }
    #endregion

    #region Methods



    /// <summary>
    /// Calculates the custom tax for the customer's shopping cart based on the plugin settings.
    ///
    /// Business rules:
    /// <list type="number">
    /// <item>
    /// Returns no tax if the Custom Tax plugin is disabled.
    /// </item>
    /// <item>
    /// Returns no tax if the shopping cart is null or contains no items.
    /// </item>
    /// <item>
    /// Applies custom tax only when the cart contains exactly one distinct product.
    /// </item>
    /// <item>
    /// Calculates the product's final price (excluding tax and after discounts), multiplies it by the quantity,
    /// and uses the resulting amount as the taxable base.
    /// </item>
    /// <item>
    /// Computes the tax using the configured tax percentage.
    /// </item>
    /// <item>
    /// Caps the calculated tax at the configured maximum tax amount (<c>MaxTax</c>).
    /// </item>
    /// <item>
    /// Returns a <see cref="CustomTaxResultModel"/> containing the calculated tax amount,
    /// effective tax percentage, taxable product price, maximum tax limit,
    /// and an indicator specifying whether custom tax was applied.
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="customer">The customer whose shopping cart is being evaluated.</param>
    /// <param name="cart">The shopping cart items for which the custom tax is calculated.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains
    /// a <see cref="CustomTaxResultModel"/> with the calculated custom tax details.
    /// If the tax is not applicable, an empty result model is returned.
    /// </returns>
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

    /// <summary>
    /// Retrieves the custom tax breakdown for the current customer's shopping cart.
    ///
    /// The method loads the customer's current shopping cart, calculates the applicable
    /// custom tax, and constructs a breakdown model that can be displayed in the order
    /// summary or checkout pages.
    ///
    /// If no custom tax is applicable, an empty <see cref="CustomTaxBreakdownModel"/>
    /// is returned with <see cref="CustomTaxBreakdownModel.IsTaxApplied"/> set to <c>false</c>.
    /// When custom tax is applied, the method adds a localized tax line containing the
    /// tax name, raw amount, and formatted amount.
    /// </summary>
    /// <param name="customer">The customer whose shopping cart tax breakdown is being retrieved.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains a
    /// <see cref="CustomTaxBreakdownModel"/> representing the custom tax breakdown
    /// for the customer's current shopping cart.
    /// </returns>
    public async Task<CustomTaxBreakdownModel> GetCurrentCartTaxBreakdownAsync(Customer customer)
    {
        var result = new CustomTaxBreakdownModel();

        var store = await _storeContext.GetCurrentStoreAsync();

        var cart = await _shoppingCartService.GetShoppingCartAsync(
            customer,
            ShoppingCartType.ShoppingCart,
            store.Id);

        var taxResult = await CalculateCustomTaxAsync(customer, cart);

        result.IsTaxApplied = taxResult.IsTaxApplied;

        if (!taxResult.IsTaxApplied || taxResult.CustomTaxAmount <= 0)
            return result;

        result.Lines.Add(new CustomTaxLineModel
        {
            Name = await _localizationService.GetResourceAsync("admin.configuration.customtax"),
            Amount = taxResult.CustomTaxAmount,
            FormattedAmount = await _priceFormatter.FormatPriceAsync(taxResult.CustomTaxAmount)
        });

        return result;
    }

    #endregion

}