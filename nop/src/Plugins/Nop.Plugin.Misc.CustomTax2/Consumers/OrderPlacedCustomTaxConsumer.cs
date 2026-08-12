using Nop.Core.Domain.Orders;
using Nop.Plugin.Misc.CustomTax.Services;
using Nop.Services.Common;
using Nop.Services.Events;

namespace Nop.Plugin.Misc.CustomTax.Consumers;

public class OrderPlacedCustomTaxConsumer : IConsumer<OrderPlacedEvent>
{
    private readonly IGenericAttributeService _genericAttributeService;
    private readonly ICustomTaxContext _customTaxContext;

    public OrderPlacedCustomTaxConsumer(
        IGenericAttributeService genericAttributeService,
        ICustomTaxContext customTaxContext)
    {
        _genericAttributeService = genericAttributeService;
        _customTaxContext = customTaxContext;
    }

    public async Task HandleEventAsync(OrderPlacedEvent eventMessage)
    {
        var result = _customTaxContext.CurrentResult;

        if (result is null || !result.IsTaxApplied)
            return;

        var order = eventMessage.Order;

        await _genericAttributeService.SaveAttributeAsync(
            order, "CustomTax.Amount", result.CustomTaxAmount);

        await _genericAttributeService.SaveAttributeAsync(
            order, "CustomTax.Percent", result.AppliedTaxPercent);

        await _genericAttributeService.SaveAttributeAsync(
            order, "CustomTax.MaxTax", result.MaxTax);

        await _genericAttributeService.SaveAttributeAsync(
            order, "CustomTax.ProductPrice", result.ProductPrice);
    }
}