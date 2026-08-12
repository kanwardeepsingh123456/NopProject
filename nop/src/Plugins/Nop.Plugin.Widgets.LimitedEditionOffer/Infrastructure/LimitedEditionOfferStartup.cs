using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Widgets.LimitedEditionOffer.Services;

namespace Nop.Plugin.Widgets.LimitedEditionOffer.Infrastructure
{
    /// <summary>
    /// Discovered and invoked automatically by nopCommerce's engine at startup
    /// (INopStartup implementations are picked up via assembly scanning across
    /// core + all installed plugins) - no manual wiring in Program.cs required.
    /// Note: LimitedEditionOfferSettings does NOT need to be registered here;
    /// nopCommerce auto-registers every ISettings-derived type.
    /// </summary>
    public class LimitedEditionOfferStartup : INopStartup
    {
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ILimitedEditionOfferService, LimitedEditionOfferService>();
        }

        public void Configure(IApplicationBuilder application)
        {
        }

        // Run after core registrations but with no special ordering requirement
        // relative to other plugins.
        public int Order => 3000;
    }
}
