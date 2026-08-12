using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Web.CustomCode.Factories;
using Nop.Web.CustomCode.Models;

namespace Nop.Web.CustomCode.ViewComponents
{
    /// <summary>
    /// Renders the "Shipping Method" panel: the 3 fulfillment radio options.
    /// The "Have Order Delivered" option nests the EstimateShipping
    /// component. Invoked from Cart.cshtml via:
    ///   @await Component.InvokeAsync("ShippingMethod", new { shippingModel = Model.ShippingEstimate })
    /// and re-rendered by CustomShoppingCartController's AJAX actions using
    /// the SAME "~/CustomCode/Views/Shared/Components/ShippingMethod/Default.cshtml"
    /// partial, so there is exactly one markup source.
    /// </summary>
    public class ShippingMethodViewComponent : ViewComponent
    {
        private readonly ICustomCartModelFactory _customCartModelFactory;

        public ShippingMethodViewComponent(ICustomCartModelFactory customCartModelFactory)
        {
            _customCartModelFactory = customCartModelFactory;
        }

        /// <param name="shippingModel">
        /// Optional pre-built model (used on the initial page render, where
        /// CustomCartModelFactory.PrepareCustomCartModelAsync already
        /// computed it). If null, defaults to "Have Order Delivered" with no
        /// address, matching a fresh/empty estimate state.
        /// </param>
        public async Task<IViewComponentResult> InvokeAsync(CustomShippingEstimateModel shippingModel = null)
        {
            shippingModel ??= await _customCartModelFactory.PrepareShippingEstimateModelAsync(
                CustomFulfillmentMethod.HaveOrderDelivered, city: null, stateProvinceId: null, zipPostalCode: null, countryId: null);

            return View(shippingModel);
        }
    }
}
