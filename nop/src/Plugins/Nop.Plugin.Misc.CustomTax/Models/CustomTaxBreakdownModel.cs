using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.CustomTax.Models;

public class CustomTaxBreakdownModel
{
    public List<CustomTaxLineModel> Lines { get; set; } = new();

    public bool IsTaxApplied { get; set; }
}

public class CustomTaxLineModel
{
    public string Name { get; set; }      
    public decimal Amount { get; set; }
    public string FormattedAmount { get; set; }
}
