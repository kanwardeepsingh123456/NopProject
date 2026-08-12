namespace Nop.Plugin.Misc.SearchKeywordTracker
{
    /// <summary>
    /// Represents plugin constants
    /// </summary>
    public static class SearchKeywordTrackerDefaults
    {
        /// <summary>
        /// Gets the plugin system name
        /// </summary>
        public static string SystemName => "Misc.SearchKeywordTracker";

        /// <summary>
        /// Gets the name of the "catalog" controller that hosts the storefront search action
        /// </summary>
        public static string SearchControllerName => "Catalog";

        /// <summary>
        /// Gets the name of the storefront search action to intercept
        /// </summary>
        public static string SearchActionName => "Search";

        /// <summary>
        /// Gets the query string / form key that carries the search term on the search action
        /// </summary>
        public static string SearchTermParameterName => "q";

        /// <summary>
        /// Gets the default sub-folder (under App_Data) used to store generated reports
        /// when no custom folder has been configured
        /// </summary>
        public static string DefaultReportFolder => "SearchReports";

        /// <summary>
        /// Gets the type name of the scheduled task that generates the monthly Excel report.
        /// Kept as a constant so the value used on plugin install matches the task class.
        /// </summary>
        public static string MonthlyReportTaskType =>
            "Nop.Plugin.Misc.SearchKeywordTracker.ScheduledTasks.SearchKeywordReportTask, Nop.Plugin.Misc.SearchKeywordTracker";

        /// <summary>
        /// Gets the friendly name of the scheduled task as it will appear in Admin > Schedule tasks
        /// </summary>
        public static string MonthlyReportTaskName => "Generate monthly search keyword report";

        /// <summary>
        /// Gets the default interval (in seconds) for the scheduled task.
        /// nopCommerce's ScheduleTask engine only supports a fixed interval (no cron),
        /// so we run daily and let the task itself decide (based on settings/last-run date)
        /// whether "this month's" report still needs to be generated. This keeps the task
        /// safe to run more often than monthly without producing duplicate reports.
        /// </summary>
        public const int DefaultTaskIntervalInSeconds = 86400; // 24 hours

        /// <summary>
        /// Gets the generic-attribute / settings key used to remember the last year-month
        /// (yyyyMM) for which the monthly report was generated, to make the task idempotent.
        /// </summary>
        public static string LastReportGeneratedForPeriodSettingKey => "SearchKeywordTrackerSettings.LastReportPeriod";

        /// <summary>
        /// Gets the admin area route/area name segment used for this plugin's controller
        /// </summary>
        public static string AdminAreaName => "Admin";

        public const string ReportScheduleTaskType =
          "Nop.Plugin.Misc.SearchKeywordTracker.ScheduledTasks.SearchKeywordReportTask, Nop.Plugin.Misc.SearchKeywordTracker";

        public const string ReportScheduleTaskName = "Search Keyword Tracker - Monthly Excel Report";
    }
}
