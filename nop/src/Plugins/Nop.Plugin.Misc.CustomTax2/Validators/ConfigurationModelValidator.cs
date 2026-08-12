using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using Nop.Plugin.Misc.CustomTax.Areas.Admin.Models;
using Nop.Services.Localization;
using Nop.Web.Framework.Validators;

namespace Nop.Plugin.Misc.CustomTax.Validators;

public class ConfigurationModelValidator : BaseNopValidator<ConfigurationModel>
{
    public ConfigurationModelValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.TaxPercent)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(100)
            .WithMessageAwait(localizationService.GetResourceAsync(
                "Plugins.Misc.CustomTax.Fields.TaxPercent.Range"));

        RuleFor(x => x.MaxTax)
            .GreaterThanOrEqualTo(0)
            .WithMessageAwait(localizationService.GetResourceAsync(
                "Plugins.Misc.CustomTax.Fields.MaxTax.Range"));
    }
}
