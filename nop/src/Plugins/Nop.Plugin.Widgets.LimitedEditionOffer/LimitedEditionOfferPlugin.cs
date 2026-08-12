using Nop.Core;
using Nop.Core.Domain.Cms;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.Widgets.LimitedEditionOffer
{
    /// <summary>
    /// Widget plugin descriptor. No core files are modified to install this -
    /// it hooks into an existing public widget zone (configurable in admin,
    /// defaults to "home_page_top" - the same zone the picture/banner slider
    /// renders into) and simply asks for a higher DisplayOrder so it appears
    /// below the slider. See README.md if your theme's slider uses a
    /// different zone name.
    /// </summary>
    public class LimitedEditionOfferPlugin : BasePlugin, IWidgetPlugin
    {
        #region Fields

        private readonly ISettingService _settingService;
        private readonly ILocalizationService _localizationService;
        private readonly IWebHelper _webHelper;
        private readonly LimitedEditionOfferSettings _settings;

        #endregion

        #region Ctor

        public LimitedEditionOfferPlugin(
            ISettingService settingService,
            ILocalizationService localizationService,
            IWebHelper webHelper,
            LimitedEditionOfferSettings settings)
        {
            _settingService = settingService;
            _localizationService = localizationService;
            _webHelper = webHelper;
            _settings = settings;
        }

        #endregion

        #region IWidgetPlugin

        public bool HideInWidgetList => false;

        public Task<IList<string>> GetWidgetZonesAsync()
        {
            // Zone is configurable from admin (defaults to home_page_top) so a
            // store owner can retarget it without a code change if their theme
            // names zones differently.
            return Task.FromResult<IList<string>>(new List<string> { _settings.WidgetZone });
        }

        // nopCommerce 4.60+ resolves widgets by Type rather than by string name.
        // If you are on an older 4.x core that still requires
        // `string GetWidgetViewComponentName(string widgetZone)`, add it back
        // returning nameof(Components.LimitedEditionOfferViewComponent).
        public Type GetWidgetViewComponent(string widgetZone) =>
            typeof(Components.LimitedEditionOfferViewComponent);

        #endregion

        #region Methods

        public override string GetConfigurationPageUrl()
        {
            return $"{_webHelper.GetStoreLocation()}Admin/LimitedEditionOffer/Configure";
        }

        public override async Task InstallAsync()
        {
            await _settingService.SaveSettingAsync(new LimitedEditionOfferSettings
            {
                Enabled = true,
                Title = "Limited Edition Offer",
                Description = "Grab these exclusive products at special discounted prices. Limited time only!",
                NumberOfProducts = 6,
                WidgetZone = PublicWidgetZones.HomepageTop,
                WidgetZoneDisplayOrder = 10,
                CarouselAutoplay = true,
                CarouselAutoplayTimeoutMs = 5000,
                ItemsPerSlideDesktop = 4,
                CacheDurationMinutes = 1
            });

            await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
            {
                ["Plugins.Widgets.LimitedEditionOffer.Fields.Enabled"] = "Enabled",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.Enabled.Hint"] = "Show/hide the Limited Edition Offer carousel on the homepage.",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.Title"] = "Title",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.Title.Hint"] = "The heading shown above the carousel.",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.Description"] = "Description",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.Description.Hint"] = "Optional sub-heading shown under the title.",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.NumberOfProducts"] = "Number of products",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.NumberOfProducts.Hint"] = "Maximum number of discounted products to load into the carousel.",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.CarouselAutoplay"] = "Autoplay",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.CarouselAutoplay.Hint"] = "Automatically rotate slides.",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.CarouselAutoplayTimeoutMs"] = "Autoplay interval (ms)",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.CarouselAutoplayTimeoutMs.Hint"] = "Time between automatic slide transitions, in milliseconds.",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.ItemsPerSlideDesktop"] = "Items per slide (desktop)",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.ItemsPerSlideDesktop.Hint"] = "How many product cards are visible at once on desktop widths.",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.CacheDurationMinutes"] = "Cache duration (minutes)",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.CacheDurationMinutes.Hint"] = "How long the discounted-product list is cached before being refreshed.",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.WidgetZone"] = "Widget zone",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.WidgetZone.Hint"] = "The public widget zone this carousel renders into.",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.WidgetZoneDisplayOrder"] = "Display order in zone",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.WidgetZoneDisplayOrder.Hint"] = "Sets rendering order relative to other widgets in the same zone (higher = further down).",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.Saved"] = "Settings saved successfully.",
                ["Plugins.Widgets.LimitedEditionOffer.Fields.ConfigureTitle"] = "Limited Edition Offer"
            });

            // CRITICAL: installing a widget plugin does NOT automatically make it
            // render. nopCommerce only invokes widgets whose SystemName is in
            // WidgetSettings.ActiveWidgetSystemNames - official widget plugins
            // (e.g. NivoSlider) add themselves to this list from InstallAsync.
            // Without this, the plugin can be fully installed/configured/enabled
            // and still never appear on the storefront.
            var widgetSettings = await _settingService.LoadSettingAsync<WidgetSettings>();
            if (!widgetSettings.ActiveWidgetSystemNames.Contains(LimitedEditionOfferDefaults.SystemName))
            {
                widgetSettings.ActiveWidgetSystemNames.Add(LimitedEditionOfferDefaults.SystemName);
                await _settingService.SaveSettingAsync(widgetSettings);
            }

            await base.InstallAsync();
        }

        public override async Task UninstallAsync()
        {
            var widgetSettings = await _settingService.LoadSettingAsync<WidgetSettings>();
            if (widgetSettings.ActiveWidgetSystemNames.Contains(LimitedEditionOfferDefaults.SystemName))
            {
                widgetSettings.ActiveWidgetSystemNames.Remove(LimitedEditionOfferDefaults.SystemName);
                await _settingService.SaveSettingAsync(widgetSettings);
            }

            await _settingService.DeleteSettingAsync<LimitedEditionOfferSettings>();
            await _localizationService.DeleteLocaleResourcesAsync("Plugins.Widgets.LimitedEditionOffer");
            await base.UninstallAsync();
        }

        #endregion
    }
}
