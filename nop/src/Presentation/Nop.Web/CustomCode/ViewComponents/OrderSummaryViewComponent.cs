using Microsoft.AspNetCore.Mvc;
using Nop.Web.CustomCode.Models;
using Nop.Web.Framework.Components;

namespace Nop.Web.Components
{
    /// <summary>
    /// Renders the "Order Summary" panel 
    /// </summary>
    public partial  class OrderSummaryViewComponent : NopViewComponent
    {        
        #region Methods
        public async Task<IViewComponentResult> InvokeAsync(CustomOrderSummaryModel summaryModel = null)
        {
            if (summaryModel == null)
            {
                var shipping = await _shoppingCartModelFactory.PrepareShippingEstimateModelAsync(
                    CustomFulfillmentMethod.HaveOrderDelivered, city: null, stateProvinceId: null, zipPostalCode: null, countryId: null);
                summaryModel = await _shoppingCartModelFactory.PrepareOrderSummaryModelAsync(shipping);
            }

            return View(summaryModel);
        }
        #endregion

    }
}
