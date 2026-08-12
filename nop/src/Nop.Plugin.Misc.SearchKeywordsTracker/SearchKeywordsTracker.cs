using Nop.Services.Plugins;

namespace Nop.Plugin.Misc.SearchKeywordsTracker;

public class SearchKeywordsTracker:BasePlugin
{
    public override async Task InstallAsync()
    { 

        await base.InstallAsync();
    }
    public override async Task UninstallAsync()
    {
       
        await base.UninstallAsync();
    }

}
