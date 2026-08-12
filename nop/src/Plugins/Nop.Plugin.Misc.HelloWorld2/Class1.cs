using Nop.Services.Plugins;

namespace Nop.Plugin.Misc.HelloWorld2;

public class Class1 : BasePlugin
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
