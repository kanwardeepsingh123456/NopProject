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
        IShoppingCartService  shoppingCartService,
        IStoreService  storeService,
        IProductService productService,
        IStoreContext storeContext,
        IPriceFormatter priceFormatter,
        ILocalizationService localizationService)
    {
        _priceCalculationService = priceCalculationService;
        _settingService = settingService;
        _shoppingCartService=shoppingCartService;
        _storeService=storeService;
        _productService=productService;
        _storeContext=storeContext;
        _priceFormatter=priceFormatter;
        _localizationService=localizationService;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Calculates custom tax for the specified customer's shopping cart based on plugin configuration rules.
    ///
    /// This method applies business logic defined in <see cref="CustomTaxSettings"/>:
    /// <list type="number">
    /// <item>Returns no tax if the plugin is disabled.</item>
    /// <item>Returns no tax if the cart is empty.</item>
    /// <item>Applies tax only when exactly one distinct product exists in the cart.</item>
    /// <item>Calculates tax based on the product's final price (excluding tax and after discounts).</item>
    /// <item>Caps the calculated tax at the configured maximum tax amount.</item>
    /// </list>
    /// </summary>
    /// <param name="customer">The customer whose shopping cart is being evaluated.</param>
    /// <param name="cart">The list of shopping cart items to calculate tax for.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains a
    /// <see cref="CustomTaxResultModel"/> with calculated tax details, including
    /// tax amount, percentage, product base price, and whether tax was applied.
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
    /// Retrieves the custom tax breakdown for the current customer's shopping cart in the current store context.
    ///
    /// This method:
    /// <list type="number">
    /// <item>Loads the current store from the store context.</item>
    /// <item>Retrieves the customer's shopping cart items for that store.</item>
    /// <item>Calculates custom tax using business rules defined in <see cref="CalculateCustomTaxAsync"/>.</item>
    /// <item>Builds a breakdown model that can be used in the order summary or checkout pages.</item>
    /// </list>
    ///
    /// If no custom tax is applicable or the calculated amount is zero, an empty breakdown model is returned.
    /// Otherwise, a tax line is added containing the localized tax name and formatted amount.
    /// </summary>
    /// <param name="customer">The customer whose current shopping cart tax breakdown is being calculated.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains a
    /// <see cref="CustomTaxBreakdownModel"/> representing the custom tax lines for display in checkout/order summary.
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