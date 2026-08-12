using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Core.Infrastructure;
using Nop.Plugin.Misc.SearchKeywordTracker.Areas.Admin.Models;
using Nop.Plugin.Misc.SearchKeywordTracker.Domain;
using Nop.Plugin.Misc.SearchKeywordTracker.Services.Reports;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Models.Extensions;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Areas.Admin.Controllers
{
    /// <summary>
    /// Admin controller: plugin settings, the search-logs grid, and the reports page.
    /// </summary>
    [Area(AreaNames.ADMIN)]
    [AuthorizeAdmin]
    [AutoValidateAntiforgeryToken]
    public class SearchKeywordTrackerController : BasePluginController
    {
        #region Fields
        private readonly ISettingService _settingService;
        private readonly ISearchKeywordReportService _searchKeywordReportService;
        private readonly IPermissionService _permissionService;
        private readonly INotificationService _notificationService;
        private readonly ILocalizationService _localizationService;
        private readonly SearchKeywordTrackerSettings _settings;
        private readonly INopFileProvider _fileProvider;
        #endregion

        #region Ctor
        public SearchKeywordTrackerController(
            ISettingService settingService,
            ISearchKeywordReportService searchKeywordReportService,
            IPermissionService permissionService,
            INotificationService notificationService,
            ILocalizationService localizationService,
            SearchKeywordTrackerSettings settings,
            INopFileProvider fileProvider)
        {
            _settingService = settingService;
            _searchKeywordReportService = searchKeywordReportService;
            _permissionService = permissionService;
            _notificationService = notificationService;
            _localizationService = localizationService;
            _settings = settings;
            _fileProvider = fileProvider;
        }
        #endregion

        #region Methods

        #region Settings

        /// <summary>
        /// Displays the Search Keyword Tracker configuration page.
        /// Loads the plugin settings and prepares the configuration model
        /// used by the administration view.
        /// </summary>
        /// <returns>The configuration view.</returns>
        public async Task<IActionResult> Configure()
        {
            var settings = await _settingService.LoadSettingAsync<SearchKeywordTrackerSettings>();

            var model = new ConfigurationModel
            {
                Enabled = settings.Enabled,
                EnableLogging = settings.EnableLogging,
                IgnoreGuestCustomers = settings.IgnoreGuestCustomers,
                ReportFolder = settings.ReportFolder,
                RetentionDays = settings.RetentionDays,
                EnableMonthlyScheduledReport = settings.EnableMonthlyScheduledReport,
                EnableManualFileDownload = settings.EnableManualFileDownload,
                DownloadRangeTypeId = (int)(settings.DownloadRangeType == 0
                    ? DownloadRangeType.LastDay
                    : settings.DownloadRangeType),
                ManualFromDate = settings.ManualFromDate,
                ManualToDate = settings.ManualToDate,
                DownloadFolderPath = settings.DownloadFolderPath
            };

            model.DownloadRangeTypes = new List<SelectListItem>();
            foreach (var rt in Enum.GetValues<DownloadRangeType>())
            {
                model.DownloadRangeTypes.Add(new SelectListItem
                {
                    Value = ((int)rt).ToString(),
                    Text = await _localizationService.GetLocalizedEnumAsync(rt)
                });
            }

            return View("~/Plugins/Misc.SearchKeywordTracker/Areas/Admin/Views/SearchKeywordTracker/Configure.cshtml", model);
        }

        /// <summary>
        /// Updates the Search Keyword Tracker configuration settings.
        /// Validates the submitted values, saves the settings, and reloads
        /// the configuration page with a success notification.
        /// </summary>
        /// <param name="model">The configuration model containing the updated settings.</param>
        /// <returns>The configuration view.</returns>
        [HttpPost]
        public async Task<IActionResult> Configure(ConfigurationModel model)
        {
            if (!ModelState.IsValid)
                return await Configure();

            var settings = await _settingService.LoadSettingAsync<SearchKeywordTrackerSettings>();
            settings.Enabled = model.Enabled;
            settings.EnableLogging = model.EnableLogging;
            settings.IgnoreGuestCustomers = model.IgnoreGuestCustomers;
            settings.ReportFolder = model.ReportFolder;
            settings.RetentionDays = model.RetentionDays;
            settings.EnableMonthlyScheduledReport = model.EnableMonthlyScheduledReport;
            settings.EnableManualFileDownload = model.EnableManualFileDownload;
            settings.DownloadRangeType = (DownloadRangeType)model.DownloadRangeTypeId;
            settings.ManualFromDate = model.ManualFromDate;
            settings.ManualToDate = model.ManualToDate;
            settings.DownloadFolderPath = model.DownloadFolderPath;

            if (settings.EnableManualFileDownload
                && settings.DownloadRangeType == DownloadRangeType.Custom)
            {
                if (settings.ManualFromDate == null)
                    ModelState.AddModelError(string.Empty,
                        await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.Fields.FromDate.Required"));

                if (settings.ManualToDate == null)
                    ModelState.AddModelError(string.Empty,
                        await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.Fields.ToDate.Required"));

                if (settings.ManualFromDate != null && settings.ManualToDate != null
                    && settings.ManualFromDate > settings.ManualToDate)
                    ModelState.AddModelError(string.Empty,
                        await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.Fields.InvalidDateRange"));

                if (!ModelState.IsValid)
                    return await Configure();
            }
            await _settingService.SaveSettingAsync(settings);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

            return await Configure();
        }

        #endregion

        #region Search logs

        /// <summary>
        /// Displays the search keyword logs list page.
        /// Initializes the search model with the default grid page size
        /// and returns the search logs view.
        /// </summary>
        /// <returns>The search logs view.</returns>
        public async Task<IActionResult> SearchLogs()
        {
            var searchModel = new SearchLogSearchModel();
            searchModel.SetGridPageSize();

            return View("~/Plugins/Misc.SearchKeywordTracker/Areas/Admin/Views/SearchKeywordTracker/SearchLogs.cshtml", searchModel);
        }

        /// <summary>
        /// Retrieves search keyword log records based on the provided search criteria
        /// and prepares the data for the admin grid display.
        /// </summary>
        /// <param name="searchModel">The search model containing filtering and paging information.</param>
        /// <returns>A JSON result containing the prepared search log grid data.</returns>
        [HttpPost]
        public async Task<IActionResult> SearchLogsList(SearchLogSearchModel searchModel)
        {
            var logs = await _searchKeywordReportService.SearchLogsAsync(
                keyword: searchModel.SearchKeyword,
                customerId: searchModel.SearchCustomerId > 0 ? searchModel.SearchCustomerId : (int?)null,
                pageIndex: searchModel.Page - 1,
                pageSize: searchModel.PageSize);

            var model = await new SearchLogListModel().PrepareToGridAsync(
                     searchModel,
                     logs,
                     () => logs.SelectAwait(async log => new SearchLogModel
                     {
                         Id = log.Id,
                         Keyword = log.Keyword,
                         CustomerId = log.CustomerId,
                         CreatedOnUtc = log.CreatedOnUtc
                     }));

            return Json(model);
            
        }

        #endregion

        #region Reports

        /// <summary>
        /// Displays the search keyword reports page.
        /// Initializes the report search model and returns the reports view.
        /// </summary>
        /// <returns>The reports view.</returns>
        public async Task<IActionResult> Reports()
        { 
            return View("~/Plugins/Misc.SearchKeywordTracker/Areas/Admin/Views/SearchKeywordTracker/Reports.cshtml", new ReportSearchModel());
        }

        /// <summary>
        /// Returns a live, in-browser preview of the current month's aggregated keyword data
        /// (same grouping logic used by the Excel export) - grid data endpoint.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ReportsList(ReportSearchModel searchModel)
        {
            var settings = await _settingService.LoadSettingAsync<SearchKeywordTrackerSettings>();

            var now = DateTime.UtcNow;
            var fromUtc = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var toUtc = fromUtc.AddMonths(1);

            var report = await _searchKeywordReportService.GetAggregatedReportAsync(fromUtc, toUtc, settings.IgnoreGuestCustomers);

            // aggregation already happened in a single DB round trip inside the report service;
            // wrap the already-materialized in-memory list in a standard IPagedList<T> so this
            // grid uses the exact same PrepareToGridAsync convention as SearchLogsList
            var pagedReport = new Nop.Core.PagedList<SearchKeywordReportItem>(report, searchModel.Page - 1, searchModel.PageSize);

            var model = await new ReportListModel().PrepareToGridAsync(
                     searchModel,
                     pagedReport,
                     () => pagedReport.SelectAwait(async log => new ReportItemModel
                     {
                         Keyword = log.Keyword,
                         SearchCount = log.SearchCount,
                         CustomerEmails = log.CustomerEmails
                     }));

            return Json(model);
        }
                                                                                                                                                                                                                                                
        /// <summary>
        /// Manually triggers generation of the previous month's Excel report on demand,
        /// independent of the monthly scheduled task.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GenerateReportNow()
        {
            var settings = await _settingService.LoadSettingAsync<SearchKeywordTrackerSettings>();

            var now = DateTime.UtcNow;
            var firstOfCurrentMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var fromUtc = firstOfCurrentMonth.AddMonths(-1);
            var toUtc = firstOfCurrentMonth;

            var filePath = await _searchKeywordReportService.GenerateScheduledSearchKeywordReportAsync(
                fromUtc, toUtc, settings.IgnoreGuestCustomers, settings.ReportFolder);

            _notificationService.SuccessNotification($"{await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.ReportGenerated")} : {filePath}"); 

            return RedirectToAction("Reports");
        }

        /// <summary>
        /// Downloads the most recently generated Excel report file.
        /// This is the "downloadable" half of the scheduled-task requirement: the task itself
        /// runs in the background with no HTTP context and can only write to disk, so serving
        /// the file to a browser is handled here, in a normal controller action, by reading the
        /// same file back from the configured report folder on demand.
        /// </summary>
        public async Task<IActionResult> DownloadLatestReport()
        {
            var settings = await _settingService.LoadSettingAsync<SearchKeywordTrackerSettings>();

            var filePath = _searchKeywordReportService.GetLatestReportFilePath(settings.ReportFolder);
            if (string.IsNullOrEmpty(filePath) || !System.IO.File.Exists(filePath))
            {
                _notificationService.ErrorNotification($"{await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.NoReportGenerated")}"); 
                return RedirectToAction("Reports");
            }

            var fileName = System.IO.Path.GetFileName(filePath);
            var bytes = await System.IO.File.ReadAllBytesAsync(filePath);

            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        /// <summary>
        /// Generates and downloads the current month's search keyword report as an Excel file.
        /// Verifies the required permissions, generates the report file, reads the file content,
        /// and returns it as a downloadable file response.
        /// </summary>
        /// <returns>The generated Excel report file or an access denied result.</returns>
        public async Task<IActionResult> DownloadReportNow()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermission.Configuration.MANAGE_PLUGINS))
                return AccessDeniedView();

            var now = DateTime.UtcNow;
            var fromUtc = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var toUtc = now;

            var filePath = await _searchKeywordReportService.GenerateScheduledSearchKeywordReportAsync(
                fromUtc, toUtc, _settings.IgnoreGuestCustomers, _settings.ReportFolder);

            var bytes = await _fileProvider.ReadAllBytesAsync(filePath);
            var fileName = _fileProvider.GetFileName(filePath);

            return File(bytes, MimeTypes.TextXlsx, fileName);
        }

        /// <summary>
        /// Generates the report for the configured/selected range and streams it to the browser.
        /// </summary>
        [HttpPost]
        [CheckPermission(StandardPermission.Configuration.MANAGE_PLUGINS)]
        public async Task<IActionResult> DownloadReport(ConfigurationModel model)
        {
            var settings = await _settingService.LoadSettingAsync<SearchKeywordTrackerSettings>();
            var rangeType = (DownloadRangeType)model.DownloadRangeTypeId;

            DateTime fromUtc, toUtc;
            var nowUtc = DateTime.UtcNow;

            switch (rangeType)
            {
                case DownloadRangeType.LastDay:
                    fromUtc = nowUtc.AddDays(-1);
                    toUtc = nowUtc;
                    break;
                case DownloadRangeType.LastWeek:
                    fromUtc = nowUtc.AddDays(-7);
                    toUtc = nowUtc;
                    break;
                case DownloadRangeType.LastMonth:
                    fromUtc = nowUtc.AddMonths(-1);
                    toUtc = nowUtc;
                    break;
                case DownloadRangeType.Custom:
                    if (model.ManualFromDate == null || model.ManualToDate == null)
                    {
                        _notificationService.ErrorNotification(
                            await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.Fields.InvalidDateRange"));
                        return RedirectToAction("Configure");
                    }
                    if (model.ManualFromDate > model.ManualToDate)
                    {
                        _notificationService.ErrorNotification(
                            await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.Fields.InvalidDateRange"));
                        return RedirectToAction("Configure");
                    }
                    fromUtc = model.ManualFromDate.Value;
                    toUtc = model.ManualToDate.Value;
                    break;
                default:
                    _notificationService.ErrorNotification(
                        await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.Fields.InvalidDateRange"));
                    return RedirectToAction("Configure");
            }

            if (string.IsNullOrWhiteSpace(model.DownloadFolderPath))
            {
                _notificationService.ErrorNotification(
                    await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.Fields.FolderPath.Invalid"));
                return RedirectToAction("Configure");
            }

            string filePath;
            try
            {
               filePath = await _searchKeywordReportService.GenerateExcelReportAsync(fromUtc, toUtc, model.DownloadFolderPath);
            }
            catch (Exception)
            {
                _notificationService.ErrorNotification(
                    await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.Fields.FolderPath.Invalid"));
                return RedirectToAction("Configure");
            }

            if (filePath == null)
            {
                _notificationService.WarningNotification(
                    await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.Fields.NoRecordsFound"));
                return RedirectToAction("Configure");
            }

            _notificationService.SuccessNotification(
                await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.Fields.ExportSuccessful"));

            //var bytes = await System.IO.File.ReadAllBytesAsync(filePath);
            //return File(bytes,
            //    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            //    Path.GetFileName(filePath));

            return RedirectToAction(nameof(Configure));
        }
        #endregion

        #endregion

    }
}