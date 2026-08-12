using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Nop.Plugin.Misc.SearchKeywordTracker.Filters;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Infrastructure;

/// <summary>
/// Adds SearchTrackingActionFilter to the Catalog.Search action model only.
/// Runs once at startup when the application model is built — no per-request cost.
/// </summary>
public class CatalogSearchActionFilterConvention : IActionModelConvention
{
    public void Apply(ActionModel action)
    {
        var controllerName = action.Controller.ControllerName;
        var actionName = action.ActionName;

        if (!string.Equals(controllerName, "Catalog", StringComparison.OrdinalIgnoreCase))
            return;

        if (!string.Equals(actionName, "Search", StringComparison.OrdinalIgnoreCase))
            return;

        action.Filters.Add(new TypeFilterAttribute(typeof(SearchTrackingActionFilter)));
    }
}
