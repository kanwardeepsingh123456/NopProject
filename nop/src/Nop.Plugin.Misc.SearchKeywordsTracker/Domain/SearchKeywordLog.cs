using System;
using Nop.Core;

namespace Nop.Plugin.Misc.SearchKeywordsTracker.Domain
{
    /// <summary>
    /// Represents a single storefront search event, one row per search performed.
    /// Duplicate keywords by the same customer are intentionally NOT deduplicated;
    /// every search is recorded as its own row.
    /// </summary>
    public class SearchKeywordLog : BaseEntity
    {
        /// <summary>
        /// Gets or sets the customer identifier who performed the search.
        /// Guest customers still have a CustomerId in nopCommerce (guest customer record),
        /// so guests are tracked too unless excluded by report settings.
        /// </summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the raw keyword the customer searched for
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// Gets or sets the date and time (UTC) the search was performed
        /// </summary>
        public DateTime CreatedOnUtc { get; set; }
    }
}