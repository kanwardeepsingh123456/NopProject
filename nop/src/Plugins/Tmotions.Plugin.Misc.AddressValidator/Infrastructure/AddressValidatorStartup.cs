using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Services.Common; 
using Tmotions.Plugin.Misc.AddressValidator.Services;

namespace Tmotions.Plugin.Misc.AddressValidator.Infrastructure
{
    /// <summary>
    /// All service registration for the plugin   
    /// </summary>
    public class AddressValidatorStartup : INopStartup
    {
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpContextAccessor();

            services.AddHttpClient<IGeoapifyGeocodingClient, GeoapifyGeocodingClient>(client =>
            {
                client.BaseAddress = new Uri("https://api.geoapify.com/");
            });

            services.AddScoped<IAddressValidationCacheService, AddressValidationCacheService>();
            services.AddScoped<IAddressValidationLogger, AddressValidationLogger>();
            services.AddScoped<IAddressValidationService, AddressValidationService>();

            services.AddScoped<IAddressService, ValidatingAddressService>();

            services.Configure<MvcOptions>(options =>
            {
                options.Filters.Add<AddressValidationExceptionFilter>();
            });
        }

        public void Configure(IApplicationBuilder application)
        {
            // No middleware required
        }

        /// <summary>
        /// Must run after nopCommerce's own core startup (which registers the default
        /// IAddressService) so our override above actually wins. Confirm this value is high
        /// enough relative to your other installed plugins/customizations.
        /// </summary>
        public int Order => 3000;
    }
}
