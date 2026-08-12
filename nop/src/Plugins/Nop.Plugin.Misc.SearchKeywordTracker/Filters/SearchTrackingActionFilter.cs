using Microsoft.AspNetCore.Mvc.Filters;
using Nop.Core;
using Nop.Plugin.Misc.SearchKeywordTracker.Services.Reports;
using Nop.Services.Localization;
using Nop.Services.Logging;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Filters;

/// <summary>
/// Global MVC action filter that observes every request
/// catalog search action, records the searched keyword and current customer.
/// </summary>
public class SearchTrackingActionFilter : IAsyncActionFilter
{
    #region Fields

    private readonly ISearchKeywordReportService _searchKeywordReportService;
    private readonly SearchKeywordTrackerSettings _settings;
    private readonly IWorkContext _workContext;
    private readonly ILogger _logger;
    private readonly ILocalizationService _localizationService;

    #endregion

    #region Ctor
    public SearchTrackingActionFilter(
        ISearchKeywordReportService searchKeywordReportService,
        SearchKeywordTrackerSettings settings,
        IWorkContext workContext,
        ILogger logger,
        ILocalizationService localizationService)
    {
        _searchKeywordReportService = searchKeywordReportService;
        _settings = settings;
        _workContext = workContext;
        _logger = logger;
        _localizationService = localizationService;
    }
    #endregion

    #region Methods    

    /// <summary>
    /// Executes the action filter logic after the target action has completed.
    /// Captures catalog search keywords from successful search requests and stores
    /// them for reporting purposes without affecting the storefront search experience.
    /// </summary>
    /// <param name="context">The context for the action being executed.</param>
    /// <param name="next">The delegate used to execute the next action filter or action.</param>
    /// <returns>A task that represents the asynchronous filter execution.</returns>
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // let the actual search action run first - we only want to record keywords for
        // requests that successfully reach/execute the search action; the core behavior
        // must never be delayed or altered by this filter
        var executedContext = await next();

        if (!_settings.Enabled)
            return;

        if (!IsCatalogSearchAction(context))
            return;

        var keyword = ExtractKeyword(context);
        if (string.IsNullOrWhiteSpace(keyword))
            return;

        try
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            await _searchKeywordReportService.InsertLogAsync(customer?.Id ?? 0, keyword);

            if (_settings.EnableLogging)
            {
                var message = string.Format(
                 await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.Log.CapturedKeyword"),
                 keyword,
                 customer?.Id ?? 0);

                await _logger.InformationAsync(message);
            }
               
        }
        catch (System.Exception ex)
        {
            // tracking must never break the storefront search experience
            var message = await _localizationService.GetResourceAsync(
                            "Plugins.Misc.SearchKeywordTracker.Log.FailedToRecordSearchKeyword");

            await _logger.ErrorAsync(message, ex);
        }
    }

    /// <summary>
    /// Determines whether the current action execution context represents
    /// the catalog search action that should be tracked.
    /// </summary>
    /// <param name="context">The action execution context containing route information.</param>
    /// <returns>
    /// <c>true</c> if the current controller and action match the configured
    /// catalog search action; otherwise, <c>false</c>.
    /// </returns>
    private static bool IsCatalogSearchAction(ActionExecutingContext context)
    {
        var controllerName = context.RouteData.Values["controller"]?.ToString();
        var actionName = context.RouteData.Values["action"]?.ToString();

        return string.Equals(controllerName, SearchKeywordTrackerDefaults.SearchControllerName, System.StringComparison.OrdinalIgnoreCase)
            && string.Equals(actionName, SearchKeywordTrackerDefaults.SearchActionName, System.StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Extracts the search keyword from the current search request.
    /// Attempts to retrieve the keyword first from action arguments and then
    /// from the request query string using the configured search term parameter name.
    /// </summary>
    /// <param name="context">The action execution context containing request and action data.</param>
    /// <returns>
    /// The extracted search keyword if available; otherwise, <c>null</c>.
    /// </returns>
    private static string ExtractKeyword(ActionExecutingContext context)
    {
        // the core search form posts/gets the term as "q"
        if (context.ActionArguments.TryGetValue(SearchKeywordTrackerDefaults.SearchTermParameterName, out var value) && value != null)
            return value.ToString();

        if (context.HttpContext.Request.Query.TryGetValue(SearchKeywordTrackerDefaults.SearchTermParameterName, out var queryValue))
            return queryValue.ToString();

        return null;
    }

    #endregion
}
