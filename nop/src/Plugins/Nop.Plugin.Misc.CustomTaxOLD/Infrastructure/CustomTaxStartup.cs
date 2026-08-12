using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Misc.CustomTax.Decorators;
using Nop.Plugin.Misc.CustomTax.Services;
using Nop.Services.Orders;

namespace Nop.Plugin.Misc.CustomTax.Infrastructure;

public class CustomTaxStartup : INopStartup
{
    public int Order => 3000;

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        //services.AddScoped<ICustomTaxContext, CustomTaxContext>();
        services.AddScoped<ICustomTaxService, CustomTaxService>();

    

        //var originalDescriptor = services.FirstOrDefault(
        //    d => d.ServiceType == typeof(IOrderTotalCalculationService));

        //if (originalDescriptor is not null)
        //{
        //    services.Remove(originalDescriptor);

        //    if (originalDescriptor.ImplementationType is not null)
        //    {
        //        services.Add(new ServiceDescriptor(
        //            originalDescriptor.ImplementationType,
        //            originalDescriptor.ImplementationType,
        //            originalDescriptor.Lifetime));

        //        services.Add(new ServiceDescriptor(
        //            typeof(IOrderTotalCalculationService),
        //            sp => new CustomTaxOrderTotalDecorator(
        //                (IOrderTotalCalculationService)sp.GetRequiredService(originalDescriptor.ImplementationType),
        //                sp.GetRequiredService<ICustomTaxService>(),
        //                sp.GetRequiredService<ICustomTaxContext>(),
        //                sp.GetRequiredService<Nop.Core.IWorkContext>(),
        //                sp.GetRequiredService<Nop.Services.Orders.IShoppingCartService>()),
        //            ServiceLifetime.Scoped));
        //    }
        //}



        services.Configure<RazorViewEngineOptions>(options =>
        {
            options.ViewLocationExpanders.Add(new CustomTaxViewLocationExpander());
        });
    }

   
    public void Configure(IApplicationBuilder application) { }
}
//}