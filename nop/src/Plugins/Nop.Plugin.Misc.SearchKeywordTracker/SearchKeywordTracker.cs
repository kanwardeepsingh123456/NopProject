using Nop.Core.Domain.ScheduleTasks;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Services.ScheduleTasks;

namespace Nop.Plugin.Misc.SearchKeywordTracker;

/// <summary>
/// Search Keyword Tracker plugin - captures storefront search keywords per customer
/// and produces a monthly Excel usage report.
/// </summary>
public class SearchKeywordTrackerPlugin : BasePlugin, IMiscPlugin
{
    #region Fields


    private readonly ISettingService _settingService;
    private readonly IScheduleTaskService _scheduleTaskService;
    private readonly ILocalizationService _localizationService;
    private readonly Nop.Core.IWebHelper _webHelper;
    #endregion

    #region Ctor
        public SearchKeywordTrackerPlugin(
        ISettingService settingService,
        IScheduleTaskService scheduleTaskService,
        ILocalizationService localizationService,
        Nop.Core.IWebHelper webHelper)
    {
        _settingService = settingService;
        _scheduleTaskService = scheduleTaskService;
        _localizationService = localizationService;
        _webHelper = webHelper;
    }
    #endregion

    #region Methods

    /// <summary>
    /// Gets the configuration page URL, shown in Admin > Plugins list
    /// </summary>
    public override string GetConfigurationPageUrl()
    {
        return $"{_webHelper.GetStoreLocation()}Admin/SearchKeywordTracker/Configure";
    }

