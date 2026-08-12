using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.Widgets.LimitedEditionOffer.Infrastructure
{
    public class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.Widgets.LimitedEditionOffer.Configure",
                pattern: "Admin/LimitedEditionOffer/Configure",
                defaults: new { controller = "LimitedEditionOffer", action = "Configure", area = "Admin" });
        }

        public int Priority => 0;
    }
}
