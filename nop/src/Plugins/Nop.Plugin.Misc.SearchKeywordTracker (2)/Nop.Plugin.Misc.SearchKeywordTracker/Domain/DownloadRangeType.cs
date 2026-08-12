using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Domain;

/// <summary>
/// Represents the selectable date-range presets for manual report downloads.
/// </summary>
public enum DownloadRangeType
{
    /// <summary>Last 24 hours from now (UTC).</summary>
    LastDay = 1,

    /// <summary>Last 7 days from now (UTC).</summary>
    LastWeek = 2,

    /// <summary>Last 1 calendar month from now (UTC).</summary>
    LastMonth = 3,

    /// <summary>Administrator-supplied custom From/To range.</summary>
    Custom = 4
}
