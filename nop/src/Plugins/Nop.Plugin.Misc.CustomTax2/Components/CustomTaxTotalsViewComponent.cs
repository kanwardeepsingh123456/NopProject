using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Misc.CustomTax.Models;
using Nop.Plugin.Misc.CustomTax.Services;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Orders;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.Misc.CustomTax.Components;

public class CustomTaxTotalsViewComponent : NopViewComponent
{
    private readonly ICustomTaxContext _customTaxContext;
    private readonly ICustomTaxService _customTaxService;
    private readonly IGenericAttributeService _genericAttributeService;
    private readonly IOrderService _orderService;
    private readonly IPriceFormatter _priceFormatter;
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IStoreContext _storeContext;
    private readonly IWorkContext _workContext;

    public CustomTaxTotalsViewComponent(
        ICustomTaxContext customTaxContext,
        ICustomTaxService customTaxService,
        IGenericAttributeService genericAttributeService,
        IOrderService orderService,
        IPriceFormatter priceFormatter,
        IShoppingCartService shoppingCartService,
        IStoreContext storeContext,
        IWorkContext workContext)
    {
        _customTaxContext = customTaxContext;
        _customTaxService = customTaxService;
        _genericAttributeService = genericAttributeService;
        _orderService = orderService;
        _priceFormatter = priceFormatter;
        _shoppingCartService = shoppingCartService;
        _storeContext = storeContext;
        _workContext = workContext;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
    {
        CustomTaxResultModel result = null;

        // 1) Try scoped context (may already be set by OrderTotals on later pages)
        if (_customTaxContext.CurrentResult?.IsTaxApplied == true)
            result = _customTaxContext.CurrentResult;

        // 2) Calculate from cart (fixes widget-before-totals ordering)
        if (result == null)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();
            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer, ShoppingCartType.ShoppingCart, store.Id);

            if (cart.Any())
            {
                result = await _customTaxService.CalculateCustomTaxAsync(customer, cart);
                _customTaxContext.CurrentResult = result; // share with popup widget
            }
        }

        // 3) Order details page — read persisted attributes
        if ((result == null || !result.IsTaxApplied) && additionalData != null)
        {
            Order order = additionalData as Order;
            if (order == null && additionalData is int orderId)
                order = await _orderService.GetOrderByIdAsync(orderId);

            if (order != null)
            {
                var amount = await _genericAttributeService.GetAttributeAsync<decimal>(order, "CustomTax.Amount");
                if (amount > 0)
                {
                    result = new CustomTaxResultModel
                    {
                        CustomTaxAmount = amount,
                        AppliedTaxPercent = await _genericAttributeService.GetAttributeAsync<decimal>(order, "CustomTax.Percent"),
                        IsTaxApplied = true
                    };
                }
            }
        }

        if (result == null || !result.IsTaxApplied || result.CustomTaxAmount <= 0)
            return Content(string.Empty);

        result.FormattedAmount = await _priceFormatter.FormatPriceAsync(result.CustomTaxAmount, true, false);

         return View("~/Plugins/Misc.CustomTax/Views/Components/CustomTaxTotals/Default.cshtml", result);
         
    }
}
//using Microsoft.AspNetCore.Mvc;
//using Nop.Core.Domain.Orders;
//using Nop.Plugin.Misc.CustomTax.Models;
//using Nop.Plugin.Misc.CustomTax.Services;
//using Nop.Services.Common;
//using Nop.Services.Orders;
//using Nop.Web.Framework.Components;
//using Nop.Web.Models.Order;

//namespace Nop.Plugin.Misc.CustomTax.Components;

//public class CustomTaxTotalsViewComponent : NopViewComponent
//{
//    private readonly ICustomTaxContext _customTaxContext;
//    private readonly IGenericAttributeService _genericAttributeService;
//    private readonly IOrderService _orderService;

//    public CustomTaxTotalsViewComponent(
//        ICustomTaxContext customTaxContext,
//        IGenericAttributeService genericAttributeService,
//        IOrderService orderService)
//    {
//        _customTaxContext = customTaxContext;
//        _genericAttributeService = genericAttributeService;
//        _orderService = orderService;
//    }

//    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
//    {
//        CustomTaxResultModel result = null;

//        if (_customTaxContext.CurrentResult != null && _customTaxContext.CurrentResult.IsTaxApplied)
//        {
//            result = _customTaxContext.CurrentResult;
//        }
//        else if (additionalData != null)
//        {
//            Order order = null;
//            if (additionalData is Order directOrder)
//                order = directOrder;
//            else if (additionalData is OrderDetailsModel orderDetailsModel)
//                order = await _orderService.GetOrderByIdAsync(orderDetailsModel.Id);

//            if (order != null)
//            {
//                var amount = await _genericAttributeService.GetAttributeAsync<decimal>(order, "CustomTax.Amount");
//                if (amount > 0)
//                {
//                    var percent = await _genericAttributeService.GetAttributeAsync<decimal>(order, "CustomTax.Percent");
//                    result = new CustomTaxResultModel
//                    {
//                        CustomTaxAmount = amount,
//                        AppliedTaxPercent = percent,
//                        IsTaxApplied = true
//                    };
//                }
//            }
//        }

//        if (result == null || !result.IsTaxApplied || result.CustomTaxAmount <= 0)
//            return Content(string.Empty);

//        return View("~/Plugins/Misc.CustomTax/Views/Components/CustomTaxTotals/Default.cshtml", result);
//    }
//}
