using System;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Bindings;
using osu.Framework.Localisation;
using osu.Framework.Platform;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SettingsItems;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Bundle.Collection.Config;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Bundle.Collection.Sidebar;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Bundle.Collection.Sorter;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Config;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins;
using osu.Game.Rulesets.Hikariii.Localisation.LLin;
using osu.Game.Rulesets.Hikariii.Localisation.LLin.Plugins;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Bundle.Collection
{
    [LocalisableDescription(typeof(LLinPluginNameString), nameof(LLinPluginNameString.CollectionMusicController))]
    public class CollectionHelperProvider : IHikariiiPluginProvider
    {
        public const string ID = "collection-helper";

        public string GetID() => ID;

        public IPluginConfigManager CreatePluginConfig(Storage storageAccess)
            => new CollectionHelperConfigManager(storageAccess, this);

        public Type GetPluginConfigType()
            => typeof(CollectionHelperConfigManager);

        public PluginDescription GetPluginDescription()
            => new(LLinPluginNameString.CollectionMusicController, "将收藏夹作为歌单播放", ["mfosu"]);

        public DrawableHikariiiPlugin CreateDrawablePlugin()
            => new DrawableCollectionHelper();

        public SidebarPageMetadata[] CreateSidebarPages()
            => [new($"{ID}/main", FontAwesome.Solid.Check, "Collections page", CollectionStrings.EntryTooltip, () => new CollectionPluginPage(), InputKey.C)];

        public SettingsEntry[] GetSettingsEntries(IPluginConfigManager ipcm)
        {
            var config = (CollectionHelperConfigManager)ipcm;

            return
            [
                new BooleanSettingsEntry
                {
                    Name = "歌曲随机播放",
                    Description = "是否随机播放收藏夹中的歌曲",
                    Bindable = config.GetBindable<bool>(CollectionSettings.EnableRandom)
                },
                new EnumSettingsEntry<SortMethod>
                {
                    Name = "谱面挑选方式",
                    Description = "决定收藏夹要如何从收藏有多个难度的歌曲中挑选谱面",
                    Bindable = config.GetBindable<SortMethod>(CollectionSettings.BeatmapSortMethod)
                }
            ];
        }
    }
}
