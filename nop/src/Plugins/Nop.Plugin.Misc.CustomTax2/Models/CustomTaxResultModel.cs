using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.CustomTax.Models;

public class CustomTaxResultModel
{
    public decimal CustomTaxAmount { get; set; }
    public decimal TaxPercent { get; set; }
    public decimal AppliedTaxPercent { get; set; }
    public decimal MaxTax { get; set; }
    public decimal ProductPrice { get; set; }
    public bool IsTaxApplied { get; set; }
    public string FormattedAmount { get; set; } = string.Empty;
}
