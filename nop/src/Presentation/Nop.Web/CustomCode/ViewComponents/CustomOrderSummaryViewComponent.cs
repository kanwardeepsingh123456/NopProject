using Microsoft.AspNetCore.Mvc;
using Nop.Web.CustomCode.Factories;
using Nop.Web.CustomCode.Models;

namespace Nop.Web.CustomCode.ViewComponents
{
    /// <summary>
    /// Renders the "Order Summary" panel 
    /// </summary>
    public class CustomOrderSummaryViewComponent : ViewComponent
    {
        #region Fields

        private readonly ICustomCartModelFactory _customCartModelFactory;
        #endregion

        #region Ctor
        public CustomOrderSummaryViewComponent(ICustomCartModelFactory customCartModelFactory)
        {
            _customCartModelFactory = customCartModelFactory;
        }
        #endregion

        #region Methods
        public async Task<IViewComponentResult> InvokeAsync(CustomOrderSummaryModel summaryModel = null)
        {
            if (summaryModel == null)
            {
                var shipping = await _customCartModelFactory.PrepareShippingEstimateModelAsync(
                    CustomFulfillmentMethod.HaveOrderDelivered, city: null, stateProvinceId: null, zipPostalCode: null, countryId: null);
                summaryModel = await _customCartModelFactory.PrepareOrderSummaryModelAsync(shipping);
            }

            return View(summaryModel);
        }
        #endregion

    }
}