    public override async Task InstallAsync()
    {
        // default settings
        var settings = new SearchKeywordTrackerSettings
        {
            Enabled = true,
            EnableLogging = true,
            IgnoreGuestCustomers = false,
            ReportFolder = SearchKeywordTrackerDefaults.DefaultReportFolder
            //RetentionDays = 90,
            //ScheduledTaskSeconds = 2_592_000 // 30 days
        };
        await _settingService.SaveSettingAsync(settings);
        

        var existingTask = await _scheduleTaskService.GetTaskByTypeAsync(SearchKeywordTrackerDefaults.ReportScheduleTaskType);
        if (existingTask == null)
        {
            await _scheduleTaskService.InsertTaskAsync(new ScheduleTask
            {
                Name = SearchKeywordTrackerDefaults.ReportScheduleTaskName,
                Seconds = settings.ScheduledTaskSeconds,
                Type = SearchKeywordTrackerDefaults.ReportScheduleTaskType,
                Enabled = false,
                StopOnError = false,
                LastEndUtc = null,
                LastSuccessUtc = null
            });
        }
      
        await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
        {
            ["Plugins.Misc.SearchKeywordTracker.Menu.Title"] = "Search Keyword Tracker",
            ["Plugins.Misc.SearchKeywordTracker.Menu.Settings"] = "Settings",
            ["Plugins.Misc.SearchKeywordTracker.Menu.SearchLogs"] = "Search Logs",
            ["Plugins.Misc.SearchKeywordTracker.Menu.Reports"] = "Reports",

            ["Plugins.Misc.SearchKeywordTracker.Fields.Enabled"] = "Enable plugin",
            ["Plugins.Misc.SearchKeywordTracker.Fields.Enabled.Hint"] = "Turn keyword capturing on or off entirely.",
            ["Plugins.Misc.SearchKeywordTracker.Fields.EnableLogging"] = "Enable logging",
            ["Plugins.Misc.SearchKeywordTracker.Fields.EnableLogging.Hint"] = "Write diagnostic entries to the nopCommerce activity/system log.",
            ["Plugins.Misc.SearchKeywordTracker.Fields.IgnoreGuestCustomers"] = "Ignore guest customers",
            ["Plugins.Misc.SearchKeywordTracker.Fields.IgnoreGuestCustomers.Hint"] = "Exclude guest customers from the monthly report aggregation (searches are still logged).",
            ["Plugins.Misc.SearchKeywordTracker.Fields.ReportFolder"] = "Report folder",
            ["Plugins.Misc.SearchKeywordTracker.Fields.ReportFolder.Hint"] = "Folder (relative to ~/App_Data, or an absolute path) where generated Excel reports are saved.",
            ["Plugins.Misc.SearchKeywordTracker.Fields.RetentionDays"] = "Retention days",
            ["Plugins.Misc.SearchKeywordTracker.Fields.RetentionDays.Hint"] = "Number of days to keep generated report files before they are deleted. 0 disables cleanup.",
            ["Plugins.Misc.SearchKeywordTracker.Fields.EnableMonthlyScheduledReport"] = "Enable monthly scheduled report",
            ["Plugins.Misc.SearchKeywordTracker.Fields.EnableMonthlyScheduledReport.Hint"] = "Automatically generate the Excel report once a month via the scheduled task.",

            ["Plugins.Misc.SearchKeywordTracker.Logs.Keyword"] = "Keyword",
            ["Plugins.Misc.SearchKeywordTracker.Logs.CustomerId"] = "Customer ID",
            ["Plugins.Misc.SearchKeywordTracker.Logs.CreatedOn"] = "Date",

            ["Plugins.Misc.SearchKeywordTracker.Reports.Keyword"] = "Keyword",
            ["Plugins.Misc.SearchKeywordTracker.Reports.SearchCount"] = "Search Count",
            ["Plugins.Misc.SearchKeywordTracker.Reports.CustomerEmails"] = "Customer Emails",
            ["Plugins.Misc.SearchKeywordTracker.Reports.GenerateNow"] = "Generate report now",

            ["Plugins.Misc.SearchKeywordTracker.Fields.EnableManualFileDownload"] = "Enable Manual File Download",
            ["Plugins.Misc.SearchKeywordTracker.Fields.EnableManualFileDownload.Hint"] = "Show manual report download options below.",
            ["Plugins.Misc.SearchKeywordTracker.Fields.DownloadRangeType"] = "Download Period",
            ["Plugins.Misc.SearchKeywordTracker.Fields.DownloadRangeType.LastDay"] = "Last 1 Day",
            ["Plugins.Misc.SearchKeywordTracker.Fields.DownloadRangeType.LastWeek"] = "Last 1 Week",
            ["Plugins.Misc.SearchKeywordTracker.Fields.DownloadRangeType.LastMonth"] = "Last 1 Month",
            ["Plugins.Misc.SearchKeywordTracker.Fields.DownloadRangeType.Custom"] = "Custom Date Range",
            ["Plugins.Misc.SearchKeywordTracker.Fields.ManualFromDate"] = "From Date",
            ["Plugins.Misc.SearchKeywordTracker.Fields.ManualToDate"] = "To Date",
            ["Plugins.Misc.SearchKeywordTracker.Fields.DownloadFolderPath"] = "Download Folder",
            ["Plugins.Misc.SearchKeywordTracker.Fields.DownloadReport"] = "Download Report",
            ["Plugins.Misc.SearchKeywordTracker.Fields.InvalidDateRange"] = "Please provide a valid date range (From Date must be before or equal to To Date).",
            ["Plugins.Misc.SearchKeywordTracker.Fields.FromDate.Required"] = "From Date is required.",
            ["Plugins.Misc.SearchKeywordTracker.Fields.ToDate.Required"] = "To Date is required.",
            ["Plugins.Misc.SearchKeywordTracker.Fields.FolderPath.Invalid"] = "The download folder path is invalid or could not be created.",
            ["Plugins.Misc.SearchKeywordTracker.Fields.ExportSuccessful"] = "Report generated successfully.",
            ["Plugins.Misc.SearchKeywordTracker.Fields.NoRecordsFound"] = "No records found for the selected date range.",
            ["Plugins.Misc.SearchKeywordTracker.ReportGenerated"]= "Report generated",
            ["Plugins.Misc.SearchKeywordTracker.NoReportGenerated"] = "No report has been generated yet.",
            ["Plugins.Misc.SearchKeywordTracker.Log.CapturedKeyword"] = "SearchKeywordTracker: captured keyword {0} for CustomerId {1}.",
            ["Plugins.Misc.SearchKeywordTracker.Log.FailedToRecordSearchKeyword"] = "SearchKeywordTracker: failed to record search keyword.",
            ["Plugins.Misc.SearchKeywordTracker.SearchKeywordReport"] = "SearchKeywordReport",
            ["Plugins.Misc.SearchKeywordTracker.SearchKeywords"] = "SearchKeywordReport",
            ["Plugins.Misc.SearchKeywordTracker.Keyword"] = "Keyword",
            ["Plugins.Misc.SearchKeywordTracker.SearchCount"] = "Search Count",
            ["Plugins.Misc.SearchKeywordTracker.CustomerEmails"] = "Customer Emails",
            ["Plugins.Misc.SearchKeywordTracker.Log.GeneratedMonthlyReport"] = "SearchKeywordTracker: generated monthly report {0} with {1} keyword rows.",
            ["Plugins.Misc.SearchKeywordTracker.DownloadPathNotConfigure"] = "Download folder path is not configured.",

            ["Plugins.Misc.SearchKeywordTracker.Fields.SearchKeywordTrackerSettings"] = "Search Keyword Tracker - Settings",
            ["Plugins.Misc.SearchKeywordTracker.Fields.GeneralSettings"] = "General settings",
            ["Plugins.Misc.SearchKeywordTracker.Fields.MonthlyExcelReport"] = "Monthly Excel report",
            ["Plugins.Misc.SearchKeywordTracker.Fields.ManualFileDownload"] = "Manual File Download",
        });

        await base.InstallAsync();
    }
      
    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<SearchKeywordTrackerSettings>();

        var task = await _scheduleTaskService.GetTaskByTypeAsync(SearchKeywordTrackerDefaults.MonthlyReportTaskType);
        if (task != null)
            await _scheduleTaskService.DeleteTaskAsync(task);

        await _localizationService.DeleteLocaleResourcesAsync("Plugins.Misc.SearchKeywordTracker");

        await base.UninstallAsync();
    }

    #endregion
}
