using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Nop.Core.Domain.Customers;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Plugin.Misc.SearchKeywordTracker.Domain;
using Nop.Services.Customers;
using Nop.Services.Logging;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Services.Reports;

/// <summary>
/// Default implementation of <see cref="ISearchKeywordReportService"/>.
/// </summary>
public class SearchKeywordReportService : ISearchKeywordReportService
{
    private readonly IRepository<SearchKeywordLog> _searchKeywordLogRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<CustomerCustomerRoleMapping> _customerRoleMappingRepository;
    private readonly ICustomerService _customerService;
    private readonly INopFileProvider _fileProvider;
    private readonly ILogger _logger;

    public SearchKeywordReportService(
        IRepository<SearchKeywordLog> searchKeywordLogRepository,
        IRepository<Customer> customerRepository,
        IRepository<CustomerCustomerRoleMapping> customerRoleMappingRepository,
        ICustomerService customerService,
        INopFileProvider fileProvider,
        ILogger logger)
    {
        _searchKeywordLogRepository = searchKeywordLogRepository;
        _customerRepository = customerRepository;
        _customerRoleMappingRepository = customerRoleMappingRepository;
        _customerService = customerService;
        _fileProvider = fileProvider;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task<IList<SearchKeywordReportItem>> GetAggregatedReportAsync(DateTime fromUtc, DateTime toUtc, bool ignoreGuestCustomers)
    {
        // Single joined query against the DB (logs join customers) instead of looking up
        // the customer per log row - this is the key point that avoids N+1 queries.
        var logsQuery = _searchKeywordLogRepository.Table
            .Where(l => l.CreatedOnUtc >= fromUtc && l.CreatedOnUtc < toUtc);

        var joined =
            from log in logsQuery
            join customer in _customerRepository.Table on log.CustomerId equals customer.Id
            where !customer.Deleted
            select new { log.Keyword, customer.Id, customer.Email,log.CreatedOnUtc };

        if (ignoreGuestCustomers)
        {
            var guestRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.GuestsRoleName);
            if (guestRole != null)
            {
                // still expressed as one subquery/EXISTS in the generated SQL - not a per-row round trip
                var guestCustomerIds = _customerRoleMappingRepository.Table
                    .Where(m => m.CustomerRoleId == guestRole.Id)
                    .Select(m => m.CustomerId);

                joined = joined.Where(x => !guestCustomerIds.Contains(x.Id));
            }
        }

        // materialize with a single round trip, then aggregate in memory. Aggregating
        // (distinct emails + string.Join) is done client-side because building a portable
        // "GROUP_CONCAT"-style expression in LINQ is provider-specific; the single upstream
        // query already avoids the N+1 problem, so this remains one DB call regardless of
        // how many distinct keywords/customers exist.
        var rows = await joined.ToListAsync();

        //var report = rows
        //    .GroupBy(x => x.Keyword.ToLower())
        //    .Select(g => new SearchKeywordReportItem
        //    {
        //        Keyword = g.Key,
        //        SearchCount = g.Count(),
        //        CustomerEmails = string.Join(";", g
        //            .Select(x => x.Email)
        //            .Where(email => !string.IsNullOrWhiteSpace(email))
        //            .Distinct(StringComparer.OrdinalIgnoreCase))
        //    })
        //    .OrderByDescending(x => x.SearchCount)
        //    .ThenBy(x => x.Keyword)
        //    .ToList();

        var report = rows
                  .GroupBy(x => x.Keyword.ToLowerInvariant())
                  .Select(g =>
                  {
                      var latest = g
                          .OrderByDescending(x => x.CreatedOnUtc) // latest record
                          .First();
                  
                      return new SearchKeywordReportItem
                      {
                          // Use the latest keyword text from the DB
                          Keyword = latest.Keyword,
                  
                          SearchCount = g.Count(),
                  
                          CustomerEmails = string.Join(";",
                              g.Select(x => x.Email)
                               .Where(email => !string.IsNullOrWhiteSpace(email))
                               .Distinct(StringComparer.OrdinalIgnoreCase))
                      };
                  })
                  .OrderByDescending(x => x.SearchCount)
                  .ThenBy(x => x.Keyword)
                  .ToList();

        return report;
    }

    /// <inheritdoc/>
    public async Task<string> GenerateMonthlyExcelReportAsync(DateTime fromUtc, DateTime toUtc, bool ignoreGuestCustomers, string reportFolder)
    {
        var report = await GetAggregatedReportAsync(fromUtc, toUtc, ignoreGuestCustomers);

        var folder = ResolveReportFolder(reportFolder);
        var fileName = $"SearchKeywordReport_{fromUtc:yyyy_MM}.xlsx";
        var filePath = _fileProvider.Combine(folder, fileName);

        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add("Search Keywords");

            worksheet.Cell(1, 1).Value = "Keyword";
            worksheet.Cell(1, 2).Value = "Search Count";
            worksheet.Cell(1, 3).Value = "Customer Emails";
            worksheet.Range(1, 1, 1, 3).Style.Font.Bold = true;

            var row = 2;
            foreach (var item in report)
            {
                worksheet.Cell(row, 1).Value = item.Keyword;
                worksheet.Cell(row, 2).Value = item.SearchCount;
                worksheet.Cell(row, 3).Value = item.CustomerEmails;
                row++;
            }

            worksheet.Columns().AdjustToContents();

            await using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            await _fileProvider.WriteAllBytesAsync(filePath, stream.ToArray());
        }

        await _logger.InformationAsync($"SearchKeywordTracker: generated monthly report '{fileName}' with {report.Count} keyword rows.");

        return filePath;
    }

    /// <inheritdoc/>
    public string ResolveReportFolder(string reportFolder)
    {
        string folder;
        if (string.IsNullOrWhiteSpace(reportFolder))
            folder = _fileProvider.GetAbsolutePath("App_Data", SearchKeywordTrackerDefaults.DefaultReportFolder);
        else if (Path.IsPathRooted(reportFolder))
            folder = reportFolder; // admin configured an absolute path
        else
            folder = _fileProvider.GetAbsolutePath("App_Data", reportFolder); // relative to ~/App_Data

        if (!_fileProvider.DirectoryExists(folder))
            _fileProvider.CreateDirectory(folder);

        return folder;
    }

    /// <inheritdoc/>
    public int CleanupOldReports(string reportFolder, int retentionDays)
    {
        if (retentionDays <= 0)
            return 0;

        var folder = ResolveReportFolder(reportFolder);
        if (!_fileProvider.DirectoryExists(folder))
            return 0;

        var cutoff = DateTime.UtcNow.AddDays(-retentionDays);
        var deleted = 0;

        foreach (var file in _fileProvider.GetFiles(folder, "SearchKeywordReport_*.xlsx"))
        {
            var lastWriteUtc = _fileProvider.GetLastWriteTimeUtc(file);
            if (lastWriteUtc >= cutoff)
                continue;

            _fileProvider.DeleteFile(file);
            deleted++;
        }

        return deleted;
    }

    /// <inheritdoc/>
    public string GetLatestReportFilePath(string reportFolder)
    {
        var folder = ResolveReportFolder(reportFolder);
        if (!_fileProvider.DirectoryExists(folder))
            return null;

        return _fileProvider.GetFiles(folder, "SearchKeywordReport_*.xlsx")
            .OrderByDescending(file => _fileProvider.GetLastWriteTimeUtc(file))
            .FirstOrDefault();
    }
}