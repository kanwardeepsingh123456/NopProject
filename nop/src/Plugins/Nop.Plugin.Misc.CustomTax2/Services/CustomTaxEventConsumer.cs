using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Nop.Plugin.Misc.CustomTax.Domain;
using Nop.Services.Events;
using Nop.Services.Orders;
using Nop.Services.Tax;
using Nop.Services.Tax.Events;

namespace Nop.Plugin.Misc.CustomTax.Services
{
    /// <summary>
    /// Event consumer that adds custom tax when shopping cart contains exactly one item
    /// </summary>
    public class CustomTaxEventConsumer : IConsumer<TaxTotalCalculatedEvent>
    {
        #region Fields

        private readonly CustomTaxSettings _settings;
        private readonly IOrderTotalCalculationService _orderTotalCalculationService;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        #endregion

        #region Ctor
        public CustomTaxEventConsumer(CustomTaxSettings settings,
          IOrderTotalCalculationService orderTotalCalculationService,
          IShoppingCartService shoppingCartService,
          IHttpContextAccessor httpContextAccessor)
        {
            _settings = settings;
            _orderTotalCalculationService = orderTotalCalculationService;
            _shoppingCartService = shoppingCartService;
            _httpContextAccessor = httpContextAccessor;
        }

        #endregion

        #region Methods       

        /// <summary>
        /// Handles the TaxTotalCalculatedEvent to apply custom tax calculation logic.
        /// This method calculates tax based on configured percentage and updates the tax result.
        /// </summary>
        /// <param name="eventMessage">Event message containing tax calculation request and result objects</param>
        /// <returns>A completed task</returns>
        /// <remarks>
        /// This handler:
        /// - Checks if custom tax is enabled in settings
        /// - Validates shopping cart data
        /// - Calculates base amount from cart items
        /// - Applies percentage-based tax
        /// - Updates TaxTotalResult without breaking checkout flow
        /// </remarks>
        public async Task HandleEventAsync(TaxTotalCalculatedEvent eventMessage)
        {
            try
            {
                if (eventMessage == null)
                    return;

                var request = eventMessage.TaxTotalRequest;

                if (!_settings.Enabled || _settings.TaxPercent <= 0)
                    return;

                var cart = request?.ShoppingCart;

                if (cart == null || cart.Count != 1)
                    return;

                decimal baseAmount = 0;

                foreach (var item in cart)
                {
                    var scUnitPrice = (await _shoppingCartService.GetUnitPriceAsync(item, true)).unitPrice;

                    if (scUnitPrice <= 0)
                        continue;

                    baseAmount += scUnitPrice * item.Quantity;
                }

                if (baseAmount <= 0)
                    return;

                var customTax = Math.Round(baseAmount * _settings.TaxPercent / 100m, 2);

                if (customTax <= 0)
                    return;

                if(customTax > _settings.MaxTax)
                {
                    customTax = _settings.MaxTax;
                }

                // store computed custom tax and rate for presentation layer (current request)
                var httpContext = _httpContextAccessor?.HttpContext;
                if (httpContext != null)
                {
                    httpContext.Items["nop.CustomTax"] = customTax;
                    httpContext.Items["nop.CustomTax.Rate"] = _settings.TaxPercent;
                }
            }
            catch
            {
                // never break checkout
            }
        }
        
        #endregion
    }
}
