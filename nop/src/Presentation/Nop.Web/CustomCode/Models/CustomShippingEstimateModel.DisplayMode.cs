namespace Nop.Web.CustomCode.Models
{
    /// <summary>
    /// Extends the existing CustomShippingEstimateModel (unmodified,
    /// original file untouched) with the display-mode flag needed by
    /// the "EstimateShipping" ViewComponent. Kept in its own
    /// file so the original CustomShippingEstimateModel.cs never needs
    /// to be edited.
    /// </summary>
    public partial record CustomShippingEstimateModel
    {
        /// <summary>
        /// Set by CustomShoppingCartEstimateShippingViewComponent so the
        /// shared Razor partials know whether they're rendering inside
        /// the Cart popup or inline on Checkout Step 2.
        /// </summary>
        public ShippingDisplayMode DisplayMode { get; set; } = ShippingDisplayMode.Inline;
    }
}
