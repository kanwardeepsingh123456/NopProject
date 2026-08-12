using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Core.Http;
using Nop.Plugin.Misc.CustomTax.Models;
using Nop.Plugin.Misc.CustomTax.Services;
using Nop.Plugin.Misc.CustomTax.Settings;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Orders;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.Misc.CustomTax.Components;

public class CheckoutPopupScriptViewComponent : NopViewComponent
{
    #region Fields
    private readonly ICustomTaxContext _customTaxContext;
    private readonly ISettingService _settingService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    protected readonly IWorkContext _workContext;
    protected readonly IStoreContext _storeContext;
    protected readonly IShoppingCartService _shoppingCartService;
    protected readonly ICustomTaxService _customTaxService;
    protected readonly IPriceFormatter _priceFormatter;
    #endregion

    #region Ctor
    public CheckoutPopupScriptViewComponent(
       ICustomTaxContext customTaxContext,
       ISettingService settingService,
       IHttpContextAccessor httpContextAccessor,
       IWorkContext workContext,
       IStoreContext storeContext,
       IShoppingCartService shoppingCartService,
       ICustomTaxService customTaxService,
       IPriceFormatter priceFormatter)
    {
        _customTaxContext = customTaxContext;
        _settingService = settingService;
        _httpContextAccessor = httpContextAccessor;
        _workContext = workContext;
        _storeContext = storeContext;
        _shoppingCartService = shoppingCartService;
        _customTaxService = customTaxService;
        _priceFormatter = priceFormatter;
    }
    #endregion

    #region Methods

    /// <summary>
    /// Renders custom tax UI elements (popup/script or totals extension) in allowed widget zones during checkout/cart flow.
    /// Calculates custom tax if not already available in the current request context and injects the result into the view.
    /// </summary>
    /// <param name="widgetZone">The widget zone where this component is being rendered (e.g., order summary, checkout confirmation).</param>
    /// <param name="additionalData">Optional additional data passed by the widget zone (not used in current implementation).</param>
    /// <returns>
    /// A view containing custom tax popup/script model when applicable; otherwise an empty content result.
    /// </returns>
    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
    {
        var settings = await _settingService.LoadSettingAsync<CustomTaxSettings>();
        if (!settings.Enabled)
            return Content(string.Empty);

        // Only run for checkout/cart related widget zones
        var allowedZones = new[]
        {
            PublicWidgetZones.OrderSummaryTotals,
            PublicWidgetZones.CheckoutConfirmTop,
            PublicWidgetZones.BodyEndHtmlTagBefore
        };

        if (!allowedZones.Contains(widgetZone))
            return Content(string.Empty);

        var taxResult = _customTaxContext.CurrentResult;

        if (taxResult == null || !taxResult.IsTaxApplied)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            var cart = await _shoppingCartService.GetShoppingCartAsync(
                customer,
                ShoppingCartType.ShoppingCart,
                store.Id);

            taxResult = await _customTaxService.CalculateCustomTaxAsync(customer, cart);

            _customTaxContext.CurrentResult = taxResult;
        }

        if (!taxResult.IsTaxApplied || taxResult.CustomTaxAmount <= 0)
            return Content(string.Empty);

        var model = new CustomTaxPopupModel
        {
            IsApplied = true,
            Amount = taxResult.CustomTaxAmount,
            FormattedAmount = await _priceFormatter.FormatPriceAsync(
                taxResult.CustomTaxAmount, true, false)
        };

        return View("~/Plugins/Misc.CustomTax/Views/Components/CheckoutPopupScript/Default.cshtml", model);
    }
    #endregion

}
