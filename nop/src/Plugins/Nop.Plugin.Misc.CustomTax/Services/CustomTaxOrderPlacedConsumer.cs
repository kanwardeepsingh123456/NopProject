using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Misc.CustomTax.Domain;
using Nop.Services.Events;
using Nop.Services.Orders;
using Nop.Services.Common;

namespace Nop.Plugin.Misc.CustomTax.Services
{
    /// <summary>
    /// Consumer that persists custom tax calculated during request into order columns
    /// </summary>
    public class CustomTaxOrderPlacedConsumer : IConsumer<OrderPlacedEvent>
    {
        #region Fields

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IOrderService _orderService;

        #endregion

        #region Ctor

        public CustomTaxOrderPlacedConsumer(IHttpContextAccessor httpContextAccessor, IOrderService orderService)
        {
            _httpContextAccessor = httpContextAccessor;
            _orderService = orderService;
        }

        #endregion

        #region Methods
               
        public Task HandleEventAsync(OrderPlacedEvent eventMessage)
        {
            try
            {
                if (eventMessage?.Order == null)
                    return Task.CompletedTask;

                var httpContext = _httpContextAccessor?.HttpContext;
                if (httpContext == null)
                    return Task.CompletedTask;

                if (!httpContext.Items.ContainsKey("nop.CustomTax"))
                    return Task.CompletedTask;

                if (!(httpContext.Items["nop.CustomTax"] is decimal customTax))
                    return Task.CompletedTask;

                var rate = 0m;
                if (httpContext.Items.ContainsKey("nop.CustomTax.Rate") && httpContext.Items["nop.CustomTax.Rate"] is decimal rateVal)
                    rate = rateVal;

                // persist values on Order entity (columns added via migration)
                var order = eventMessage.Order;

                try
                {
                    // Use reflection to set properties if they exist
                    var amountProp = order.GetType().GetProperty("CustomTaxAmount");
                    var rateProp = order.GetType().GetProperty("CustomTaxRate");

                    if (amountProp != null && amountProp.CanWrite)
                        amountProp.SetValue(order, customTax);

                    if (rateProp != null && rateProp.CanWrite)
                        rateProp.SetValue(order, rate);

                    // update order in DB
                    _orderService.UpdateOrderAsync(order).GetAwaiter().GetResult();
                }
                catch
                {
                    // swallow errors to not break order placement
                }
            }
            catch
            {
                // never break order placement
            }

            return Task.CompletedTask;
        }

        #endregion
    }
}


