using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Cms;
using Nop.Plugin.Misc.CustomTax.Areas.Admin.Models;
using Nop.Plugin.Misc.CustomTax.Settings;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.CustomTax.Areas.Admin.Controllers;

[AutoValidateAntiforgeryToken]
[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
public class CustomTaxConfigurationController : BasePluginController
{
    private readonly ILocalizationService _localizationService;
    private readonly INotificationService _notificationService;
    private readonly IPermissionService _permissionService;
    private readonly ISettingService _settingService;
    private readonly IStoreContext _storeContext;
    private readonly WidgetSettings _widgetSettings;

    public CustomTaxConfigurationController(
        ILocalizationService localizationService,
        INotificationService notificationService,
        IPermissionService permissionService,
        ISettingService settingService,
        IStoreContext storeContext,
        WidgetSettings widgetSettings)
    {
        _localizationService = localizationService;
        _notificationService = notificationService;
        _permissionService = permissionService;
        _settingService = settingService;
        _storeContext = storeContext;
        _widgetSettings = widgetSettings;
    }

    public async Task<IActionResult> Configure()
    {
        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var settings = await _settingService.LoadSettingAsync<CustomTaxSettings>(storeScope);

        var model = new ConfigurationModel
        {
            ActiveStoreScopeConfiguration = storeScope,
            Enabled = settings.Enabled,
            TaxPercent = settings.TaxPercent,
            MaxTax = settings.MaxTax
        };

        if (storeScope > 0)
        {
            model.Enabled_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.Enabled, storeScope);
            model.TaxPercent_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.TaxPercent, storeScope);
            model.MaxTax_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.MaxTax, storeScope);
        }

        return View("~/Plugins/Misc.CustomTax/Views/Configure.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {        
        if (!ModelState.IsValid)
            return await Configure();

        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var settings = await _settingService.LoadSettingAsync<CustomTaxSettings>(storeScope);

        settings.Enabled = model.Enabled;
        settings.TaxPercent = model.TaxPercent;
        settings.MaxTax = model.MaxTax;

        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.Enabled, model.Enabled_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.TaxPercent, model.TaxPercent_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.MaxTax, model.MaxTax_OverrideForStore, storeScope, false);

        const string systemName = "Nop.Plugin.Misc.CustomTax";
        if (!_widgetSettings.ActiveWidgetSystemNames.Contains(systemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Add(systemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await _settingService.ClearCacheAsync();

        _notificationService.SuccessNotification(
            await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

        return await Configure();
    }
}
