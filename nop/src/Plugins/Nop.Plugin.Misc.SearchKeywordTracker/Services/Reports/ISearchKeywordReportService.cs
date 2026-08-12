using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Plugin.Misc.SearchKeywordTracker.Domain;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Services.Reports;

/// <summary>
/// Builds the aggregated keyword report and renders it to an .xlsx file
/// </summary>
public interface ISearchKeywordReportService
{
    /// <summary>
    /// Gets the aggregated report data for the given UTC date range:
    /// grouped by keyword, with total search count and distinct customer e-mails.
    /// </summary>
    /// <param name="fromUtc">Inclusive start of the period</param>
    /// <param name="toUtc">Exclusive end of the period</param>
    /// <param name="ignoreGuestCustomers">Whether guest customers should be excluded</param>
    Task<IList<SearchKeywordReportItem>> GetAggregatedReportAsync(DateTime? fromUtc, DateTime toUtc, bool ignoreGuestCustomers);

    /// <summary>
    /// Generates the .xlsx report for the given period and saves it to <paramref name="reportFolder"/>.
    /// </summary>
    /// <param name="fromUtc">Inclusive start of the period</param>
    /// <param name="toUtc">Exclusive end of the period</param>
    /// <param name="ignoreGuestCustomers">Whether guest customers should be excluded</param>
    /// <param name="reportFolder">
    /// Target folder. May be a path relative to ~/App_Data or an absolute path.
    /// When null/empty, defaults to ~/App_Data/SearchReports.
    /// </param>
    /// <returns>The full physical path of the generated file</returns>
    Task<string> GenerateScheduledSearchKeywordReportAsync(DateTime? fromUtc, DateTime? toUtc, bool ignoreGuestCustomers, string reportFolder);

    /// <summary>
    /// Resolves the configured report folder (or the default) to a full physical path,
    /// creating the directory if it does not yet exist.
    /// </summary>
    string ResolveReportFolder(string reportFolder);

    /// <summary>
    /// Deletes report files older than <paramref name="retentionDays"/> days from the report folder.
    /// </summary>
    /// <returns>Number of files deleted</returns>
    int CleanupOldReports(string reportFolder, int retentionDays);

    /// <summary>
    /// Returns the full path of the most recently generated report file in
    /// <paramref name="reportFolder"/>, or null if none exist yet.
    /// Used by the admin "download" action - scheduled tasks have no HTTP context to
    /// stream a response through, so the task only ever writes to disk; downloading
    /// happens via a normal controller action reading that same file back.
    /// </summary>
    string GetLatestReportFilePath(string reportFolder);

    /// <summary>
    /// Generates an Excel report for search keyword logs within the given UTC range,
    /// saving it to <paramref name="destinationFolder"/> and returning the full file path.
    /// Returns null if there are no matching records.
    /// </summary>
    Task<string> GenerateExcelReportAsync(DateTime fromUtc, DateTime toUtc, string destinationFolder);


    /// <summary>
    /// Records a single search event. Never deduplicates - every call inserts a new row.
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <param name="keyword">Raw search keyword</param>
    Task InsertLogAsync(int customerId, string keyword);

    /// <summary>
    /// Gets a paged list of search logs for the admin grid, optionally filtered.
    /// </summary>
    Task<IPagedList<SearchKeywordLog>> SearchLogsAsync(string keyword = null, int? customerId = null,
        DateTime? createdFromUtc = null, DateTime? createdToUtc = null,
        int pageIndex = 0, int pageSize = int.MaxValue);

    /// <summary>
    /// Gets all logs whose CreatedOnUtc falls within the given UTC range (inclusive from, exclusive to).
    /// Used by the monthly report generator. Not paged - callers should bound the date range.
    /// </summary>
    Task<System.Collections.Generic.IList<SearchKeywordLog>> GetLogsByDateRangeAsync(DateTime fromUtc, DateTime toUtc);

    /// <summary>
    /// Deletes logs older than the given UTC date. Used for optional data retention/cleanup.
    /// </summary>
    Task<int> DeleteLogsOlderThanAsync(DateTime olderThanUtc);
}
