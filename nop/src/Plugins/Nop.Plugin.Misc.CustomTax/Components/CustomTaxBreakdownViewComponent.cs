using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.Misc.CustomTax.Models;
using Nop.Plugin.Misc.CustomTax.Services;
using Nop.Services.Orders;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.Misc.CustomTax.Components
{
    public class CustomTaxBreakdownViewComponent : NopViewComponent
    {
        #region Fields
        
        private readonly ICustomTaxService _customTaxService;
        private readonly IWorkContext _workContext;
        private readonly IShoppingCartService _shoppingCartService;

        #endregion

        #region Ctor
        
        public CustomTaxBreakdownViewComponent(
            ICustomTaxService customTaxService,
            IWorkContext workContext,
            IShoppingCartService shoppingCartService)
        {
            _customTaxService = customTaxService;
            _workContext = workContext;
            _shoppingCartService = shoppingCartService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Renders the Custom Tax ViewComponent for the current customer.
        ///
        /// This method:
        /// <list type="number">
        /// <item>Retrieves the currently logged-in customer from the work context.</item>
        /// <item>Fetches the custom tax breakdown for the customer's current shopping cart.</item>
        /// <item>Returns the corresponding view with the calculated tax model.</item>
        /// </list>
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains an
        /// <see cref="IViewComponentResult"/> used to render the Custom Tax component in the UI.
        /// </returns>

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            var model = await _customTaxService.GetCurrentCartTaxBreakdownAsync(customer);

            return View(model);
        }

        #endregion
    }
}