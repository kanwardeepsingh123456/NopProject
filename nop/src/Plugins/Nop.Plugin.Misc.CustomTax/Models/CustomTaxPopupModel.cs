namespace Nop.Plugin.Misc.CustomTax.Models;

public class CustomTaxPopupModel
{
    public decimal Amount { get; set; }
    public bool IsApplied { get; set; }
    public string FormattedAmount { get; set; } = string.Empty;
}