using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Misc.CustomTax.Models;
using Nop.Services.Common;
using Nop.Services.Orders;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.Misc.CustomTax.Components;

public class AdminOrderDetailsCustomTaxViewComponent : NopViewComponent
{
    private readonly IGenericAttributeService _genericAttributeService;
    private readonly IOrderService _orderService;

    public AdminOrderDetailsCustomTaxViewComponent(
        IGenericAttributeService genericAttributeService,
        IOrderService orderService)
    {
        _genericAttributeService = genericAttributeService;
        _orderService = orderService;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
    {
        Order order = null;
        if (additionalData is Order directOrder)
            order = directOrder;
        else if (additionalData != null)
        {
            var orderIdProperty = additionalData.GetType().GetProperty("Id");
            if (orderIdProperty != null)
            {
                var orderId = Convert.ToInt32(orderIdProperty.GetValue(additionalData));
                if (orderId > 0)
                    order = await _orderService.GetOrderByIdAsync(orderId);
            }
        }

        if (order == null)
            return Content(string.Empty);

        var amount = await _genericAttributeService.GetAttributeAsync<decimal>(order, "CustomTax.Amount");
        if (amount <= 0)
            return Content(string.Empty);

        var percent = await _genericAttributeService.GetAttributeAsync<decimal>(order, "CustomTax.Percent");

        var model = new CustomTaxResultModel
        {
            CustomTaxAmount = amount,
            AppliedTaxPercent = percent,
            IsTaxApplied = true
        };

        return View("~/Plugins/Misc.CustomTax/Views/Components/AdminOrderDetailsCustomTax/Default.cshtml", model);
    }
}
