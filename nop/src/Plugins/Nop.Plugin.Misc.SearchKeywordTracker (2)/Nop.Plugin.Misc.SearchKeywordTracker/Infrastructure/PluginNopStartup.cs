using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Misc.SearchKeywordTracker.Filters;
using Nop.Plugin.Misc.SearchKeywordTracker.Services;
using Nop.Plugin.Misc.SearchKeywordTracker.Services.Reports;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Infrastructure;

/// <summary>
/// Registers the plugin's global MVC action filter with the application's MVC pipeline.
/// This is the standard, non-invasive nopCommerce mechanism for plugins that need to hook
/// into existing core controller actions without editing Nop.Web source files.
/// </summary>
public class PluginNopStartup : INopStartup
{
    /// <summary>
    /// Runs after core MVC registration (default core Order is around 1000-2000),
    /// so a high order value here is safe and simply appends our filter to the pipeline.
    /// </summary>
    public int Order => 3000;

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register plugin services
        services.AddScoped<ISearchKeywordLogService, SearchKeywordLogService>();
        services.AddScoped<ISearchKeywordReportService, SearchKeywordReportService>();

        //services.Configure<MvcOptions>(options =>
        //{
        //    options.Filters.Add<SearchTrackingActionFilter>();
        //});

        services.Configure<MvcOptions>(options =>
        {
            options.Conventions.Add(new CatalogSearchActionFilterConvention());
        });
    }

    public void Configure(IApplicationBuilder application)
    {
        // no middleware pipeline changes required
    }
}
