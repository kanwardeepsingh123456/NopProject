using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Widgets.LimitedEditionOffer.Areas.Admin.Models
{
    /// <summary>
    /// Follows the same ISettingsModel
    /// </summary>
    public class ConfigurationModel : ISettingsModel
    {
        public ConfigurationModel()
        {
            AvailableStores = new List<SelectListItem>();
        }

        public int ActiveStoreScopeConfiguration { get; set; }

        public IList<SelectListItem> AvailableStores { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.LimitedEditionOffer.Fields.Enabled")]
        public bool Enabled { get; set; }
        public bool Enabled_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.LimitedEditionOffer.Fields.Title")]
        public string Title { get; set; }
        public bool Title_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.LimitedEditionOffer.Fields.Description")]
        public string Description { get; set; }
        public bool Description_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.LimitedEditionOffer.Fields.NumberOfProducts")]
        public int NumberOfProducts { get; set; }
        public bool NumberOfProducts_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.LimitedEditionOffer.Fields.CarouselAutoplay")]
        public bool CarouselAutoplay { get; set; }
        public bool CarouselAutoplay_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.LimitedEditionOffer.Fields.CarouselAutoplayTimeoutMs")]
        public int CarouselAutoplayTimeoutMs { get; set; }
        public bool CarouselAutoplayTimeoutMs_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.LimitedEditionOffer.Fields.ItemsPerSlideDesktop")]
        public int ItemsPerSlideDesktop { get; set; }
        public bool ItemsPerSlideDesktop_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.LimitedEditionOffer.Fields.CacheDurationMinutes")]
        public int CacheDurationMinutes { get; set; }
        public bool CacheDurationMinutes_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.LimitedEditionOffer.Fields.WidgetZone")]
        public string WidgetZone { get; set; }
        public bool WidgetZone_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Widgets.LimitedEditionOffer.Fields.WidgetZoneDisplayOrder")]
        public int WidgetZoneDisplayOrder { get; set; }
        public bool WidgetZoneDisplayOrder_OverrideForStore { get; set; }
    }
}