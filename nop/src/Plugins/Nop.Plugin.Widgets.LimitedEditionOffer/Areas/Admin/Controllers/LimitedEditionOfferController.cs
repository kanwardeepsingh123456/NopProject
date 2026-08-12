using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.Widgets.LimitedEditionOffer.Areas.Admin.Models;
using Nop.Plugin.Widgets.LimitedEditionOffer.Models;
using Nop.Plugin.Widgets.LimitedEditionOffer.Services;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Widgets.LimitedEditionOffer.Controllers
{
    [Area(AreaNames.ADMIN)]
    [AuthorizeAdmin]
    [AutoValidateAntiforgeryToken]
    public class LimitedEditionOfferController : BasePluginController
    {
        #region Fields

        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;
        private readonly IPermissionService _permissionService;
        private readonly ILimitedEditionOfferService _limitedEditionOfferService;
        private readonly INotificationService _notificationService;
        protected readonly ILocalizationService _localizationService;
        #endregion

        #region Ctor

        public LimitedEditionOfferController(
            ISettingService settingService,
            IStoreContext storeContext,
            IPermissionService permissionService,
            ILimitedEditionOfferService limitedEditionOfferService,
            INotificationService notificationService,
            ILocalizationService localizationService)
        {
            _settingService = settingService;
            _storeContext = storeContext;
            _permissionService = permissionService;
            _limitedEditionOfferService = limitedEditionOfferService;
            _notificationService = notificationService;
            _localizationService=localizationService;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Displays the configuration page for the Limited Edition Offer plugin.
        ///
        /// Loads the plugin settings for the currently selected store scope and
        /// populates the configuration model with the saved values. When a specific
        /// store scope is selected, it also determines which settings have
        /// store-specific overrides enabled.
        /// </summary>
        /// <returns>
        /// A view containing the plugin configuration model.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> Configure()
        {
            var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
            var settings = await _settingService.LoadSettingAsync<LimitedEditionOfferSettings>(storeScope);

            var model = new ConfigurationModel
            {
                Enabled = settings.Enabled,
                Title = settings.Title,
                Description = settings.Description,
                NumberOfProducts = settings.NumberOfProducts,
                CarouselAutoplay = settings.CarouselAutoplay,
                CarouselAutoplayTimeoutMs = settings.CarouselAutoplayTimeoutMs,
                ItemsPerSlideDesktop = settings.ItemsPerSlideDesktop,
                CacheDurationMinutes = settings.CacheDurationMinutes,
                WidgetZone = settings.WidgetZone,
                WidgetZoneDisplayOrder = settings.WidgetZoneDisplayOrder,
                ActiveStoreScopeConfiguration = storeScope
            };

            if (storeScope > 0)
            {
                model.Enabled_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.Enabled, storeScope);
                model.Title_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.Title, storeScope);
                model.Description_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.Description, storeScope);
                model.NumberOfProducts_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.NumberOfProducts, storeScope);
                model.CarouselAutoplay_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.CarouselAutoplay, storeScope);
                model.CarouselAutoplayTimeoutMs_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.CarouselAutoplayTimeoutMs, storeScope);
                model.ItemsPerSlideDesktop_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.ItemsPerSlideDesktop, storeScope);
                model.CacheDurationMinutes_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.CacheDurationMinutes, storeScope);
                model.WidgetZone_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.WidgetZone, storeScope);
                model.WidgetZoneDisplayOrder_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.WidgetZoneDisplayOrder, storeScope);
            } 
            return View("~/Plugins/Widgets.LimitedEditionOffer/Areas/Admin/Views/Configure/Configure.cshtml", model);
        }

        /// <summary>
        /// Saves the configuration settings for the Limited Edition Offer plugin.
        ///
        /// Updates the plugin settings based on the submitted configuration model,
        /// persists global or store-specific values depending on the active store
        /// scope, clears the settings and plugin caches, and displays a success
        /// notification upon successful completion.
        /// </summary>
        /// <param name="model">
        /// The configuration model containing the plugin settings submitted by the administrator.
        /// </param>
        /// <returns>
        /// The configuration view with the updated settings.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> Configure(ConfigurationModel model)
        {
            if (!ModelState.IsValid)
                return await Configure();

            var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
            var settings = await _settingService.LoadSettingAsync<LimitedEditionOfferSettings>(storeScope);

            settings.Enabled = model.Enabled;
            settings.Title = model.Title;
            settings.Description = model.Description;
            settings.NumberOfProducts = model.NumberOfProducts;
            settings.CarouselAutoplay = model.CarouselAutoplay;
            settings.CarouselAutoplayTimeoutMs = model.CarouselAutoplayTimeoutMs;
            settings.ItemsPerSlideDesktop = model.ItemsPerSlideDesktop;
            settings.CacheDurationMinutes = model.CacheDurationMinutes;
            settings.WidgetZone = model.WidgetZone;
            settings.WidgetZoneDisplayOrder = model.WidgetZoneDisplayOrder;

            // Standard multi-store override save pattern used across nopCommerce admin.
            await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.Enabled, model.Enabled_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.Title, model.Title_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.Description, model.Description_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.NumberOfProducts, model.NumberOfProducts_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.CarouselAutoplay, model.CarouselAutoplay_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.CarouselAutoplayTimeoutMs, model.CarouselAutoplayTimeoutMs_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.ItemsPerSlideDesktop, model.ItemsPerSlideDesktop_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.CacheDurationMinutes, model.CacheDurationMinutes_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.WidgetZone, model.WidgetZone_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.WidgetZoneDisplayOrder, model.WidgetZoneDisplayOrder_OverrideForStore, storeScope, false);

            _notificationService.SuccessNotification(
                   await _localizationService.GetResourceAsync("Plugins.Widgets.LimitedEditionOffer.Fields.Saved"));

            await _settingService.ClearCacheAsync();
            await _limitedEditionOfferService.ClearCacheAsync();

            return await Configure();
        }

        #endregion
    }
}
