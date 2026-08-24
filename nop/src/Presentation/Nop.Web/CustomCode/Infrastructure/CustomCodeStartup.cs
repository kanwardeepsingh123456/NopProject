using Microsoft.AspNetCore.Mvc.Razor;
using Nop.Core.Infrastructure;
using Nop.Web.CustomCode.Factories;

namespace Nop.Web.CustomCode.Infrastructure
{
    /// <summary>
    /// nopCommerce's engine reflects over the assembly at startup and calls
    /// every INopStartup it finds, ordered by <see cref="Order"/> - the same
    /// pattern the core uses for its own configuration classes. Nothing in
    /// Program.cs/Startup.cs needs to change for this to run.
    /// </summary>
    public class CustomCodeStartup : INopStartup
    {
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<RazorViewEngineOptions>(options =>
            {
                options.ViewLocationExpanders.Add(new CustomViewLocationExpander());
            });

            services.AddScoped<ICustomCartModelFactory, CustomCartModelFactory>();
            services.AddScoped<Nop.Web.CustomCode.Factories.ICustomCheckoutModelFactory, Nop.Web.CustomCode.Factories.CustomCheckoutModelFactory>();
        }

        public void Configure(IApplicationBuilder application)
        {
            // no middleware changes required
        }

        // Run after core registrations (core Nop startup classes commonly use
        // order values < 3000) so our DI overrides/additions apply cleanly.
        public int Order => 3500;
    }
}
