using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.CustomTax.Areas.Admin.Models;

/// <summary>
/// Represents configuration settings for the Custom Tax plugin.
/// Used in the admin panel to enable/disable the plugin and set tax percentage.
/// </summary>

public record ConfigurationModel : BaseNopModel
{
    public int ActiveStoreScopeConfiguration { get; set; }

    [NopResourceDisplayName("Plugins.Tax.CustomTax.Fields.Enabled")]
    public bool Enabled { get; set; }
    public bool Enabled_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Tax.CustomTax.Fields.TaxPercent")]
    public decimal TaxPercent { get; set; }
    public bool TaxPercent_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Tax.CustomTax.Fields.MaxTax")]
    public decimal MaxTax { get; set; }
    public bool MaxTax_OverrideForStore { get; set; }
}