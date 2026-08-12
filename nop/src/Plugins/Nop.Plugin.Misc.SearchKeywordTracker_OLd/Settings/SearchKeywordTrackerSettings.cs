using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Configuration;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Settings;

/// <summary>
/// Plugin settings, persisted via the standard nopCommerce ISettingService (Setting table).
/// </summary>
public class SearchKeywordTrackerSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether keyword tracking is active at all.
    /// When false, the action filter short-circuits and nothing is written to the DB.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether additional diagnostic logging (via ILogger)
    /// is written whenever a keyword is captured or a report is generated.
    /// </summary>
    public bool EnableLogging { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether guest customers should be excluded
    /// from the monthly Excel report (they are always still logged in the DB;
    /// this only affects report aggregation).
    /// </summary>
    public bool IgnoreGuestCustomers { get; set; }

    /// <summary>
    /// Gets or sets the folder (relative to App_Data, or absolute) where generated
    /// Excel reports are written. Defaults to ~/App_Data/SearchReports/ when empty.
    /// </summary>
    public string ReportFolder { get; set; }

    /// <summary>
    /// Gets or sets the number of days generated report files are kept on disk before
    /// being purged by the scheduled task. 0 or less disables cleanup.
    /// </summary>
    public int RetentionDays { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the monthly scheduled Excel report is active.
    /// When false, the scheduled task performs no work even though the ScheduleTask row
    /// remains registered/enabled at the infrastructure level.
    /// </summary>
    public bool EnableMonthlyScheduledReport { get; set; }
}
