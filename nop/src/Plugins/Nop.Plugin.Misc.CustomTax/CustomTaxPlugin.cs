using Nop.Core;
using Nop.Core.Domain.Cms;
using Nop.Plugin.Misc.CustomTax.Settings;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Plugin.Misc.CustomTax.Components;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.Misc.CustomTax;

public class CustomTaxPlugin : BasePlugin,IWidgetPlugin
{
    private const string SystemName = "Nop.Plugin.Misc.CustomTax";
    private readonly ILocalizationService _localizationService;
    private readonly ISettingService _settingService;
    private readonly IWebHelper _webHelper;
    private readonly WidgetSettings _widgetSettings;
    public CustomTaxPlugin(
        ILocalizationService localizationService,
        ISettingService settingService,
        IWebHelper webHelper,
        WidgetSettings widgetSettings)
    {
        //System.IO.File.AppendAllText("plugin_test.log", "PLUGIN LOADED\n");


        _localizationService = localizationService;
        _settingService = settingService;
        _webHelper = webHelper;
        _widgetSettings = widgetSettings;
    }

     
    public bool HideInWidgetList => false;

    public Task<IList<string>> GetWidgetZonesAsync()
    {
        //System.IO.File.AppendAllText("plugin_testt.log", "PLUGIN LOADED\n");
        return Task.FromResult<IList<string>>(new List<string>
        {
           // AdminWidgetZones.OrderDetailsBlock,
          //  PublicWidgetZones.OrderSummaryTotals,
            PublicWidgetZones.BodyEndHtmlTagBefore,
            //PublicWidgetZones.OrderSummaryContentAfter,
            PublicWidgetZones.CheckoutConfirmTop
        });
    }

    public Type GetWidgetViewComponent(string widgetZone)
    {
        if (string.IsNullOrEmpty(widgetZone))
            return null;

        //if (widgetZone.Equals(AdminWidgetZones.OrderDetailsBlock, StringComparison.OrdinalIgnoreCase))
        //    return typeof(AdminOrderDetailsCustomTaxViewComponent);

        //if (widgetZone.Equals(PublicWidgetZones.OrderSummaryTotals, StringComparison.OrdinalIgnoreCase))
        //    return typeof(CustomTaxTotalsViewComponent);
      
        if (widgetZone.Equals(PublicWidgetZones.BodyEndHtmlTagBefore, StringComparison.OrdinalIgnoreCase))
            return typeof(CheckoutPopupScriptViewComponent);

        //if (widgetZone.Equals(PublicWidgetZones.OrderSummaryContentAfter, StringComparison.OrdinalIgnoreCase))
        //    return typeof(CustomTaxTotalsViewComponent);

        if (widgetZone.Equals(PublicWidgetZones.CheckoutConfirmTop, StringComparison.OrdinalIgnoreCase))
            return typeof(CheckoutPopupScriptViewComponent);

        return null;
    }

    public override async Task InstallAsync()
    {
        await _settingService.SaveSettingAsync(new CustomTaxSettings
        {
            Enabled = false,
            TaxPercent = 10m,
            MaxTax = 100m
        });

        if (!_widgetSettings.ActiveWidgetSystemNames.Contains(SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Add(SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
        {
            ["Plugins.Misc.CustomTax.Totals.CustomTax"] = "Custom Tax",
            ["Plugins.Misc.CustomTax.Popup.Title"] = "Custom Tax Confirmation",
            ["Plugins.Misc.CustomTax.Popup.Message"] = "A Custom Tax of {0} will be added to your order. Do you want to continue?",
            ["Plugins.Misc.CustomTax.Popup.Yes"] = "Yes",
            ["Plugins.Misc.CustomTax.Popup.No"] = "No"
        });

        await base.InstallAsync();
    }
    public override async Task UninstallAsync()
    {
        if (_widgetSettings.ActiveWidgetSystemNames.Contains(SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Remove(SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }
        await _settingService.DeleteSettingAsync<CustomTaxSettings>();
        await _localizationService.DeleteLocaleResourcesAsync("Plugins.Misc.CustomTax");
        await base.UninstallAsync();
    }
    public override async Task UpdateAsync(string currentVersion, string targetVersion)
    {
        await EnsureWidgetActiveAsync();
        await base.UpdateAsync(currentVersion, targetVersion);
    }

    public override string GetConfigurationPageUrl()
    {
        return $"{_webHelper.GetStoreLocation()}Admin/CustomTax/Configure";
    }

    private async Task EnsureWidgetActiveAsync()
    {
        if (_widgetSettings.ActiveWidgetSystemNames.Contains(SystemName))
            return;

        _widgetSettings.ActiveWidgetSystemNames.Add(SystemName);
        await _settingService.SaveSettingAsync(_widgetSettings);
    }   
}
