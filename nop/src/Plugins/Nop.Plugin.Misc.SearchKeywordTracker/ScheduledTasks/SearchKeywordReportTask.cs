using Nop.Plugin.Misc.SearchKeywordTracker.Services.Reports;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.ScheduleTasks;

namespace Nop.Plugin.Misc.SearchKeywordTracker.ScheduledTasks;

/// <summary>
/// Periodically generates the search keyword report and saves it to disk.
/// Must never throw — StopOnError is configured as false, and an unhandled
/// exception here would otherwise surface as a task failure in the admin grid.
/// </summary>
public class SearchKeywordReportTask : IScheduleTask
{
    #region Fields

    private readonly SearchKeywordTrackerSettings _settings;
    private readonly ISearchKeywordReportService _reportService;
    private readonly ILogger _logger;
    private readonly ILocalizationService _localizationService;
    private readonly IScheduleTaskService _scheduleTaskService;

    #endregion

    #region Ctor
    public SearchKeywordReportTask(
    SearchKeywordTrackerSettings settings,
    ISearchKeywordReportService reportService,
    ILogger logger,
    ILocalizationService localizationService,
    IScheduleTaskService scheduleTaskService)
    {
        _settings = settings;
        _reportService = reportService;
        _logger = logger;
        _localizationService = localizationService;
        _scheduleTaskService = scheduleTaskService;
    }
    #endregion

    #region Methods

    /// <summary>
    /// Executes the scheduled task to generate the monthly search keyword report.
    /// Generates an Excel report for the previous calendar month, removes expired
    /// report files based on the retention settings, and logs the execution results
    /// when logging is enabled.
    /// </summary>
    /// <returns>A task that represents the asynchronous scheduled task execution.</returns>

    public async Task ExecuteAsync()
    {
        if (!_settings.Enabled)
            return;

        try
        {
            var now = DateTime.UtcNow;

            var scheduleTask = await _scheduleTaskService.GetTaskByTypeAsync(
                SearchKeywordTrackerDefaults.ReportScheduleTaskType);
            
            DateTime? fromUtc = scheduleTask?.LastSuccessUtc;
            DateTime? toUtc = now;

            var filePath = await _reportService.GenerateScheduledSearchKeywordReportAsync(
                fromUtc, toUtc, _settings.IgnoreGuestCustomers, _settings.ReportFolder);

            var deleted = _reportService.CleanupOldReports(_settings.ReportFolder, _settings.RetentionDays);

            if (_settings.EnableLogging && deleted > 0)
            {
                var message = string.Format(
                                    await _localizationService.GetResourceAsync(
                                    "Plugins.Misc.SearchKeywordTracker.Log.CleanedUpOldReportFiles"),
                                     deleted);

                await _logger.InformationAsync(message);
            }
        }
        catch (Exception ex)
        {
            if (_settings.EnableLogging)
            {
                var message = await _localizationService.GetResourceAsync(
                                "Plugins.Misc.SearchKeywordTracker.Log.ScheduledReportGenerationFailed");

                await _logger.ErrorAsync(message, ex);
            }               
        }
    }
    #endregion
}
