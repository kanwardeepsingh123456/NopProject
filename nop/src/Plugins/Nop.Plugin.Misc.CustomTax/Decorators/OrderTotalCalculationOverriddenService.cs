using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Discounts;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Misc.CustomTax.Services;
using Nop.Services.Customers;
using Nop.Services.Orders;

namespace Nop.Plugin.Misc.CustomTax.Decorators;

/// <summary>
/// Decorator for IOrderTotalCalculationService that adds custom tax to the order total.
/// </summary>
public class OrderTotalCalculationOverriddenService : IOrderTotalCalculationService
{
    #region Fields
    
    private readonly IOrderTotalCalculationService _orderTotalCalculationService;
    private readonly ICustomTaxService _customTaxService;
    private readonly ICustomTaxContext _customTaxContext;
    private readonly IWorkContext _workContext;

    #endregion

    #region Ctor   
    public OrderTotalCalculationOverriddenService(
        IOrderTotalCalculationService orderTotalCalculationService,
        ICustomTaxService customTaxService,
        ICustomTaxContext customTaxContext,
        IWorkContext workContext)
    {
        _orderTotalCalculationService = orderTotalCalculationService;
        _customTaxService = customTaxService;
        _customTaxContext = customTaxContext;
        _workContext = workContext;
    }

    #endregion

    #region Methods

    #region GetShoppingCartSubTotalAsync

    public async Task<(decimal discountAmount, List<Discount> appliedDiscounts, decimal subTotalWithoutDiscount, decimal subTotalWithDiscount, SortedDictionary<decimal, decimal> taxRates)>
        GetShoppingCartSubTotalAsync(IList<ShoppingCartItem> cart, bool includingTax)
    
    {
        return await _orderTotalCalculationService.GetShoppingCartSubTotalAsync(cart, includingTax);
    }

    #endregion

    #region GetShoppingCartSubTotalsAsync

    public async Task<(decimal discountAmountInclTax, decimal discountAmountExclTax, List<Discount> appliedDiscounts,
        decimal subTotalWithoutDiscountInclTax, decimal subTotalWithoutDiscountExclTax,
        decimal subTotalWithDiscountInclTax, decimal subTotalWithDiscountExclTax,
        SortedDictionary<decimal, decimal> taxRates)>
        GetShoppingCartSubTotalsAsync(IList<ShoppingCartItem> cart)
    {
        return await _orderTotalCalculationService.GetShoppingCartSubTotalsAsync(cart);
    }

    #endregion

    #region AdjustShippingRateAsync

    public async Task<(decimal adjustedShippingRate, List<Discount> appliedDiscounts)>
        AdjustShippingRateAsync(decimal shippingRate, IList<ShoppingCartItem> cart, bool applyToPickupInStore = false)
    {
        return await _orderTotalCalculationService.AdjustShippingRateAsync(shippingRate, cart, applyToPickupInStore);
    }

    #endregion

    #region IsFreeShippingAsync

    public async Task<bool> IsFreeShippingAsync(IList<ShoppingCartItem> cart, decimal? subTotal = null)
    {
        return await _orderTotalCalculationService.IsFreeShippingAsync(cart, subTotal);
    }

    #endregion

    #region GetShoppingCartShippingTotalAsync (3 overloads)

    public async Task<decimal?> GetShoppingCartShippingTotalAsync(IList<ShoppingCartItem> cart)
    {
        return await _orderTotalCalculationService.GetShoppingCartShippingTotalAsync(cart);
    }

    public async Task<(decimal? shippingTotal, decimal taxRate, List<Discount> appliedDiscounts)>
        GetShoppingCartShippingTotalAsync(IList<ShoppingCartItem> cart, bool includingTax)
    {
        return await _orderTotalCalculationService.GetShoppingCartShippingTotalAsync(cart, includingTax);
    }

