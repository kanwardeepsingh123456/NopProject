using Nop.Plugin.Misc.CustomTax.Models; 

namespace Nop.Plugin.Misc.CustomTax.Services;

public class CustomTaxContext : ICustomTaxContext
{
    public CustomTaxResultModel CurrentResult { get; set; } = new();
}