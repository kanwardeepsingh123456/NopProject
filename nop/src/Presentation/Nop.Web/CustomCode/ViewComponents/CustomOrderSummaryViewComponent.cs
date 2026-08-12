using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Web.CustomCode.Factories;
using Nop.Web.CustomCode.Models;

namespace Nop.Web.CustomCode.ViewComponents
{
    /// <summary>
    /// Renders the "Order Summary" panel (PO number, coupon, Sub-Total,
    /// Shipping fee, Total Shipping, GST Tax, Total, Checkout button).
    /// Invoked from Cart.cshtml via:
    ///   @await Component.InvokeAsync("OrderSummary", new { summaryModel = Model.OrderSummary })
    /// and re-rendered by the AJAX actions using the same
    /// "~/CustomCode/Views/Shared/Components/OrderSummary/Default.cshtml".
    /// </summary>
    public class CustomOrderSummaryViewComponent : ViewComponent
    {
        private readonly ICustomCartModelFactory _customCartModelFactory;

        public CustomOrderSummaryViewComponent(ICustomCartModelFactory customCartModelFactory)
        {
            _customCartModelFactory = customCartModelFactory;
        }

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
    }
}
