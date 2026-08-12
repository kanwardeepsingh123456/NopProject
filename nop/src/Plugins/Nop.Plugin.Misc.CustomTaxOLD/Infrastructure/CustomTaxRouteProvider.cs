using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.Misc.CustomTax.Infrastructure;

public class CustomTaxRouteProvider : IRouteProvider
{
    public int Priority => 0;

    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        endpointRouteBuilder.MapControllerRoute(
            name: "Plugin.Misc.CustomTax.Configure",
            pattern: "Admin/CustomTax/Configure",
            defaults: new { controller = "CustomTaxConfiguration", action = "Configure" });

        //endpointRouteBuilder.MapControllerRoute(
        //    name: "Plugin.Misc.CustomTax.GetAmount",
        //    pattern: "CustomTax/GetCustomTaxAmount",
        //    defaults: new { controller = "CustomTaxPopup", action = "GetCustomTaxAmount" });
    }
}
