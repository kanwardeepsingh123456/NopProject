using Nop.Core.Domain.Customers;
using Nop.Web.CustomCode.Models;

namespace Nop.Web.Factories
{
    /// <summary>
    /// Single source of shipping/order-summary calculation for the custom
    /// cart page. Both the ViewComponents (initial render) and the AJAX
    /// controller actions (re-render on user interaction) call these same
    /// methods - there is exactly one code path that touches
    /// IShippingService / IOrderTotalCalculationService.
    /// </summary>
   // public partial interface ICustomCartModelFactory
    public partial interface IShoppingCartModelFactory
    {
        /// <summary>Builds the full cart page model, including the default shipping estimate + order summary.</summary>
        Task<CustomCartModel> PrepareCustomCartModelAsync();


        /// <summary>
        /// Reuses IShippingService.GetShippingOptionsAsync (the same
        /// pipeline the real checkout page calls) to estimate a rate for
        /// the given fulfillment method/address. Never persists anything.
        /// </summary>
        Task<CustomShippingEstimateModel> PrepareShippingEstimateModelAsync(
            CustomFulfillmentMethod method, string city, int? stateProvinceId, string zipPostalCode, int? countryId);

        /// <summary>
		 /// Re-resolves the shipping options for the given address (same
        /// PrepareShippingEstimateModelAsync call, no separate rate logic),
        /// marks the option matching <paramref name="combinedValue"/>
        /// ("Name___SystemName") as selected, and persists it to
        /// Nop.Core.Domain.Customers.NopCustomerDefaults.SelectedShippingOptionAttribute
        /// via the stock IGenericAttributeService - the exact same
        /// attribute stock nopCommerce's ShoppingCartController.SelectShippingOption
        /// and CheckoutController.OpcSaveShippingMethod both read/write, so
        /// a selection made here is immediately visible to checkout.
        /// </summary>
        Task<CustomShippingEstimateModel> SelectShippingOptionAsync(
            string combinedValue, string city, int? stateProvinceId, string zipPostalCode, int? countryId);

        /// <summary>																
		/// Populates the PDF-only header/footer fields on an already-built
        /// CustomCartModel (order date/status, customer/invoice-to details,
        /// company contact info, payment terms). Only called from the
        /// Download PDF action - the normal Cart page never calls this, so
        /// existing Cart page behavior is unaffected.
        /// </summary>
        Task PrepareCartPdfMetadataAsync(CustomCartModel model);

        /// <summary>																   
        /// Builds the Order Summary model from the current cart plus an
        /// already-calculated shipping estimate (reuses
        /// IOrderTotalCalculationService for sub-total/tax/total).
        /// </summary>
        Task<CustomOrderSummaryModel> PrepareOrderSummaryModelAsync(CustomShippingEstimateModel shippingModel);

        /// <summary>
        /// Applies a coupon code (via the customer's existing coupon-code
        /// storage, same as core checkout) and returns the recalculated
        /// Order Summary for the given shipping context.
        /// </summary>
        Task<CustomOrderSummaryModel> ApplyCouponCodeAsync(string couponCode, CustomShippingEstimateModel shippingModel);

        /// <summary>
        /// Builds the Order Summary for the Step 4 (Confirm Order) page
        /// using the REAL, already-committed totals from
        /// IOrderTotalCalculationService - the customer's actually-saved
        /// shipping option (from the real OpcSaveShippingMethod action) and
        /// the real shopping-cart grand total (discounts/gift
        /// cards/reward points/tax all included) - rather than the
        /// transient Step 2 estimate.
        /// </summary>
        Task<CustomOrderSummaryModel> PrepareOrderSummaryModelForConfirmOrderAsync();

        /// <summary>
        /// Removes every currently-applied coupon code from the given
        /// customer (via the same ICustomerService coupon-code storage
        /// used by ApplyCouponCodeAsync/RemoveDiscountCouponCodeAsync).
        /// Shared by "Remove coupon" and the empty-cart flow so a coupon
        /// never survives into the next cart/order.
        /// </summary>
        Task ClearAppliedCouponsAsync(Customer customer);
    }
}
