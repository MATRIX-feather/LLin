using System;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Platform;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SettingsItems;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Config;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Bundled.Replay.Config;
using osu.Game.Rulesets.Hikariii.Localisation.LLin;
using osu.Game.Rulesets.Hikariii.Localisation.LLin.Plugins;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Bundled.Replay;

public class ReplayPluginProvider : IHikariiiPluginProvider
{
    public const string ID = "replay-support";

    public string GetID() => ID;

    public IPluginConfigManager CreatePluginConfig(Storage storageAccess)
        => new ReplayConfigManager(storageAccess, this);

    public Type GetPluginConfigType()
        => typeof(ReplayConfigManager);

    public PluginDescription GetPluginDescription()
        => new(LLinPluginNameString.BackgroundReplay, LLinPluginNameString.BackgroundReplayDescription, ["CloneWith", "MATRIX-feather"]);

    public DrawableHikariiiPlugin CreateDrawablePlugin()
        => new DrawableBackgroundReplayPlugin();

    public SettingsEntry[] GetSettingsEntries(IPluginConfigManager ipcm)
    {
        var config = (ReplayConfigManager)ipcm;

        return
        [
            new EnumSettingsEntry<AutoplayPreference>
            {
                Name = BackgroundReplayStrings.AutoplayPreference,
                Icon = FontAwesome.Solid.Cog,
                Bindable = config.GetBindable<AutoplayPreference>(ReplaySettings.UseAutoplay),
            },
            new BooleanSettingsEntry
            {
                Name = BackgroundReplayStrings.OnlyUsePassedScores,
                Bindable = config.GetBindable<bool>(ReplaySettings.OnlyUsePassedScores),
            },
        ];
    }
}
