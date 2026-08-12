using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Razor;

namespace Nop.Plugin.Misc.CustomTax.Infrastructure
{
    /// <summary>
    /// Provides custom Razor view locations for the Custom Tax plugin.
    /// This view location expander enables the plugin to override or supply
    /// Razor views without modifying the nopCommerce core application.
    /// </summary>
    public class CustomTaxViewLocationExpander : IViewLocationExpander
    { 
        /// <summary>
        /// Populates values used as part of the Razor view location cache key.
        /// This ensures that the custom plugin view locations are considered
        /// when resolving and caching views.
        /// </summary>
        /// <param name="context">The context containing view location information.</param>

        public void PopulateValues(ViewLocationExpanderContext context)
        {
            context.Values["CustomTaxPlugin"] = "1";
        }

        /// <summary>
        /// Adds the Custom Tax plugin's view locations to the Razor view search paths.
        /// The plugin locations are searched before the default nopCommerce locations,
        /// allowing the plugin to override existing views or provide new ones.
        /// </summary>
        /// <param name="context">The context used during view location expansion.</param>
        /// <param name="viewLocations">The default collection of Razor view search locations.</param>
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


