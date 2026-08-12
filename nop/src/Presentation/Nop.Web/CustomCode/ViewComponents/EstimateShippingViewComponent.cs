using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Web.CustomCode.Factories;
using Nop.Web.CustomCode.Models;

namespace Nop.Web.CustomCode.ViewComponents
{
    /// <summary>
    /// Renders the "Estimate Shipping" sub-block shown inside the
    /// "Have Order Delivered" option: address summary + "Change Postal
    /// Code" link, the estimated rate (or error), and the free-shipping
    /// progress bar. Nested from ShippingMethod/Default.cshtml via:
    ///   @await Component.InvokeAsync("EstimateShipping", new { shippingModel = Model })
    /// All figures come from CustomShippingEstimateModel, which was built by
    /// CustomCartModelFactory.PrepareShippingEstimateModelAsync using the
    /// core IShippingService pipeline - this component only renders.
    /// </summary>
    public class EstimateShippingViewComponent : ViewComponent
    {
        private readonly ICustomCartModelFactory _customCartModelFactory;

        public EstimateShippingViewComponent(ICustomCartModelFactory customCartModelFactory)
        {
            _customCartModelFactory = customCartModelFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync(CustomShippingEstimateModel shippingModel = null)
        {
            shippingModel ??= await _customCartModelFactory.PrepareShippingEstimateModelAsync(
                CustomFulfillmentMethod.HaveOrderDelivered, city: null, stateProvinceId: null, zipPostalCode: null, countryId: null);

            return View(shippingModel); 
        }
    }
}