    /// <summary>
    /// Note: 'shippingTotaExclTax' intentionally misspelled to match the typo 
    /// in the core nopCommerce IOrderTotalCalculationService interface.
    /// </summary>
    public async Task<(decimal? shippingTotalInclTax, decimal? shippingTotaExclTax, decimal taxRate, List<Discount> appliedDiscounts)>
        GetShoppingCartShippingTotalsAsync(IList<ShoppingCartItem> cart)
    {
        return await _orderTotalCalculationService.GetShoppingCartShippingTotalsAsync(cart);
    }

    #endregion

    #region GetTaxTotalAsync

    public async Task<(decimal taxTotal, SortedDictionary<decimal, decimal> taxRates)>
        GetTaxTotalAsync(IList<ShoppingCartItem> cart, bool usePaymentMethodAdditionalFee = true)
    {
        return await _orderTotalCalculationService.GetTaxTotalAsync(cart, usePaymentMethodAdditionalFee);
    }

    #endregion

    #region GetShoppingCartTotalAsync ⭐ KEY METHOD TO DECORATE

    public async Task<(decimal? shoppingCartTotal, decimal discountAmount, List<Discount> appliedDiscounts,
        List<AppliedGiftCard> appliedGiftCards, int redeemedRewardPoints, decimal redeemedRewardPointsAmount)>
        GetShoppingCartTotalAsync(IList<ShoppingCartItem> cart, bool? useRewardPoints = null, bool usePaymentMethodAdditionalFee = true)
    {
        // 1. Call the original service to get base totals
        var result = await _orderTotalCalculationService.GetShoppingCartTotalAsync(cart, useRewardPoints, usePaymentMethodAdditionalFee);

        // 2. Calculate custom tax
        var customer = await _workContext.GetCurrentCustomerAsync();
        var taxResult = await _customTaxService.CalculateCustomTaxAsync(customer, cart);

        // 3. Store in scoped context for view components to display the line item
        _customTaxContext.CurrentResult = taxResult;

        // 4. Add custom tax to shopping cart total if applied
        if (taxResult.IsTaxApplied && result.shoppingCartTotal.HasValue)
        {
             result.shoppingCartTotal += taxResult.CustomTaxAmount;
        }

        return result;
    }

    #endregion

    #region CalculatePaymentAdditionalFeeAsync

    public async Task<decimal> CalculatePaymentAdditionalFeeAsync(IList<ShoppingCartItem> cart, decimal fee, bool usePercentage)
    {
        return await _orderTotalCalculationService.CalculatePaymentAdditionalFeeAsync(cart, fee, usePercentage);
    }

    #endregion

    #region UpdateOrderTotalsAsync

    public async Task UpdateOrderTotalsAsync(UpdateOrderParameters updateOrderParameters, IList<ShoppingCartItem> restoredCart)
    {
        await _orderTotalCalculationService.UpdateOrderTotalsAsync(updateOrderParameters, restoredCart);
    }

    #endregion

    #region ConvertRewardPointsToAmountAsync

    public async Task<decimal> ConvertRewardPointsToAmountAsync(int rewardPoints)
    {
        return await _orderTotalCalculationService.ConvertRewardPointsToAmountAsync(rewardPoints);
    }

    #endregion

    #region CheckMinimumRewardPointsToUseRequirement

    public bool CheckMinimumRewardPointsToUseRequirement(int rewardPoints)
    {
        return _orderTotalCalculationService.CheckMinimumRewardPointsToUseRequirement(rewardPoints);
    }

    #endregion

    #region CalculateApplicableOrderTotalForRewardPoints

    public decimal CalculateApplicableOrderTotalForRewardPoints(decimal orderShippingInclTax, decimal orderTotal)
    {
        return _orderTotalCalculationService.CalculateApplicableOrderTotalForRewardPoints(orderShippingInclTax, orderTotal);
    }

    #endregion

    #region CalculateRewardPointsAsync

    public async Task<int> CalculateRewardPointsAsync(Customer customer, decimal amount)
    {
        return await _orderTotalCalculationService.CalculateRewardPointsAsync(customer, amount);
    }

    #endregion

    #endregion
}