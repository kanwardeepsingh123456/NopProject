using Nop.Core.Domain.Orders;
using Nop.Services.Events;
using Nop.Services.Logging;

namespace Nop.Plugin.Misc.CustomTax.Consumers;

public class OrderPaidCustomTaxConsumer : IConsumer<OrderPaidEvent>
{
    private readonly ILogger _logger;

    public OrderPaidCustomTaxConsumer(ILogger logger)
    {
        _logger = logger;
    }

    public async Task HandleEventAsync(OrderPaidEvent eventMessage)
    {
        await _logger.InformationAsync(
            $"Custom Tax Plugin: Order #{eventMessage.Order.Id} paid. " +
            $"Custom tax was applied during placement.");
    }
}