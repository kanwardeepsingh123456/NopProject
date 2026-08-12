using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Configuration;

namespace Nop.Plugin.Misc.SearchKeywordTracker;

/// <summary>
/// Plugin settings stored in database via ISettingService
/// </summary>
public class SearchKeywordTrackerSettings : ISettings
{
    /// <summary>
    /// Enable or disable the plugin globally
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Enable logging of search keywords
    /// </summary>
    public bool EnableLogging { get; set; }

    /// <summary>
    /// Ignore search logs from guest customers
    /// </summary>
    public bool IgnoreGuestCustomers { get; set; }

    /// <summary>
    /// Folder name where reports will be stored/generated
    /// </summary>
    public string ReportFolder { get; set; }

    public int RetentionDays { get; set; }
    public bool EnableMonthlyScheduledReport { get; set; }

    public int ScheduledTaskSeconds { get; set; }
}
