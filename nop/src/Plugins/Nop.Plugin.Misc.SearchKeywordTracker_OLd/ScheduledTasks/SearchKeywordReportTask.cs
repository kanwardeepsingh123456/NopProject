using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Plugin.Misc.SearchKeywordTracker.Services.Reports;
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
    private readonly SearchKeywordTrackerSettings _settings;
    private readonly ISearchKeywordReportService _reportService;
    private readonly ILogger _logger;

    public SearchKeywordReportTask(
        SearchKeywordTrackerSettings settings,
        ISearchKeywordReportService reportService,
        ILogger logger)
    {
        _settings = settings;
        _reportService = reportService;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        if (!_settings.Enabled)
            return;

        try
        {
            var now = DateTime.UtcNow;
            var firstDayOfCurrentMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc); 
        
            // previous full calendar month: [fromUtc, toUtc)
            var fromUtc = firstDayOfCurrentMonth.AddMonths(-1);
            // var toUtc = firstDayOfCurrentMonth;
           // var toUtc = DateTime.UtcNow;

            var filePath = await _reportService.GenerateMonthlyExcelReportAsync(
                fromUtc, now, _settings.IgnoreGuestCustomers, _settings.ReportFolder);

            var deleted = _reportService.CleanupOldReports(_settings.ReportFolder, _settings.RetentionDays);

            if (_settings.EnableLogging && deleted > 0)
                await _logger.InformationAsync($"SearchKeywordTracker: cleaned up {deleted} old report file(s).");
        }
        catch (Exception ex)
        {
            if (_settings.EnableLogging)
                await _logger.ErrorAsync("SearchKeywordTracker: scheduled report generation failed.", ex);
        }
    }
}
