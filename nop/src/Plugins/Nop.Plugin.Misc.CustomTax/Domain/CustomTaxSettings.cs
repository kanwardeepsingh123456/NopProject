using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Configuration;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.CustomTax.Domain;

public class CustomTaxSettings : ISettings
{
    public bool Enabled { get; set; }
    public decimal TaxPercent { get; set; } = 10;

    public decimal MaxTax { get; set; } = 10;
}
