using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Misc.CustomTax.Areas.Admin.Models;
using Nop.Plugin.Misc.CustomTax.Settings;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.CustomTax.Areas.Admin.Controllers;

[Area(AreaNames.ADMIN)]
[AuthorizeAdmin]
public class CustomTaxController : BasePluginController
{
    #region Fields

    private readonly ISettingService _settingService;
    private readonly CustomTaxSettings _settings;
    protected readonly INotificationService _notificationService;
    protected readonly ILocalizationService _localizationService;

    #endregion

    #region Ctor

    public CustomTaxController(
       ISettingService settingService,
       CustomTaxSettings settings,
       INotificationService notificationService,
       ILocalizationService localizationService)
    {
        _settingService = settingService;
        _settings = settings;
        _notificationService = notificationService;
        _localizationService = localizationService;
    }

    #endregion

    #region CustomTax

    /// <summary>
    /// Displays the Custom Tax configuration page in admin panel.
    /// Loads saved settings from database and binds them to the view model.
    /// </summary>
    /// <returns>Configuration view with current settings</returns>
    public IActionResult Configure()
    {
        var model = new ConfigurationModel
        {
            Enabled = _settings.Enabled,
            TaxPercent = _settings.TaxPercent,
            MaxTax = _settings.MaxTax
        };
       
        return View("~/Plugins/Misc.CustomTax/Areas/Admin/Views/CustomTax/Configure.cshtml", model);
    }

    /// <summary>
    /// Saves Custom Tax configuration settings submitted from admin panel.
    /// Updates plugin settings and persists them to database.
    /// </summary>
    /// <param name="model">Configuration model containing Enabled flag and Tax Percent value</param>
    /// <returns>Redirects back to Configure page after saving</returns>
    [HttpPost]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        if (!ModelState.IsValid)
            return Configure();

        _settings.Enabled = model.Enabled;
        _settings.TaxPercent = model.TaxPercent;
        _settings.MaxTax = model.MaxTax;

        await _settingService.SaveSettingAsync(_settings);

        _notificationService.SuccessNotification(
            await _localizationService.GetResourceAsync("Admin.CustomTax.Settings.Saved"));

        return RedirectToAction("Configure");
    }
    #endregion

}
