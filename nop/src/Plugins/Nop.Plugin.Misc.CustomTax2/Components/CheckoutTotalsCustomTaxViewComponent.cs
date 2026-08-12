using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Misc.CustomTax.Services; 
using Nop.Web.Framework.Components;

namespace Nop.Plugin.Misc.CustomTax.Components;

public class CheckoutTotalsCustomTaxViewComponent : NopViewComponent
{
    private readonly ICustomTaxContext _customTaxContext;

    public CheckoutTotalsCustomTaxViewComponent(ICustomTaxContext customTaxContext)
    {
        _customTaxContext = customTaxContext;
    }

    public IViewComponentResult Invoke(string widgetZone, object additionalData)
    {
        var result = _customTaxContext.CurrentResult;

        if (result is null || !result.IsTaxApplied)
            return Content(string.Empty);

        return View("~/Plugins/Misc.CustomTax/Views/Components/CheckoutTotalsCustomTax/Default.cshtml", result);
    }
}