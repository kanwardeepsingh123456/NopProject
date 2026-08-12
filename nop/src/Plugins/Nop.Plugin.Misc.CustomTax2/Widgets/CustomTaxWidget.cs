using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Services.Cms;
using Nop.Services.Plugins;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.Misc.CustomTax.Widgets;

public class CustomTaxWidget
{
}
//: IWidgetPlugin
//{
//    public bool HideInWidgetList => throw new NotImplementedException();

//    public PluginDescriptor PluginDescriptor { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

//    public string GetConfigurationPageUrl()
//    {
//        throw new NotImplementedException();
//    }

//    public Type GetWidgetViewComponent(string widgetZone)
//    {
//        throw new NotImplementedException();
//    }

//    public Task<IList<string>> GetWidgetZonesAsync()
//    {
//        throw new NotImplementedException();
//    }

//    public Task InstallAsync()
//    {
//        throw new NotImplementedException();
//    }

//    public Task InstallSampleDataAsync()
//    {
//        throw new NotImplementedException();
//    }

//    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
//    {
//        if (widgetZone == PublicWidgetZones.CheckoutConfirmBottom)
//            return ViewComponent("CustomTaxPopup");

//        return Content("");
//    }

//    public Task PreparePluginToUninstallAsync()
//    {
//        throw new NotImplementedException();
//    }

//    public Task UninstallAsync()
//    {
//        throw new NotImplementedException();
//    }

//    public Task UpdateAsync(string currentVersion, string targetVersion)
//    {
//        throw new NotImplementedException();
//    }
//}