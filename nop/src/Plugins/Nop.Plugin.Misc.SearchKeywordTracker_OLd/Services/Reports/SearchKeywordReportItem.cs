using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Services.Reports;

/// <summary>
/// One aggregated row of the monthly search keyword report
/// </summary>
public class SearchKeywordReportItem
{
    /// <summary>
    /// Gets or sets the searched keyword
    /// </summary>
    public string Keyword { get; set; }

    /// <summary>
    /// Gets or sets the total number of times this keyword was searched in the period
    /// </summary>
    public int SearchCount { get; set; }

    /// <summary>
    /// Gets or sets the distinct customer e-mails that searched this keyword, joined with ';'
    /// </summary>
    public string CustomerEmails { get; set; }
}