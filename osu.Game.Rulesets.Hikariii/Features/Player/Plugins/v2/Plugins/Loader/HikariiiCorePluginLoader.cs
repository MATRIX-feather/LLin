using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.Core;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Loader;

/// <summary>
/// You will also need to load from <see cref="HikariiiDefaultBuiltinPluginLoader"/> to build a minimal LLinScreen, as we allow people to replace the built-in osu-audio, builtin-control-bar, and epilepsy-warning plugin
/// </summary>
public class HikariiiCorePluginLoader : IHikariiiPluginLoader
{
    public IHikariiiPluginProvider[] LoadPlugins()
    {
        return
        [
            new HikariiiCore()
        ];
    }
}
