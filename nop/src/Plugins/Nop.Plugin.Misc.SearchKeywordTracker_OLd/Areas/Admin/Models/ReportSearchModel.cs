using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Areas.Admin.Models;

/// <summary>
/// Search/filter model for the current-month "live" aggregated preview grid on the Reports page
/// </summary>
public record ReportSearchModel : BaseSearchModel
{
}

/// <summary>
/// Single aggregated row shown on the Reports page (mirrors the Excel output)
/// </summary>
public record ReportItemModel : BaseNopModel
{
    [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Reports.Keyword")]
    public string Keyword { get; set; }

    [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Reports.SearchCount")]
    public int SearchCount { get; set; }

    [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Reports.CustomerEmails")]
    public string CustomerEmails { get; set; }
}

/// <summary>
/// Paged list model returned by the Reports preview grid data endpoint
/// </summary>
public record ReportListModel : BasePagedListModel<ReportItemModel>
{
}
