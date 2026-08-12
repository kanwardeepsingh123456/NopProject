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
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var model = await _customTaxService.GetCurrentCartTaxBreakdownAsync(customer);
            return View(model);
        }
        #endregion


    }
}