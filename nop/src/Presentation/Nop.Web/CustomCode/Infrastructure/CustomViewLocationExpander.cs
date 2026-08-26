using Microsoft.AspNetCore.Mvc.Razor;

namespace Nop.Web.CustomCode.Infrastructure
{
    /// <summary>
    /// The default Razor view engine only searches "/Views/{1}/{0}.cshtml"
    /// and "/Views/Shared/{0}.cshtml". Because our views physically live
    /// under "/CustomCode/Views/..." (kept isolated from the core /Views
    /// tree on purpose), we extend the search locations here instead of
    /// moving files into - or editing anything inside - the core /Views
    /// folder.
    /// </summary>
    public class CustomViewLocationExpander : IViewLocationExpander
    {

        public void PopulateValues(ViewLocationExpanderContext context)
        {
            // no-op: no cache-key values needed
        }

        public IEnumerable<string> ExpandViewLocations(
            ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
        {
            var customLocations = new[]
            {
                "/CustomCode/Views/{1}/{0}.cshtml",
                "/CustomCode/Views/Shared/{0}.cshtml"
            };

            // Custom locations first so they take precedence if a name ever collides.
            return customLocations.Concat(viewLocations);
        }
    }
}
