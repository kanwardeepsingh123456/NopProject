using Microsoft.AspNetCore.Mvc.Filters;
using Nop.Web.Framework.UI;

namespace Nop.Web.CustomCode.Infrastructure
{
    /// <summary>
    /// Registered globally in CustomCodeStartup - MVC resolves it via DI
    /// automatically, no ServiceCollection registration beyond that needed.
    /// </summary>
    public class CheckoutPageAssetsFilter : IActionFilter
    {
        #region Fields
        private readonly INopHtmlHelper _nopHtmlHelper;
        #endregion

        #region Ctor
        public CheckoutPageAssetsFilter(INopHtmlHelper nopHtmlHelper)
        {
            _nopHtmlHelper = nopHtmlHelper;
        }
        #endregion

        #region Methods
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var controllerName = context.RouteData.Values["controller"]?.ToString();
            if (!string.Equals(controllerName, "Checkout", StringComparison.OrdinalIgnoreCase))
                return;

            _nopHtmlHelper.AppendCssFileParts("~/CustomCode/css/customcheckout.css");
            _nopHtmlHelper.AppendScriptParts(ResourceLocation.Footer, "~/CustomCode/js/customcheckout.js");
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {            
        }
        #endregion

    }
}
