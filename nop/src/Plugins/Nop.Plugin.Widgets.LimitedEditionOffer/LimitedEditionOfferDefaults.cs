namespace Nop.Plugin.Widgets.LimitedEditionOffer
{
    /// <summary>
    /// Must exactly match "SystemName" in plugin.json - used wherever the
    /// plugin needs to identify itself to core services (e.g.
    /// WidgetSettings.ActiveWidgetSystemNames).
    /// </summary>
    public static class LimitedEditionOfferDefaults
    {
        public const string SystemName = "Widgets.LimitedEditionOffer";
    }
}
