using osu.Framework.Localisation;
using osu.Framework.Platform;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Config;
using osu.Game.Rulesets.Hikariii.Localisation.LLin.Plugins;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Bundled.Replay.Config;

public class ReplayConfigManager(Storage storage, IHikariiiPluginProvider pluginProvider) : PluginConfigManager<ReplaySettings>(storage, pluginProvider)
{
    /// <summary>
    /// 在这里初始化默认值, 更多用法请见 <see cref="ConfigManager"/>
    /// </summary>
    protected override void InitialiseDefaults()
    {
        SetDefault(ReplaySettings.UseAutoplay, AutoplayPreference.AsAlternative);
        SetDefault(ReplaySettings.OnlyUsePassedScores, true);
        base.InitialiseDefaults();
    }
}

public enum ReplaySettings
{
    UseAutoplay,
    OnlyUsePassedScores,
}

public enum AutoplayPreference
{
    [LocalisableDescription(typeof(BackgroundReplayStrings), nameof(BackgroundReplayStrings.UseAutoplayAsAlternative))]
    AsAlternative,

    [LocalisableDescription(typeof(BackgroundReplayStrings), nameof(BackgroundReplayStrings.AlwaysUseAutoplay))]
    Always,

    [LocalisableDescription(typeof(BackgroundReplayStrings), nameof(BackgroundReplayStrings.NeverUseAutoplay))]
    Never,
}
