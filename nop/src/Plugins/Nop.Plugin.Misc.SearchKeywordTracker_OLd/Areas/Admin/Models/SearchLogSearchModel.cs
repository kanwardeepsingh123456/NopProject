using System;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Areas.Admin.Models
{
    /// <summary>
    /// Search/filter model backing the "Search Logs" admin grid
    /// </summary>
    public record SearchLogSearchModel : BaseSearchModel
    {
        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Logs.Keyword")]
        public string SearchKeyword { get; set; }

        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Logs.CustomerId")]
        public int SearchCustomerId { get; set; }
    }

    /// <summary>
    /// Single row model for the "Search Logs" admin grid
    /// </summary>
    public record SearchLogModel : BaseNopEntityModel
    {
        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Logs.Keyword")]
        public string Keyword { get; set; }

        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Logs.CustomerId")]
        public int CustomerId { get; set; }

        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Logs.CreatedOn")]
        public DateTime CreatedOnUtc { get; set; }
    }

    /// <summary>
    /// Paged list model returned by the "Search Logs" grid data endpoint
    /// </summary>
    public record SearchLogListModel : BasePagedListModel<SearchLogModel>
    {
    }
}