using Microsoft.AspNetCore.Mvc.Razor;

namespace Nop.Plugin.Misc.CustomTax.Infrastructure;

public class CustomTaxViewLocationExpander : IViewLocationExpander
{
    public void PopulateValues(ViewLocationExpanderContext context)
    {
    }

    public IEnumerable<string> ExpandViewLocations(
        ViewLocationExpanderContext context,
        IEnumerable<string> viewLocations)
    {
        var locations = new[]
        {
            "/Plugins/Nop.Plugin.Misc.CustomTax/Views/{1}/{0}.cshtml",
            "/Plugins/Nop.Plugin.Misc.CustomTax/Views/Shared/{0}.cshtml"
        };

        return locations.Concat(viewLocations);
    }
}