using System.Threading.Tasks;
using Nop.Web.CustomCode.Models;

namespace Nop.Web.CustomCode.Factories
{
    /// <summary>
    /// Single source of shipping/order-summary calculation for the custom
    /// cart page. Both the ViewComponents (initial render) and the AJAX
    /// controller actions (re-render on user interaction) call these same
    /// methods - there is exactly one code path that touches
    /// IShippingService / IOrderTotalCalculationService.
    /// </summary>
    public partial interface ICustomCartModelFactory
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
    }
}
