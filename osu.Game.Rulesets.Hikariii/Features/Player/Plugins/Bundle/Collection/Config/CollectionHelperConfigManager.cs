using osu.Framework.Platform;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Bundle.Collection.Sorter;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Config;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Bundle.Collection.Config
{
    public class CollectionHelperConfigManager(Storage storage, IHikariiiPluginProvider provider) : PluginConfigManager<CollectionSettings>(storage, provider)
    {
        protected override void InitialiseDefaults()
        {
            SetDefault(CollectionSettings.EnableRandom, false);
            SetDefault(CollectionSettings.BeatmapSortMethod, SortMethod.MostDifficultFirst);
            base.InitialiseDefaults();
        }
    }

    public enum CollectionSettings
    {
        EnableRandom,
        BeatmapSortMethod
    }
}
