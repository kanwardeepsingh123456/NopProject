using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Razor;

namespace Nop.Plugin.Misc.CustomTax.Infrastructure
{
    /// <summary>
    /// Expands the Razor view search locations to include views from the
    /// Custom Tax plugin, allowing plugin views to override the default
    /// nopCommerce views without modifying the core application.
    /// </summary>
    public class CustomTaxViewLocationExpander : IViewLocationExpander
    {
     /// <summary>
     /// Populates values used to generate the view location cache key.
     /// This ensures that the custom view locations are considered during
     /// view lookup and cached appropriately.
     /// </summary>
     /// <param name="context">The view location expander context.</param>

        public void PopulateValues(ViewLocationExpanderContext context)
        {
            context.Values["CustomTaxPlugin"] = "1";
        }

        /// <summary>
        /// Adds the Custom Tax plugin's view locations to the Razor view search paths.
        /// The plugin locations are searched before the default nopCommerce locations,
        /// allowing plugin views to override the corresponding application views.
        /// </summary>
        /// <param name="context">The view location expander context.</param>
        /// <param name="viewLocations">The default collection of view search locations.</param>
        /// <returns>
        /// A collection of view locations that includes the plugin-specific paths
        /// followed by the default view locations.
        /// </returns>
        
        public IEnumerable<string> ExpandViewLocations(
                  ViewLocationExpanderContext context,
                  IEnumerable<string> viewLocations)
        {
            var pluginViewLocations = new[]
            {
        "~/Plugins/Misc.CustomTax/Views/{1}/{0}.cshtml",
        "~/Plugins/Misc.CustomTax/Views/Shared/{0}.cshtml",
        "~/Plugins/Misc.CustomTax/Views/Shared/Components/{1}/{0}.cshtml"
            };

            return pluginViewLocations.Concat(viewLocations);
        }
    }
}