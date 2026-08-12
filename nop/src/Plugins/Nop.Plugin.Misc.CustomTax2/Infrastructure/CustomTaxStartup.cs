using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Misc.CustomTax.Decorators;
using Nop.Plugin.Misc.CustomTax.Services;
using Nop.Services.Orders;

namespace Nop.Plugin.Misc.CustomTax.Infrastructure;

public class CustomTaxStartup : INopStartup
{
   // public int Order => 1000;
    public int Order => 3000; // Must run AFTER NopStartup (2000)
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Scoped context for sharing calculation results across the request
        services.AddScoped<ICustomTaxContext, CustomTaxContext>();

        // Business service
        services.AddScoped<ICustomTaxService, CustomTaxService>();

        // Decorator registration for IOrderTotalCalculationService
        var originalDescriptor = services.FirstOrDefault(
            d => d.ServiceType == typeof(IOrderTotalCalculationService));

        if (originalDescriptor is not null)
        {
            services.Remove(originalDescriptor);

            if (originalDescriptor.ImplementationType is not null)
            {
                services.Add(new ServiceDescriptor(
                    originalDescriptor.ImplementationType,
                    originalDescriptor.ImplementationType,
                    originalDescriptor.Lifetime));

                services.Add(new ServiceDescriptor(
                    typeof(IOrderTotalCalculationService),
                    sp => new CustomTaxOrderTotalDecorator(
                        (IOrderTotalCalculationService)sp.GetRequiredService(originalDescriptor.ImplementationType),
                        sp.GetRequiredService<ICustomTaxService>(),
                        sp.GetRequiredService<ICustomTaxContext>(),
                        sp.GetRequiredService<Nop.Core.IWorkContext>(),
                        sp.GetRequiredService<Nop.Services.Orders.IShoppingCartService>()),
                    ServiceLifetime.Scoped));
            }
        }
    }

    public void Configure(IApplicationBuilder application) { }
}
//using Microsoft.AspNetCore.Builder;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using Nop.Core.Infrastructure;
//using Nop.Plugin.Misc.CustomTax.Decorators;
//using Nop.Plugin.Misc.CustomTax.Services;
//using Nop.Services.Orders;

//namespace Nop.Plugin.Misc.CustomTax.Infrastructure;

//public class CustomTaxStartup : INopStartup
//{
//    public int Order => 1000; // Run after core registrations

//    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
//    {
//        // ── Scoped context for sharing calculation results ──
//        services.AddScoped<ICustomTaxContext, CustomTaxContext>();

//        // ── Business service ──
//        services.AddScoped<ICustomTaxService, CustomTaxService>();

//        // ── Decorate IOrderTotalCalculationService ──
//        var originalDescriptor = services.FirstOrDefault(
//            d => d.ServiceType == typeof(IOrderTotalCalculationService));

//        if (originalDescriptor is not null)
//        {
//            // Remove original registration
//            services.Remove(originalDescriptor);

//            // Re-register original implementation by its concrete type
//            if (originalDescriptor.ImplementationType is not null)
//            {
//                services.Add(new ServiceDescriptor(
//                    originalDescriptor.ImplementationType,
//                    originalDescriptor.ImplementationType,
//                    originalDescriptor.Lifetime));

//                // Register decorator as the default IOrderTotalCalculationService
//                services.Add(new ServiceDescriptor(
//                    typeof(IOrderTotalCalculationService),
//                    sp => new CustomTaxOrderTotalDecorator(
//                        (IOrderTotalCalculationService)sp.GetRequiredService(originalDescriptor.ImplementationType),
//                        sp.GetRequiredService<ICustomTaxService>(),
//                        sp.GetRequiredService<ICustomTaxContext>(),
//                        sp.GetRequiredService<Nop.Core.IWorkContext>(),
//                        sp.GetRequiredService<Nop.Services.Orders.IShoppingCartService>()),
//                    ServiceLifetime.Scoped));
//            }
//            else if (originalDescriptor.ImplementationFactory is not null)
//            {
//                // Handle factory-based registration
//                services.Add(new ServiceDescriptor(
//                    typeof(IOrderTotalCalculationService),
//                    sp =>
//                    {
//                        var original = (IOrderTotalCalculationService)originalDescriptor.ImplementationFactory(sp);
//                        return new CustomTaxOrderTotalDecorator(
//                            original,
//                            sp.GetRequiredService<ICustomTaxService>(),
//                            sp.GetRequiredService<ICustomTaxContext>(),
//                            sp.GetRequiredService<Nop.Core.IWorkContext>(),
//                            sp.GetRequiredService<Nop.Services.Orders.IShoppingCartService>());
//                    },
//                    ServiceLifetime.Scoped));
//            }
//        }
//    }

//    public void Configure(IApplicationBuilder application)
//    {
//        // No middleware needed
//    }
//}