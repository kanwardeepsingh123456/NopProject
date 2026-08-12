using DocumentFormat.OpenXml.Wordprocessing;
using Nop.Core;
using Nop.Core.CustomCode.Domain.CustomTax;
using Nop.Core.Domain.Cms;
using Nop.Core.Domain.ScheduleTasks;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Plugin.Misc.SearchKeywordTracker.Domain;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Services.ScheduleTasks;
using Nop.Web.Framework.Menu;

namespace Nop.Plugin.Misc.SearchKeywordTracker;

/// <summary>
/// Search Keyword Tracker plugin - captures storefront search keywords per customer
/// and produces a monthly Excel usage report.
/// </summary>
public class SearchKeywordTrackerPlugin : BasePlugin, IMiscPlugin
{
    private readonly ISettingService _settingService;
    private readonly IScheduleTaskService _scheduleTaskService;
    private readonly ILocalizationService _localizationService;
    private readonly Nop.Core.IWebHelper _webHelper;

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

    /// <summary>
    /// Gets the configuration page URL, shown in Admin > Plugins list
    /// </summary>
    public override string GetConfigurationPageUrl()
    {
        return $"{_webHelper.GetStoreLocation()}Admin/SearchKeywordTracker/Configure";
    }

    /// <inheritdoc/>
    public override async Task InstallAsync()
    {
        // default settings
        var settings = new SearchKeywordTrackerSettings
        {
            Enabled = true,
            EnableLogging = true,
            IgnoreGuestCustomers = false,
            ReportFolder = SearchKeywordTrackerDefaults.DefaultReportFolder,
            RetentionDays = 90,
            ScheduledTaskSeconds = 2_592_000 // 30 days
        };
        await _settingService.SaveSettingAsync(settings);
        //await _settingService.SaveSettingAsync(new SearchKeywordTrackerSettings
        //{
        //    Enabled = true,
        //    EnableLogging = true,
        //    IgnoreGuestCustomers = true,
        //    ReportFolder = "SearchKeywordReports",
        //    RetentionDays = 365,
        //    EnableMonthlyScheduledReport = true,
        //    ScheduledTaskSeconds = 2_592_000 // 30 days
        //});

        // register the scheduled task (schema/table itself is created by the FluentMigrator
        // [NopMigration] migration in this assembly, run automatically by nopCommerce)

        var existingTask = await _scheduleTaskService.GetTaskByTypeAsync(SearchKeywordTrackerDefaults.ReportScheduleTaskType);
        if (existingTask == null)
        {
            await _scheduleTaskService.InsertTaskAsync(new ScheduleTask
            {
                Name = SearchKeywordTrackerDefaults.ReportScheduleTaskName,
                Seconds = settings.ScheduledTaskSeconds,
                Type = SearchKeywordTrackerDefaults.ReportScheduleTaskType,
                Enabled = true,
                StopOnError = false,
                LastEndUtc = null,
                LastSuccessUtc = null
            });
        }
        //if (await _scheduleTaskService.GetTaskByTypeAsync(SearchKeywordTrackerDefaults.MonthlyReportTaskType) == null)
        //{
        //    await _scheduleTaskService.InsertTaskAsync(new ScheduleTask
        //    {
        //        Name = SearchKeywordTrackerDefaults.MonthlyReportTaskName,
        //        Seconds = SearchKeywordTrackerDefaults.DefaultTaskIntervalInSeconds,
        //        Type = SearchKeywordTrackerDefaults.MonthlyReportTaskType,
        //        Enabled = true,
        //        StopOnError = false
        //    });
        //}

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
            ["Plugins.Misc.SearchKeywordTracker.Fields.NoRecordsFound"] = "No records found for the selected date range."
        });

        await base.InstallAsync();
    }

    /// <inheritdoc/>
    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<SearchKeywordTrackerSettings>();

        var task = await _scheduleTaskService.GetTaskByTypeAsync(SearchKeywordTrackerDefaults.MonthlyReportTaskType);
        if (task != null)
            await _scheduleTaskService.DeleteTaskAsync(task);

        await _localizationService.DeleteLocaleResourcesAsync("Plugins.Misc.SearchKeywordTracker");

        await base.UninstallAsync();
    }

 }
//public class SearchKeywordTracker : BasePlugin
//{
//    private const string SystemName = "Nop.Plugin.Misc.SearchKeyword";
//    private readonly ISettingService _settingService;

//    public SearchKeywordTracker(
//        ISettingService settingService)
//    {
//        _settingService = settingService;        
//    }

//    public override async Task InstallAsync()
//    {
//        // 1. Save plugin default settings
//        var settings = new SearchKeywordTrackerSettings
//        {
//            Enabled = true,
//            EnableLogging = true,
//            IgnoreGuestCustomers = true,
//            ReportFolder = "SearchKeywordTracker"
//        };

//        await _settingService.SaveSettingAsync(settings);

//        // 2. Register widget system name (if your plugin is a widget)
//        var widgetSettings = await _settingService.LoadSettingAsync<WidgetSettings>();

//        if (widgetSettings.ActiveWidgetSystemNames == null)
//            widgetSettings.ActiveWidgetSystemNames = new List<string>();

//        if (!widgetSettings.ActiveWidgetSystemNames.Contains(SystemName))
//        {
//            widgetSettings.ActiveWidgetSystemNames.Add(SystemName);
//            await _settingService.SaveSettingAsync(widgetSettings);
//        }

//        // 3. Always call base last
//        await base.InstallAsync();
//    }

//    public override async Task UninstallAsync()
//    {
//        await base.UninstallAsync();
//    }
//}