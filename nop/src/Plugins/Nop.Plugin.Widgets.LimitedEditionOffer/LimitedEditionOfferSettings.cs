using Nop.Core.Configuration;

namespace Nop.Plugin.Widgets.LimitedEditionOffer
{
    /// <summary>
    /// Store-scoped settings for the Limited Edition Offer widget.
    /// Persisted via the standard ISettingService, editable per-store from
    /// Admin > Configuration > Widgets > Limited Edition Offer.
    /// </summary>
    public class LimitedEditionOfferSettings : ISettings
    {
        /// <summary>
        /// Master on/off switch for the widget.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Section heading shown above the carousel.
        /// </summary>
        public string Title { get; set; } = "Limited Edition Offer";

        /// <summary>
        /// Optional sub-heading shown under the title.
        /// </summary>
        public string Description { get; set; } = "Grab these exclusive products at special discounted prices. Limited time only!";

        /// <summary>
        /// Max number of discounted products to load/display.
        /// </summary>
        public int NumberOfProducts { get; set; } = 12;

        /// <summary>
        /// Public widget zone the component is rendered into.
        /// Defaults to the zone the homepage slider itself uses; the plugin
        /// uses DisplayOrder to render just below it. See README for details
        /// on why "home_page_top" is used instead of a non-existent zone.
        /// </summary>
        public string WidgetZone { get; set; } = "home_page_top";

        /// <summary>
        /// Render order inside the chosen widget zone. The NivoSlider/picture
        /// slider plugin registers at DisplayOrder 0-1, so a higher number
        /// here places this widget beneath it.
        /// </summary>
        public int WidgetZoneDisplayOrder { get; set; } = 10;

        /// <summary>
        /// Whether the front-end carousel should auto-rotate.
        /// </summary>
        public bool CarouselAutoplay { get; set; } = true;

        /// <summary>
        /// Autoplay interval, in milliseconds (used only if CarouselAutoplay = true).
        /// </summary>
        public int CarouselAutoplayTimeoutMs { get; set; } = 5000;

        /// <summary>
        /// How many product cards are visible per slide on desktop.
        /// Responsive breakpoints in JS scale this down for tablet/mobile.
        /// </summary>
        public int ItemsPerSlideDesktop { get; set; } = 4;

        /// <summary>
        /// Cache duration, in minutes, for the discounted-products lookup.
        /// </summary>
        public int CacheDurationMinutes { get; set; } = 30;
    }
}
