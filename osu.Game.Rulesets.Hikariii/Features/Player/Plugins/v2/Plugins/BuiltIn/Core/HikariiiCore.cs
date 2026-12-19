using System;
using System.Linq;
using osu.Framework.Bindables;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Bindings;
using osu.Framework.Platform;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SettingsItems;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SideBar;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SideBar.Settings;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Config;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.Core;

public class HikariiiCore : IHikariiiPluginProvider
{
    public const string ID = "hikariii-core";

    public HikariiiCore()
    {
        UpdateAvailableAudioControllers += array => cachedAudioControllers = array;
        UpdateAvailableFunctionControls += array => cachedFunctionControls = array;
    }

    public string GetID() => ID;

    public IPluginConfigManager CreatePluginConfig(Storage storageAccess)
    {
        return new HikariiiCoreConfigManager(storageAccess, this);
    }

    public Type GetPluginConfigType()
    {
        return typeof(HikariiiCoreConfigManager);
    }

    public PluginDescription GetPluginDescription() => new("Hikariii", "Hikariii 播放器", ["mfosu"]);

    public DrawableHikariiiPlugin CreateDrawablePlugin()
    {
        return new DrawableHikariiiCore();
    }

    private volatile SettingsEntry[]? settingsEntries;

    private readonly Bindable<IHikariiiPluginProvider> selectedAudioController = new();
    private readonly Bindable<IHikariiiPluginProvider> selectedFunctionControls = new();

    private IHikariiiPluginProvider[]? cachedFunctionControls;
    private IHikariiiPluginProvider[]? cachedAudioControllers;

    public Action<IHikariiiPluginProvider[]> UpdateAvailableFunctionControls { get; private set; }
    public Action<IHikariiiPluginProvider[]> UpdateAvailableAudioControllers { get; private set; }

    private SettingsEntry[] createSettingsEntriesIfNotSet(HikariiiCoreConfigManager config)
    {
        if (settingsEntries != null)
            return settingsEntries;

        ListSettingsEntry<IHikariiiPluginProvider> funcBarEntry;
        ListSettingsEntry<IHikariiiPluginProvider> audioControllerEntry;

        SettingsEntry[] entries =
        [
            new NumberSettingsEntry<float>
            {
                Name = "背景模糊",
                Bindable = config.GetBindable<float>(HikariiiCoreSetting.BackgroundBlur),
                DisplayAsPercentage = true,
                KeyboardStep = 0.01f,
            },
            new NumberSettingsEntry<float>
            {
                Name = "空闲时的背景亮度",
                Bindable = config.GetBindable<float>(HikariiiCoreSetting.IdleBackgroundDim),
                DisplayAsPercentage = true,
                KeyboardStep = 0.01f,
            },
            new BooleanSettingsEntry
            {
                Name = "启用背景动画",
                Bindable = config.GetBindable<bool>(HikariiiCoreSetting.TrianglesInBackground),
                Description = "如果条件允许,播放器将会在背景显示动画"
            },
            funcBarEntry = new ListSettingsEntry<IHikariiiPluginProvider>
            {
                Name = "功能条",
                Bindable = selectedFunctionControls
            },
            new BooleanSettingsEntry
            {
                Name = "节能模式",
                Bindable = config.GetBindable<bool>(HikariiiCoreSetting.EcoMode),
                Description = "启用后，将在进入播放器时自动启用垂直同步和单线程，并在退出时恢复进入前的状态",
                Icon = FontAwesome.Solid.Leaf
            },
            new BooleanSettingsEntry
            {
                Name = "使用空心三角",
                Bindable = config.GetBindable<bool>(HikariiiCoreSetting.HollowTriangles)
            },
            new BooleanSettingsEntry
            {
                Name = "启用进、退场动画",
                Description = "嗯...至少有人说挺炫酷的？",
                Bindable = config.GetBindable<bool>(HikariiiCoreSetting.EnableFancyIntroOutro)
            },
            new NumberSettingsEntry<float>
            {
                Name = "播放器设置最大宽度",
                Bindable = config.GetBindable<float>(HikariiiCoreSetting.SettingsMaxWidth),
                DisplayAsPercentage = true,
                KeyboardStep = 0.01f,
                CommitOnMouseRelease = true
            },
            audioControllerEntry = new ListSettingsEntry<IHikariiiPluginProvider>
            {
                Name = "音乐控制插件",
                Bindable = selectedAudioController
            },
            new NumberSettingsEntry<double>
            {
                Name = "播放速度",
                Bindable = config.GetBindable<double>(HikariiiCoreSetting.PlaybackSpeed),
                KeyboardStep = 0.01f,
                DisplayAsPercentage = true,
                //TransferValueOnCommit = true
            },
            new BooleanSettingsEntry
            {
                Name = "调整音调",
                Bindable = config.GetBindable<bool>(HikariiiCoreSetting.AdjustTrackPitch),
                Description = "暂不支持调整故事版的音调"
            },
            new BooleanSettingsEntry
            {
                Name = "夜核节拍器",
                Bindable = config.GetBindable<bool>(HikariiiCoreSetting.NightcoreBeat),
                Description = "动次打次动次打次"
            }
        ];

        selectedAudioController.BindValueChanged(v =>
            config.SetValue(HikariiiCoreSetting.AudioPluginName, v.NewValue.GetID()));

        selectedFunctionControls.BindValueChanged(v =>
            config.SetValue(HikariiiCoreSetting.FunctionBarName, v.NewValue.GetID()));

        UpdateAvailableFunctionControls = array =>
        {
            var selected = array.FirstOrDefault(p => p.GetID() == config.Get<string>(HikariiiCoreSetting.FunctionBarName));
            if (selected != null) selectedFunctionControls.Value = selected;

            funcBarEntry.Values = array;
        };

        UpdateAvailableAudioControllers = array =>
        {
            var selected = array.FirstOrDefault(p => p.GetID() == config.Get<string>(HikariiiCoreSetting.AudioPluginName));
            if (selected != null) selectedAudioController.Value = selected;
            Logging.Log("Selected " + selected);

            audioControllerEntry.Values = array;
        };

        UpdateAvailableFunctionControls(cachedFunctionControls!);
        UpdateAvailableAudioControllers(cachedAudioControllers!);

        cachedAudioControllers = null;
        cachedFunctionControls = null;

        settingsEntries = entries;
        return entries;
    }

