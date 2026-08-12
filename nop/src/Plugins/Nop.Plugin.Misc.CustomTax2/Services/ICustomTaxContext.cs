using Nop.Plugin.Misc.CustomTax.Models; 

namespace Nop.Plugin.Misc.CustomTax.Services;

/// <summary>
/// Scoped per-request store for the calculated custom tax result.
/// Allows the decorator and view components to share data without re-computation.
/// </summary>
public interface ICustomTaxContext
{
    CustomTaxResultModel CurrentResult { get; set; }
}
