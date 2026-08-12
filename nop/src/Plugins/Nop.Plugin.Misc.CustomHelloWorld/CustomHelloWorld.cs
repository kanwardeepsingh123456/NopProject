using Nop.Services.Plugins;

namespace Nop.Plugin.Misc.CustomHelloWorld;

public class CustomHelloWorld : BasePlugin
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