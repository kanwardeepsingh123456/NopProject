using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Nop.Plugin.Misc.CustomTax.Models;
using Nop.Plugin.Misc.CustomTax.Services;
using Nop.Plugin.Misc.CustomTax.Settings;
using Nop.Services.Configuration;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.Misc.CustomTax.Components;

public class CustomTaxPopupViewComponent : NopViewComponent
{
    private readonly ICustomTaxContext _customTaxContext;
    private readonly ISettingService _settingService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CustomTaxPopupViewComponent(
        ICustomTaxContext customTaxContext,
        ISettingService settingService,
        IHttpContextAccessor httpContextAccessor)
    {
        _customTaxContext = customTaxContext;
        _settingService = settingService;
        _httpContextAccessor = httpContextAccessor;
    }

    // FIX: Renamed from 'Invoke' to 'InvokeAsync' because the method is async
    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
    {
        var settings = await _settingService.LoadSettingAsync<CustomTaxSettings>();
        if (!settings.Enabled)
            return Content(string.Empty);

        var taxResult = _customTaxContext.CurrentResult;
        if (taxResult == null || !taxResult.IsTaxApplied || taxResult.CustomTaxAmount <= 0)
            return Content(string.Empty);

        var path = _httpContextAccessor.HttpContext?.Request.Path.Value ?? string.Empty;
        var routeName = _httpContextAccessor.HttpContext?.GetEndpoint()?.Metadata
            .GetMetadata<RouteNameMetadata>()?.RouteName;

        bool isCartPage = path.Contains("/cart", StringComparison.OrdinalIgnoreCase) ||
                          routeName == "ShoppingCart";

        if (!isCartPage)
            return Content(string.Empty);

        var model = new CustomTaxPopupModel
        {
            IsApplied = true,
            FormattedAmount = taxResult.CustomTaxAmount.ToString("C")
        };

        return View("~/Plugins/Misc.CustomTax/Views/Components/CustomTaxPopup/Default.cshtml", model);
    }
}
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
//using Nop.Web.Framework.Components;

//namespace Nop.Plugin.Misc.CustomTax.Components;


//public class CustomTaxPopupViewComponent : NopViewComponent
//{
//    public IViewComponentResult Invoke()
//    {
//        return View("~/Plugins/CustomTax/Views/Public/_CustomTaxPopup.cshtml");
//    }
//}

