using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    Task<IList<SearchKeywordReportItem>> GetAggregatedReportAsync(DateTime fromUtc, DateTime toUtc, bool ignoreGuestCustomers);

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
    Task<string> GenerateMonthlyExcelReportAsync(DateTime fromUtc, DateTime toUtc, bool ignoreGuestCustomers, string reportFolder);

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
     

}
