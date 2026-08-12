using Nop.Core.Configuration;

namespace Nop.Plugin.Misc.CustomTax.Settings;

public class CustomTaxSettings : ISettings
{
    public bool Enabled { get; set; }
    public decimal TaxPercent { get; set; } = 10m;
    public decimal MaxTax { get; set; } = 100m;
}