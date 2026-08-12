using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Configuration;
using Nop.Plugin.Misc.SearchKeywordTracker.Domain;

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

    /// <summary>
    /// Gets or sets whether the manual "Download Report" section is shown/enabled
    /// on the Configure page.
    /// </summary>
    public bool EnableManualFileDownload { get; set; }

    /// <summary>
    /// Gets or sets the selected date-range preset for manual downloads.
    /// </summary>
    public DownloadRangeType DownloadRangeType { get; set; }

    /// <summary>
    /// Gets or sets the custom range "From" date (used only when
    /// <see cref="DownloadRangeType"/> is <see cref="DownloadRangeType.Custom"/>).
    /// </summary>
    public DateTime? ManualFromDate { get; set; }

    /// <summary>
    /// Gets or sets the custom range "To" date (used only when
    /// <see cref="DownloadRangeType"/> is <see cref="DownloadRangeType.Custom"/>).
    /// </summary>
    public DateTime? ManualToDate { get; set; }

    /// <summary>
    /// Gets or sets the folder (absolute, or relative to ~/App_Data) where
    /// manually generated Excel reports are saved.
    /// </summary>
    public string DownloadFolderPath { get; set; }
}
