using System;
using osu.Framework.Platform;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SettingsItems;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Config;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Config;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.EpilepsyWarning;

public class EpilepsyWarningProvider : IHikariiiPluginProvider
{
    public const string ID = "epilepsy-warning";

    public string GetID() => ID;

    public IPluginConfigManager CreatePluginConfig(Storage storageAccess)
        => new DummyPluginConfigManager();

    public Type GetPluginConfigType()
        => typeof(DummyPluginConfigManager);

    public PluginDescription GetPluginDescription()
        => new PluginDescription("Epilepsy warning", "", ["MATRIX-feather"]);

    public DrawableHikariiiPlugin CreateDrawablePlugin()
        => new DrawableEpilepsyWarning();

    public SettingsEntry[] GetSettingsEntries(IPluginConfigManager config)
        => [];
}
