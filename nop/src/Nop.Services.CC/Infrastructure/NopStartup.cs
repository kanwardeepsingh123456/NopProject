using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;

namespace Nop.Services.CC.Infrastructure;

public class NopStartup : INopStartup
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        //services.AddScoped<ILoyaltyPointService, LoyaltyPointService>();
        // register more CC services here
    }

    public void Configure(IApplicationBuilder application)
    {
        // no middleware needed at this layer
    }

    // Run AFTER core nopCommerce services (which register around order 1000-3000)
    // but BEFORE Nop.Web.CC's startup so services exist when controllers resolve them.
    public int Order => 3100;
}