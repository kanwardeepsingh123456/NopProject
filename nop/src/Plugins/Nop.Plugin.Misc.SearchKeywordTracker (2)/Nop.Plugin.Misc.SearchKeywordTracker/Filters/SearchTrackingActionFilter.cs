using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Filters;
using Nop.Core;
using Nop.Plugin.Misc.SearchKeywordTracker.Services;
using Nop.Plugin.Misc.SearchKeywordTracker.Settings;
using Nop.Services.Logging;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Filters;

/// <summary>
/// Global MVC action filter that observes every request and, when it targets the storefront
/// catalog search action, records the searched keyword and current customer.
///
/// WHY AN ACTION FILTER (and not an event consumer):
/// nopCommerce's core CatalogController.Search action does not publish any domain event
/// (there is no "CustomerSearchedEvent" / EntityInsertedEvent-style hook fired for search).
/// Search results are computed and returned directly in the controller action, so an
/// IConsumer&lt;T&gt; has nothing to subscribe to without first modifying core code.
/// An action filter, registered globally through the plugin's INopStartup, lets us observe
/// the incoming request (route + query string) and the resulting model *without* touching
/// Nop.Web at all - it is applied via services.Configure&lt;MvcOptions&gt; in this plugin's
/// own startup class, satisfying the "avoid modifying core files" requirement while still
/// running for every request to the exact action we care about.
/// A decorator/DI-replacement of ICatalogModelFactory or ProductService was considered but
/// rejected: those services already exist widely used to power (unrelated) catalog logic;
/// wrapping them would either fire on every product listing (not just search), or require
/// modifying Nop.Web's service registrations, which core plugins should not depend on.
/// </summary>
public class SearchTrackingActionFilter : IAsyncActionFilter
{
    private readonly ISearchKeywordLogService _searchKeywordLogService;
    private readonly SearchKeywordTrackerSettings _settings;
    private readonly IWorkContext _workContext;
    private readonly ILogger _logger;

    public SearchTrackingActionFilter(
        ISearchKeywordLogService searchKeywordLogService,
        SearchKeywordTrackerSettings settings,
        IWorkContext workContext,
        ILogger logger)
    {
        _searchKeywordLogService = searchKeywordLogService;
        _settings = settings;
        _workContext = workContext;
        _logger = logger;
    }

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
            await _searchKeywordLogService.InsertLogAsync(customer?.Id ?? 0, keyword);

            if (_settings.EnableLogging)
                await _logger.InformationAsync($"SearchKeywordTracker: captured keyword '{keyword}' for CustomerId {customer?.Id ?? 0}.");
        }
        catch (System.Exception ex)
        {
            // tracking must never break the storefront search experience
            await _logger.ErrorAsync("SearchKeywordTracker: failed to record search keyword.", ex);
        }
    }

    private static bool IsCatalogSearchAction(ActionExecutingContext context)
    {
        var controllerName = context.RouteData.Values["controller"]?.ToString();
        var actionName = context.RouteData.Values["action"]?.ToString();

        return string.Equals(controllerName, SearchKeywordTrackerDefaults.SearchControllerName, System.StringComparison.OrdinalIgnoreCase)
            && string.Equals(actionName, SearchKeywordTrackerDefaults.SearchActionName, System.StringComparison.OrdinalIgnoreCase);
    }

    private static string ExtractKeyword(ActionExecutingContext context)
    {
        // the core search form posts/gets the term as "q"
        if (context.ActionArguments.TryGetValue(SearchKeywordTrackerDefaults.SearchTermParameterName, out var value) && value != null)
            return value.ToString();

        if (context.HttpContext.Request.Query.TryGetValue(SearchKeywordTrackerDefaults.SearchTermParameterName, out var queryValue))
            return queryValue.ToString();

        return null;
    }
}
