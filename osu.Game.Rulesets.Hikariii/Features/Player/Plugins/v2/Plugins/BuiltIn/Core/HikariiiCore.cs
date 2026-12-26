using System;
using System.Linq;
using osu.Framework.Bindables;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Bindings;
using osu.Framework.Platform;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SettingsItems;
using osu.Game.Rulesets.Hikariii.Features.Player.Interfaces.Plugins;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Config;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Extensions;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.Core.Pages;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.Core.Pages.PluginManagement;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.Core.Pages.Settings;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.Core;

public class HikariiiCore : IHikariiiPluginProvider
{
    public const string ID = "hikariii-core";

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

    private Bindable<string>? holdedRefAudioName;
    private Bindable<string>? holdedRefFuncName;

    private ListSettingsEntry<IHikariiiPluginProvider>? funcBarEntry;
    private ListSettingsEntry<IHikariiiPluginProvider>? audioControllerEntry;

    public IHikariiiPluginManager? GlobalPluginManager { get; set; }

    public void UpdatePluginList()
    {
        funcBarEntry?.Values = GlobalPluginManager?.GetAllPluginProviders()
                                                  .Values
                                                  .Where(p => p.CreateDrawablePlugin() is IFunctionBarProvider);

        audioControllerEntry?.Values = GlobalPluginManager?.GetAllPluginProviders()
                                                          .Values
                                                          .Where(p => p.CreateDrawablePlugin() is IProvideAudioControlPlugin);
    }

    private SettingsEntry[] createSettingsEntriesIfNotSet(HikariiiCoreConfigManager config)
    {
        if (settingsEntries != null)
            return settingsEntries;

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

        holdedRefAudioName = config.GetBindable<string>(HikariiiCoreSetting.AudioPluginName);
        holdedRefAudioName.BindValueChanged(v =>
        {
            IHikariiiPluginProvider? provider = GlobalPluginManager?.GetPluginProviderOrThrow(v.NewValue);

            if (provider != null)
                selectedAudioController.Value = provider;
        }, true);

        holdedRefFuncName = config.GetBindable<string>(HikariiiCoreSetting.FunctionBarName);
        holdedRefFuncName.BindValueChanged(v =>
        {
            IHikariiiPluginProvider? provider = GlobalPluginManager?.GetPluginProviderOrThrow(v.NewValue);

            if (provider != null)
                selectedFunctionControls.Value = provider;
        }, true);

        config.GetBindable<string>(HikariiiCoreSetting.FunctionBarName).BindValueChanged(v =>
        {
            IHikariiiPluginProvider? provider = GlobalPluginManager?.GetPluginProviderOrThrow(v.NewValue);

            if (provider != null)
                selectedFunctionControls.Value = provider;
        });

        selectedAudioController.BindValueChanged(v =>
            config.SetValue(HikariiiCoreSetting.AudioPluginName, v.NewValue.GetID()));

        selectedFunctionControls.BindValueChanged(v =>
            config.SetValue(HikariiiCoreSetting.FunctionBarName, v.NewValue.GetID()));

        UpdatePluginList();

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

        new(InputKey.H, HikariiiRulesetAction.LockOverlays)
    ];

    public KeyBinding[] GetPlayerKeyBindings() => keybindings;

    public const string PLAYER_SETTINGS_ID = $"{ID}/player-settings";
    public const string PLUGINS_PAGE_ID = $"{ID}/plugin-management";
    public const string SONG_SELECT_ID = $"{ID}/song-select";

    public SidebarPageMetadata[] CreateSidebarPages() =>
    [
        new(PLAYER_SETTINGS_ID, FontAwesome.Solid.Cog, "播放器设置", null, () => new PlayerSettings(), InputKey.Slash),
        new(PLUGINS_PAGE_ID, FontAwesome.Solid.Boxes, "插件", null, () => new PluginsSection(), InputKey.Comma),
        new(SONG_SELECT_ID, FontAwesome.Solid.MousePointer, "歌曲选择", null, () => new SongSelectPage(), null)
    ];
}