    public SettingsEntry[] GetSettingsEntries(IPluginConfigManager config)
    {
        return createSettingsEntriesIfNotSet((HikariiiCoreConfigManager)config);
    }

    private readonly KeyBinding[] keybindings =
    [
        new(InputKey.Left, HikariiiRulesetAction.MusicPrev),
        new(InputKey.Right, HikariiiRulesetAction.MusicNext),
        new(InputKey.Space, HikariiiRulesetAction.TogglePause),

        new(InputKey.Enter, HikariiiRulesetAction.OpenInSongSelect),
        new(InputKey.Tab, HikariiiRulesetAction.ToggleOverlayLock),
        new(InputKey.L, HikariiiRulesetAction.TrackLoop),

        new(InputKey.Comma, HikariiiRulesetAction.TogglePluginPage),
        new(InputKey.Slash, HikariiiRulesetAction.TogglePlayList),

        new(InputKey.H, HikariiiRulesetAction.LockOverlays)
    ];

    public KeyBinding[] GetPlayerKeyBindings() => keybindings;

    public const string PLAYER_SETTINGS_ID = $"{ID}/player-settings";
    public const string PLUGINS_PAGE_ID = $"{ID}/plugin-management";
    public const string SONG_SELECT_ID = $"{ID}/song-select";

    public SidebarPageMetadata[] CreateSidebarPages() =>
    [
        new(PLAYER_SETTINGS_ID, FontAwesome.Solid.Cog, "播放器设置", null, () => new PlayerSettings(), null),
        new(PLUGINS_PAGE_ID, FontAwesome.Solid.Boxes, "插件", null, () => new SidebarPluginsPage(), null),
        new(SONG_SELECT_ID, FontAwesome.Solid.MousePointer, "歌曲选择", null, () => new SongSelectPage(), null)
    ];
}
