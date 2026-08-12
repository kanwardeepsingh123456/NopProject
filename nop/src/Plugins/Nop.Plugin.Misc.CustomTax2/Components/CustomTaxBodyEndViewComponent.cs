using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Nop.Plugin.Misc.CustomTax.Models;
using Nop.Plugin.Misc.CustomTax.Services;
using Nop.Plugin.Misc.CustomTax.Settings;
using Nop.Services.Configuration;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.Misc.CustomTax.Components;

public class CustomTaxBodyEndViewComponent : NopViewComponent
{
    private readonly ICustomTaxContext _customTaxContext;
    private readonly ISettingService _settingService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CustomTaxBodyEndViewComponent(
        ICustomTaxContext customTaxContext,
        ISettingService settingService,
        IHttpContextAccessor httpContextAccessor)
    {
        _customTaxContext = customTaxContext;
        _settingService = settingService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
    {
        var settings = await _settingService.LoadSettingAsync<CustomTaxSettings>();
        if (!settings.Enabled)
            return Content(string.Empty);

        // Check if we are on the Cart page
        var path = _httpContextAccessor.HttpContext?.Request.Path.Value ?? string.Empty;
        var routeName = _httpContextAccessor.HttpContext?.GetEndpoint()?.Metadata
            .GetMetadata<RouteNameMetadata>()?.RouteName;

        bool isCartPage = path.Contains("/cart", StringComparison.OrdinalIgnoreCase) ||
                          routeName == "ShoppingCart";

        if (!isCartPage)
            return Content(string.Empty);

        // Prepare model for popup
        var model = new CustomTaxPopupModel
        {
            IsApplied = _customTaxContext.CurrentResult?.IsTaxApplied ?? false,
            FormattedAmount = _customTaxContext.CurrentResult?.CustomTaxAmount.ToString("C") ?? "$0.00"
        };

        if (!model.IsApplied)
            return Content(string.Empty);

        return View("~/Plugins/Misc.CustomTax/Views/Components/CustomTaxBodyEnd/Default.cshtml", model);
    }
}