using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models;
using Tmotions.Plugin.Misc.AddressValidator.Services;
using Tmotions.Plugin.Misc.AddressValidator.Settings;

namespace Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Controllers
{
    [Area(AreaNames.ADMIN)]
    [AuthorizeAdmin]
    [AutoValidateAntiforgeryToken]

    /// <summary>
    /// Administrative controller for configuring the Address Validator plugin.
    ///
    /// Provides actions to display and persist the plugin's configuration settings,
    /// including validation behavior, Geoapify integration, logging, caching,
    /// timeout settings, and frontend/admin validation options.
    /// </summary>
    public class AddressValidatorAdminController : BasePluginController
    {
        #region Fields

        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;
        private readonly INotificationService _notificationService;
        protected readonly ILocalizationService _localizationService;
        private readonly IAddressValidationCacheService _cacheService;
        #endregion

        #region Ctor
        public AddressValidatorAdminController(
            ISettingService settingService,
            IStoreContext storeContext,
            INotificationService notificationService,
            ILocalizationService localizationService,
            IAddressValidationCacheService cacheService)
        {
            _settingService = settingService;
            _storeContext = storeContext;
            _notificationService = notificationService;
            _localizationService = localizationService;
            _cacheService = cacheService;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Displays the Address Validator plugin configuration page.
        ///
        /// Loads the current store-specific <see cref="AddressValidatorSettings"/>,
        /// maps the settings to a <see cref="ConfigurationModel"/>, and returns
        /// the configuration view for editing.
        /// </summary>
        /// <returns>
        /// The configuration view populated with the current plugin settings.
        /// </returns>
        [HttpGet]
        [Route("Admin/AddressValidator/Configure")]
        public async Task<IActionResult> Configure()
        {
            var storeId = (await _storeContext.GetCurrentStoreAsync()).Id;
            var settings = await _settingService.LoadSettingAsync<AddressValidatorSettings>(storeId);

            var model = new ConfigurationModel
            {
                Enabled = settings.Enabled,
                EnableFrontendValidation = settings.EnableFrontendValidation,
                EnableAdminValidation = settings.EnableAdminValidation,
                GeoapifyApiKey = settings.GeoapifyApiKey,
                RequestTimeoutMs = settings.RequestTimeoutMs,
                CacheDurationHours = settings.CacheDurationHours,
                AllowSaveIfApiFails = settings.AllowSaveIfApiFails,
                LogRequests = settings.LogRequests,
                LogResponses = settings.LogResponses,
                IgnoreCountries = settings.IgnoreCountries,
                //StrictValidation = settings.StrictValidation,
                //MinimumConfidence = settings.MinimumConfidence
            };

            return View("~/Plugins/Misc.AddressValidator/Areas/Admin/Views/AddressValidatorAdmin/Configure.cshtml", model);
        }

        /// <summary>
        /// Saves the Address Validator plugin configuration.
        ///
        /// Validates the submitted configuration model, updates the current
        /// store-specific <see cref="AddressValidatorSettings"/>, persists the
        /// changes, displays a success notification, and redisplays the
        /// configuration page with the updated settings.
        /// </summary>
        /// <param name="model">
        /// The configuration model containing the values submitted from the
        /// plugin configuration page.
        /// </param>
        /// <returns>
        /// The configuration view showing the saved settings or the current
        /// configuration if validation fails.
        /// </returns>
        [HttpPost]
        [Route("Admin/AddressValidator/Configure")]
        public async Task<IActionResult> Configure(ConfigurationModel model)
        {
            if (!ModelState.IsValid)
                return await Configure();

            var storeId = (await _storeContext.GetCurrentStoreAsync()).Id;
            var settings = await _settingService.LoadSettingAsync<AddressValidatorSettings>(storeId);

            settings.Enabled = model.Enabled;
            settings.EnableFrontendValidation = model.EnableFrontendValidation;
            settings.EnableAdminValidation = model.EnableAdminValidation;
            settings.GeoapifyApiKey = model.GeoapifyApiKey;
            settings.RequestTimeoutMs = model.RequestTimeoutMs;
            settings.CacheDurationHours = model.CacheDurationHours;
            settings.AllowSaveIfApiFails = model.AllowSaveIfApiFails;
            settings.LogRequests = model.LogRequests;
            settings.LogResponses = model.LogResponses;
            settings.IgnoreCountries = model.IgnoreCountries;
            settings.StrictValidation = true;
            //settings.MinimumConfidence = model.MinimumConfidence;

            await _settingService.SaveSettingAsync(settings);

            _notificationService.SuccessNotification(
                   await _localizationService.GetResourceAsync("Plugins.Misc.AddressValidator.Validation.Configure.Saved"));

            await _cacheService.ClearAllAsync();

            return await Configure(); 
        }
        #endregion
    }
}
