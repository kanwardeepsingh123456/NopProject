using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Misc.CustomTax.Models;
using Nop.Plugin.Misc.CustomTax.Services;
using Nop.Services.Catalog;
using Nop.Services.Customers;
using Nop.Services.Orders;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.CustomTax.Controllers;

[AutoValidateAntiforgeryToken]
public class CustomTaxPopupController : BasePluginController
{
    private readonly ICustomTaxService _customTaxService;
    private readonly IWorkContext _workContext;
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IPriceFormatter _priceFormatter;
    private readonly IStoreContext _storeContext;

    public CustomTaxPopupController(
        ICustomTaxService customTaxService,
        IWorkContext workContext,
        IShoppingCartService shoppingCartService,
        IPriceFormatter priceFormatter,
        IStoreContext  storeContext)
    {
        _customTaxService = customTaxService;
        _workContext = workContext;
        _shoppingCartService = shoppingCartService;
        _priceFormatter = priceFormatter;
        _storeContext= storeContext;
    }

    [HttpPost]
    public async Task<IActionResult> GetCustomTaxAmount()
    {
        var customer = await _workContext.GetCurrentCustomerAsync();
        var storeId = await _storeContext.GetCurrentStoreAsync();

        var cart = await _shoppingCartService.GetShoppingCartAsync(
            customer, ShoppingCartType.ShoppingCart, storeId.Id);

        var result = await _customTaxService.CalculateCustomTaxAsync(customer, cart);

        var model = new CustomTaxPopupModel
        {
            Amount = result.CustomTaxAmount,
            IsApplied = result.IsTaxApplied,
            FormattedAmount = await _priceFormatter.FormatPriceAsync(result.CustomTaxAmount)
        };

        return Json(model);
    }
}