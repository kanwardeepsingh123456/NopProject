using Nop.Web.Models.Catalog;

namespace Nop.Plugin.Widgets.LimitedEditionOffer.Models
{
    /// <summary>
    /// Root model handed to Default.cshtml.
    /// </summary>
    public class LimitedEditionOfferModel
    {
        public LimitedEditionOfferModel()
        {
            Products = new List<LimitedEditionOfferProductModel>();
        }

        public string Title { get; set; }
        public string Description { get; set; }

        public bool CarouselAutoplay { get; set; }
        public int CarouselAutoplayTimeoutMs { get; set; }
        public int ItemsPerSlideDesktop { get; set; }

        public IList<LimitedEditionOfferProductModel> Products { get; set; }
    }

    public class LimitedEditionOfferProductModel
    {
        /// <summary>The standard product box model - passed straight into _ProductBox.cshtml.</summary>
        public ProductOverviewModel Product { get; set; }

        /// <summary>Rounded discount percentage, e.g. 25 for "-25%". Null if no valid discount.</summary>
        public int? DiscountPercentage { get; set; }

        public StockStatusInfo StockStatus { get; set; }

        public decimal StockQuantity { get; set; }
    }
}
