using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using osu.Framework;
using osu.Framework.Allocation;
using osu.Framework.Audio;
using osu.Framework.Bindables;
using osu.Framework.Configuration;
using osu.Framework.Development;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Audio;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using osu.Framework.Logging;
using osu.Framework.Platform;
using osu.Framework.Screens;
using osu.Framework.Timing;
using osu.Framework.Utils;
using osu.Game.Audio;
using osu.Game.Beatmaps;
using osu.Game.Graphics;
using osu.Game.Input;
using osu.Game.Input.Bindings;
using osu.Game.Overlays;
using osu.Game.Overlays.Notifications;
using osu.Game.Overlays.Volume;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SideBar;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SideBar.PluginsPage;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SideBar.Settings;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SideBar.Tabs;
using osu.Game.Rulesets.Hikariii.Features.Player.Input;
using osu.Game.Rulesets.Hikariii.Features.Player.Interfaces;
using osu.Game.Rulesets.Hikariii.Features.Player.Interfaces.Plugins;
using osu.Game.Rulesets.Hikariii.Features.Player.Misc;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Config;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Types;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Extensions;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.BuiltinControlBar;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.Core;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.OsuAudio;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Config;
using osu.Game.Rulesets.Hikariii.Features.Player.Screens.SongSelect;
using osu.Game.Rulesets.Hikariii.Features.SystemIntegration.Media;
using osu.Game.Rulesets.Hikariii.Localisation.LLin;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Objects;
using osu.Game.Screens;
using osu.Game.Screens.Play;
using osuTK;
using osuTK.Graphics;
using CommonStrings = osu.Game.Localisation.CommonStrings;

[assembly: InternalsVisibleTo("osu.Game.Rulesets.Hikariii.Tests")]

namespace osu.Game.Rulesets.Hikariii.Features.Player.Screens.LLin
{
    [Cached(typeof(IImplementLLin))]
    public partial class LLinScreen : ScreenWithBeatmapBackground, IImplementLLin, IKeyBindingHandler<GlobalAction>
    {
        public Action<bool>? OnTrackRunningToggle { get; set; }
        public Action? Exiting { get; set; }
        public Action? Suspending { get; set; }
        public Action? Resuming { get; set; }
        public Action? OnIdle { get; set; }
        public Action? OnActive { get; set; }

        #region 全局依赖

        [Resolved]
        private IHikariiiPluginManager globalPluginManager { get; set; } = null!;

        [Resolved]
        private IDialogOverlay dialog { get; set; } = null!;

        [Resolved]
        private INotificationOverlay notifications { get; set; } = null!;

        [Resolved(CanBeNull = true)]
        private OsuGame? game { get; set; }

        [Resolved]
        private MusicController musicController { get; set; } = null!;

        [Resolved]
        private CustomColourProvider colourProvider { get; set; }

        [Cached]
        private BeatmapHashResolver hashResolver = new();

        [Cached]
        private SessionPluginManager sessionPluginManager = new();

        internal SessionPluginManager SessionPluginManager => sessionPluginManager;

        #endregion

        #region 音频

        private LLinMediaSource lLinMediaSource;

        public DecouplingFramedClock AudioClock { get; } = new()
        {
            AllowDecoupling = false
        };

        private IProvideAudioControlPlugin? audioControlPlugin { get; set; }

        public Action<double>? OnSeek { get; set; }

        public bool SeekTo(double position)
        {
            bool success = audioControlPlugin?.Seek(position) ?? false;

            if (success)
                OnSeek?.Invoke(position);

            return success;
        }

        public void Play()
        {
            if (!CurrentTrack.IsRunning)
                audioControlPlugin?.TogglePause();
        }

        public void Pause()
        {
            if (CurrentTrack.IsRunning)
                audioControlPlugin?.TogglePause();
        }

        public void Next()
        {
            audioControlPlugin?.NextTrack();
        }

        public void Previous()
        {
            audioControlPlugin?.PrevTrack();
        }

        public DrawableTrack CurrentTrack => musicController.CurrentTrack;

        public void RequestAudioControl(string name, LocalisableString message, Action? onDeny, Action? onAllow)
        {
            var provider = globalPluginManager.GetPluginProvider(name) ?? globalPluginManager.GetPluginProviderOrThrow(OsuAudio.ID);

            if (provider.CreateDrawablePlugin() is not IProvideAudioControlPlugin)
            {
                onDeny?.Invoke();
                return;
            }

            dialog.Push(new AudioControlRequestDialog(name, message,
                () =>
                {
                    changeAudioControlProvider(name);
                    onAllow?.Invoke();
                },
                onDeny));
        }

        public void ReleaseAudioControlFrom(string name)
        {
            if (audioControlName.Value.Equals(name))
                changeAudioControlProvider(OsuAudio.ID);
        }

        private void changeAudioControlProvider(string? next)
        {
            var provider = globalPluginManager.GetPluginProvider(next ?? "") ?? globalPluginManager.GetPluginProviderOrThrow(OsuAudio.ID);
            next = provider.GetID();
            if (provider.CreateDrawablePlugin() is not IProvideAudioControlPlugin)
                throw new InvalidOperationException($"The given plugin {next} does not offer audio control feature.");

            string last = audioControlName.Value;

            //todo: maybe remove this because we now remove the drawable plugin entirely from the player
            //设置当前控制插件IsCurrent为false
            var lastAudioController = audioControlPlugin;
            if (lastAudioController != null)
                lastAudioController.IsCurrent = false;

            SessionPluginManager.DisablePlugin(last);

            var plugin = SessionPluginManager.EnablePlugin(next);
            var nextAsController = plugin as IProvideAudioControlPlugin ?? throw new Exception("Why could this happen?");

            //如果没找到(为null)，则解锁Beatmap.Disabled
            Beatmap.Disabled = !nextAsController.AllowOsuControls;

            //切换并设置当前控制插件IsCurrent为true
            audioControlPlugin = nextAsController;
            nextAsController!.IsCurrent = true;

            audioControlName.Value = next;
            //Logging.Log($"更改控制插件到{audioControlProvider}");
        }

        private readonly LLinModRateAdjust modRateAdjust = new();

        private void updateTrackAdjustments()
        {
            //modRate
            modRateAdjust.SpeedChange.Value = musicSpeed.Value;

            CurrentTrack.ResetSpeedAdjustments();
            CurrentTrack.Looping = loopToggleButton.Bindable.Value;
            CurrentTrack.RestartPoint = 0;
            CurrentTrack.AddAdjustment(adjustFreq.Value ? AdjustableProperty.Frequency : AdjustableProperty.Tempo, musicSpeed);
        }

        #endregion

        #region 功能条

        private readonly List<IFunctionProvider> functionControls = [];

        private ButtonWrapper soloButton = null!;
        private ButtonWrapper prevButton = null!;
        private ButtonWrapper nextButton = null!;
        private ButtonWrapper pluginButton = null!;
        private ButtonWrapper disableChangesButton = null!;
        private ButtonWrapper sidebarToggleButton = null!;

        private ToggleableButtonWrapper loopToggleButton = null!;
        private ToggleableButtonWrapper lockButton = null!;
        private ToggleableButtonWrapper songProgressButton = null!;

        private IFunctionBarProvider? currentFunctionBar { get; set; }

        private void changeFunctionBarProvider(string? next)
        {
            var provider = globalPluginManager.GetPluginProvider(next ?? "") ?? globalPluginManager.GetPluginProviderOrThrow(BuiltinControlBar.ID);
            next = provider.GetID();
            if (provider.CreateDrawablePlugin() is not IFunctionBarProvider)
                throw new InvalidOperationException($"The given plugin {next} does not offer function provider feature.");

            var prevPlugin = this.currentFunctionBar;
            this.currentFunctionBar = null;

            if (prevPlugin is DrawableHikariiiPlugin oldAsPlugin)
            {
                RemoveBottomSafeArea(oldAsPlugin);

                string? trackingID = sessionPluginManager.LookupID(oldAsPlugin);
                if (trackingID != null)
                    sessionPluginManager.DisablePlugin(trackingID);
            }

            SessionPluginManager.DisablePlugin(next);
            var plugin = SessionPluginManager.EnablePlugin(next);
            var newProvider = plugin as IFunctionBarProvider ?? throw new Exception("Why could this happen?");

            //更新控制按钮
            Schedule(() => newProvider.SetFunctionControls(functionControls));

            //更新currentFunctionBarProvider
            currentFunctionBar = newProvider;

            functionBarName.Value = next;

            if (controlDisplayTemp.Value > 0f)
                newProvider.ShowFunctionControl();

            SessionPluginManager.EnablePlugin(next);
            //Logging.Log($"更改底栏到{newProvider}");
        }

        #endregion

        #region 谱面

        private Action<WorkingBeatmap>? onBeatmapChangedAction;

        public void OnBeatmapChanged(Action<WorkingBeatmap> action, object sender, bool runOnce = false)
        {
            bool alreadyRegistered = onBeatmapChangedAction?.GetInvocationList().Contains(action) ?? false;

            switch (alreadyRegistered)
            {
                case true when runOnce:
                    action.Invoke(Beatmap.Value);
                    return;

                case true:
                    throw new InvalidOperationException($"{sender}已经注册过一个相同的{action}了。");
            }

            onBeatmapChangedAction += action;

            if (runOnce) action.Invoke(Beatmap.Value);
        }

        /// <summary>
        /// 旧方法，可能需要重做
        /// 谱面更新事件
        /// </summary>
        /// <param name="v">新谱面</param>
        private void onBeatmapChanged(ValueChangedEvent<WorkingBeatmap> v)
        {
            var beatmap = v.NewValue;

            updateTrackAdjustments();
            updateBackground(beatmap);

            //Acivity.Value = new InPlayerUserActivity(beatmap.BeatmapInfo, Ruleset.Value);
            onBeatmapChangedAction?.Invoke(beatmap);
        }

        #endregion

        #region 按键绑定、输入处理

        protected override bool OnMouseMove(MouseMoveEvent e)
        {
            tryMakeActive(false);
            showFunctionControlTemporary();

            return base.OnMouseMove(e);
        }

        protected override void OnHoverLost(HoverLostEvent e)
        {
            if (lockButton.Bindable.Value && IsIdle && !lockButton.Bindable.Disabled)
                lockButton.Bindable.Toggle();

            tryMakeActive(false);
            base.OnHoverLost(e);
        }

        #endregion

        #region 背景控制

        private readonly List<DrawableHikariiiPlugin> blackScreenPlugins = new();
        private readonly List<DrawableHikariiiPlugin> cleanScreenPlugins = new();

        private readonly BindableBool blackBackground = new BindableBool();

        private readonly BgTrianglesContainer backgroundTriangles = new BgTrianglesContainer();

        public bool RequestBlackBackground(DrawableHikariiiPlugin sender)
        {
            if (blackScreenPlugins.Contains(sender)) return true;

            blackScreenPlugins.Add(sender);
            blackBackground.Value = true;
            return true;
        }

        public bool RequestNonBlackBackground(DrawableHikariiiPlugin sender)
        {
            if (!blackScreenPlugins.Contains(sender)) return false;

            blackScreenPlugins.Remove(sender);
            blackBackground.Value = blackScreenPlugins.Count > 0;
            return true;
        }

        public bool RequestCleanBackground(DrawableHikariiiPlugin sender)
        {
            if (cleanScreenPlugins.Contains(sender)) return true;

            cleanScreenPlugins.Add(sender);
            backgroundTriangles.Hide();
            return true;
        }

        public bool RequestNonCleanBackground(DrawableHikariiiPlugin sender)
        {
            if (!cleanScreenPlugins.Contains(sender)) return false;

            cleanScreenPlugins.Remove(sender);
            if (cleanScreenPlugins.Count == 0) backgroundTriangles.Show();
            return true;
        }

        /// <summary>
        /// 旧方法，可能需要重做
        /// 根据指定的谱面更新背景
        /// </summary>
        /// <param name="beatmap">目标谱面</param>
        /// <param name="applyBgBrightness">是否同样应用亮度</param>
        private void updateBackground(WorkingBeatmap beatmap, bool applyBgBrightness = true)
        {
            ApplyToBackground(bsb =>
            {
                bsb.BlurAmount.Value = bgBlur.Value * 100;
                bsb.Beatmap = beatmap;
            });

            if (applyBgBrightness)
                applyBackgroundBrightness();
        }

        /// <summary>
        /// 旧方法，可能需要重做
        /// 将屏幕暗化应用到背景层
        /// </summary>
        /// <param name="auto">是否根据情况自动调整.</param>
        /// <param name="brightness">要调整的亮度.</param>
        private void applyBackgroundBrightness(bool auto = true, float brightness = 0)
        {
            if (!this.IsCurrentScreen()) return;

            ApplyToBackground(b =>
            {
                Color4 targetColor = auto
                    ? OsuColour.Gray(IsIdle ? idleBgDim.Value : 0.6f)
                    : OsuColour.Gray(brightness);

                b.FadeColour(blackBackground.Value ? Color4.Black : targetColor, 300, Easing.OutQuint);
                backgroundLayer.FadeColour(targetColor, 300, Easing.OutQuint);
            });
        }

        #endregion

        #region 插件加载、卸载

        private readonly List<DrawableHikariiiPlugin> trackingBusyList = new();

        public void HideBusy(DrawableHikariiiPlugin pl, string componentID)
        {
            // We seem to calling HideBusy and ShowBusy everywhere except on the Update thread.
            // Before I figured out how to resolve this, let's schedule the function if not on update thread.
            if (!ThreadSafety.IsUpdateThread)
                Schedule(() => hideBusyPrivate(pl, componentID));
            else
                hideBusyPrivate(pl, componentID);
        }

        private void hideBusyPrivate(DrawableHikariiiPlugin pl, string componentID)
        {
            if (!ThreadSafety.IsUpdateThread)
                throw new Exception($"Not on update thread: We are on {Thread.CurrentThread.Name}");

            trackingBusyList.Remove(pl);

            string? sessionPluginID = sessionPluginManager.LookupID(pl);
            if (sessionPluginID == null)
                return;

            string busyID = $"{sessionPluginID}/{componentID}";

            busyIndicator.RemoveBusy(busyID);
            if (trackingBusyList.Count == 0)
                busyIndicator.Hide();
        }

        public void ShowBusy(DrawableHikariiiPlugin pl, string componentID, LocalisableString description)
        {
            // See HideBusy
            if (!ThreadSafety.IsUpdateThread)
                Schedule(() => showBusyPrivate(pl, componentID, description));
            else
                showBusyPrivate(pl, componentID, description);
        }

        private void showBusyPrivate(DrawableHikariiiPlugin pl, string componentID, LocalisableString description)
        {
            if (!ThreadSafety.IsUpdateThread)
                throw new Exception($"Not on update thread: We are on {Thread.CurrentThread.Name}");

            string? sessionPluginID = sessionPluginManager.LookupID(pl);
            if (sessionPluginID == null)
                return;

            string busyID = $"{sessionPluginID}/{componentID}";

            if (busyIndicator.ContainsBusy(busyID))
                return;

            trackingBusyList.Add(pl);

            var provider = globalPluginManager.GetPluginProviderOrThrow(sessionPluginID);
            busyIndicator.PutBusy(busyID, provider.GetPluginDescription().Name, description);

            if (busyIndicator.State.Value != Visibility.Visible)
                busyIndicator.Show();
        }

        #endregion

        #region 对话框

        public void PushDialog(LLinPlugin sender, IconUsage icon, LocalisableString title, LocalisableString text, DialogOption[] options)
        {
            dialog.Push(new LLinDialog(icon, title, text, options));
        }

        #endregion

        #region 通知

        public void PostNotification(LLinPlugin sender, IconUsage icon, LocalisableString message)
        {
            notifications.Post(new SimpleNotification
            {
                Icon = icon,
                Text = message
            });
        }

        private uint lastID;
        private readonly IDictionary<uint, ProgressNotification> notificationDictionary = new ConcurrentDictionary<uint, ProgressNotification>();

        public (uint id, CancellationToken cancellationToken) PostProgressNotification(LLinPlugin sender, IconUsage icon, LocalisableString message, LocalisableString completionMessage)
        {
            lastID++;
            uint id = lastID;

            var notification = new PluginProgressNotification
            {
                Text = message,
                CompletionText = completionMessage.ToString(),
                OnComplete = () => notificationDictionary.Remove(id)
            };

            notifications.Post(notification);

            if (!notificationDictionary.TryAdd(id, notification))
                throw new InvalidOperationException();

            return (id, notification.CancellationToken);
        }

        public bool UpdateProgressNotification(LLinPlugin sender, uint targetID, float progress)
        {
            ProgressNotification? target;
            if (!notificationDictionary.TryGetValue(targetID, out target)) return false;

            if (target.State is ProgressNotificationState.Completed or ProgressNotificationState.Cancelled)
                return false;

            target.Progress = Math.Min(1, progress);

            return true;
        }

        public bool UpdateProgressNotification(LLinPlugin sender, uint targetID, ProgressState state)
        {
            ProgressNotification? target;
            if (!notificationDictionary.TryGetValue(targetID, out target)) return false;

            if (target.State == ProgressNotificationState.Cancelled)
            {
                Logging.Log($"{sender} 的一项任务已经被您下达取消命令, 但似乎他们并没有这么做", level: LogLevel.Important);
                notificationDictionary.Remove(targetID);
            }

            switch (state)
            {
                case ProgressState.Failed:
                    target.State = ProgressNotificationState.Cancelled;
                    break;

                case ProgressState.Success:
                    target.State = ProgressNotificationState.Completed;
                    break;

                default:
                    target.State = ProgressNotificationState.Queued;
                    break;
            }

            return true;
        }

        #endregion

        #region 界面属性

        public override bool HideOverlaysOnEnter => true;

        public override bool AllowUserExit => false;

        public override bool CursorVisible => !IsIdle
                                              || sidebar.State.Value == Visibility.Visible
                                              || tabControl.IsVisible.Value //TabControl可见
                                              || IsHovered == false; //隐藏界面或侧边栏可见，显示光标

        public override bool? ApplyModTrackAdjustments => true;

        #endregion

        private InputManager? inputManager;

        private readonly PlayerInfo info = new()
        {
            Name = "LLin",
            Version = 2,
            VendorName = "MATRIX-夜翎",
            SupportedFlags = PlayerFlags.All
        };

        public PlayerInfo GetInfo() => info;

        public bool IsIdle { get; private set; }

        //region Bottom Safe Area

        private readonly BindableFloat bottomPadding = new();
        public IBindable<float> BottomSafeAreaPadding => bottomPadding;

        private readonly Dictionary<DrawableHikariiiPlugin, float> safeAreaPaddings = new();

        public void AddBottomSafeArea(DrawableHikariiiPlugin plugin, float amount)
        {
            safeAreaPaddings[plugin] = amount;
            updateBottomPadding();
        }

        public void RemoveBottomSafeArea(DrawableHikariiiPlugin plugin)
        {
            safeAreaPaddings.Remove(plugin);
            updateBottomPadding();
        }

        private void updateBottomPadding()
        {
            float value = safeAreaPaddings.Sum(kvp => kvp.Value);

            bottomPadding.Value = value;
        }

        //endregion Bottom Safe Area

        private readonly HikariiiKeybindingContainer keybindingContainer;

        private readonly Container backgroundLayer;
        private readonly Container foregroundLayer;
        private readonly Container overlayLayer;

        private MultiBusyIndicator busyIndicator = null!;

        private readonly ModNightcore<HitObject>.NightcoreBeatContainer nightcoreBeatContainer = new();

        #region 设置

        private readonly BindableFloat bgBlur = new();
        private readonly BindableFloat idleBgDim = new();
        private readonly BindableDouble musicSpeed = new();
        private readonly BindableBool adjustFreq = new();
        private readonly BindableBool nightcoreBeat = new();
        private readonly BindableBool autoVsync = new();
        private Bindable<string> audioControlName = null!;
        private Bindable<string> functionBarName = null!;

        private FrameSync previousFrameSync;
        private ExecutionMode previousExecutionMode;

        private readonly Bindable<FrameSync> frameSyncMode = new();
        private readonly Bindable<ExecutionMode> gameExecutionMode = new();

        #endregion

        public int SessionMagicCode { get; }

        public LLinScreen()
        {
            SessionMagicCode = RNG.Next(int.MinValue / 3, int.MaxValue / 3);

            InternalChildren =
            [
                tracker,
                hashResolver,
                backgroundLayer = new Container
                {
                    RelativeSizeAxes = Axes.Both,
                    Name = "背景层",
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre
                },
                foregroundLayer = new Container
                {
                    RelativeSizeAxes = Axes.Both,
                    Name = "前景层",
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre
                },
                overlayLayer = new Container
                {
                    RelativeSizeAxes = Axes.Both,
                    Depth = float.MinValue,
                    Name = "覆盖层",
                    Children =
                    [
                        new ScrollAdjustsVolume()
                    ]
                }
            ];
        }

        [Cached(type: typeof(ISamplePlaybackDisabler))]
        public readonly HikariiiSamplePlaybackAntiDisabler samplePlaybackAntiDisabler = new HikariiiSamplePlaybackAntiDisabler();

        private DependencyContainer dependencies;

        protected override IReadOnlyDependencyContainer CreateChildDependencies(IReadOnlyDependencyContainer parent)
            => dependencies = new DependencyContainer(base.CreateChildDependencies(parent));

        [BackgroundDependencyLoader]
        private void load(IdleTracker idleTracker, FrameworkConfigManager fcm)
        {
            foreach (var kvp in globalPluginManager.GetAllPluginProviders())
            {
                var pluginConfig = globalPluginManager.TryGetPluginConfig<IPluginConfigManager>(kvp.Value);
                if (pluginConfig is null or DummyPluginConfigManager) continue;

                dependencies.Cache(pluginConfig);
            }

            if (dependencies.Get(typeof(HikariiiCoreConfigManager)) is not HikariiiCoreConfigManager config)
                throw new Exception("We have cached all available plugin configs, but HikariiiCoreConfigManager is missing!");

            inputManager = GetContainingInputManager();

            sidebar.Header = tabControl;
            var settingsPage = new PlayerSettings();
            var pluginsPage = new SidebarPluginsPage();

            sidebar.AddRange([settingsPage, pluginsPage]);

            lLinMediaSource = new LLinMediaSource(this);

            functionControls.AddRange(
            [
                new ButtonWrapper
                {
                    Icon = FontAwesome.Solid.ArrowLeft,
                    Action = doBack,
                    Description = CommonStrings.Back,
                    Type = FunctionType.Base
                },
                prevButton = new ButtonWrapper
                {
                    Size = new Vector2(50, 30),
                    Icon = FontAwesome.Solid.StepBackward,
                    Action = () => audioControlPlugin?.PrevTrack() ?? false,
                    Description = LLinBaseStrings.PrevOrRestart,
                    Type = FunctionType.Audio
                },
                songProgressButton = new ToggleableButtonWrapper
                {
                    Description = LLinBaseStrings.TogglePause,
                    Action = () =>
                    {
                        if (audioControlPlugin == null)
                            return false;

                        audioControlPlugin.TogglePause();
                        OnTrackRunningToggle?.Invoke(CurrentTrack.IsRunning);

                        return true;
                    },
                    Type = FunctionType.ProgressDisplay
                },
                nextButton = new ButtonWrapper
                {
                    Size = new Vector2(50, 30),
                    Icon = FontAwesome.Solid.StepForward,
                    Action = () => audioControlPlugin?.NextTrack() ?? false,
                    Description = LLinBaseStrings.Next,
                    Type = FunctionType.Audio
                },
                pluginButton = new ButtonWrapper
                {
                    Icon = FontAwesome.Solid.Plug,
                    Description = LLinBaseStrings.ViewPlugins,
                    Action = () =>
                    {
                        sidebar.ShowComponent(pluginsPage, true);
                        return true;
                    },
                    Type = FunctionType.Misc
                },
                disableChangesButton = new ButtonWrapper
                {
                    Icon = FontAwesome.Solid.Desktop,
                    Action = () =>
                    {
                        //隐藏界面，锁定更改并隐藏锁定按钮
                        tryMakeIdle(true);

                        //隐藏侧边栏
                        sidebar.ShowComponent(null);

                        lockButton.Bindable.Disabled = false;
                        lockButton.Bindable.Value = true;

                        //防止手机端无法恢复界面
                        lockButton.Bindable.Disabled = RuntimeInfo.IsDesktop;

                        showFunctionControlTemporary();

                        return true;
                    },
                    Description = LLinBaseStrings.HideAndLockInterface,
                    Type = FunctionType.Misc
                },
                loopToggleButton = new ToggleableButtonWrapper
                {
                    Icon = FontAwesome.Solid.Undo,
                    Action = () =>
                    {
                        CurrentTrack.Looping = loopToggleButton.Bindable.Value;

                        return true;
                    },
                    Description = LLinBaseStrings.ToggleLoop,
                    Type = FunctionType.Misc
                },
                soloButton = new ButtonWrapper
                {
                    Icon = FontAwesome.Solid.User,
                    Action = () =>
                    {
                        game?.PresentBeatmap(Beatmap.Value.BeatmapSetInfo);

                        if (this.IsCurrentScreen())
                            this.Exit();

                        return true;
                    },
                    Description = LLinBaseStrings.ViewInSongSelect,
                    Type = FunctionType.Misc
                },
                sidebarToggleButton = new ButtonWrapper
                {
                    Icon = FontAwesome.Solid.List,
                    Action = () =>
                    {
                        sidebar.ShowComponent(settingsPage, true);
                        return true;
                    },
                    Description = LLinBaseStrings.OpenSidebar,
                    Type = FunctionType.Misc
                },
                lockButton = new ToggleableButtonWrapper
                {
                    Description = LLinBaseStrings.LockInterface,
                    Action = () =>
                    {
                        showFunctionControlTemporary();

                        return true;
                    },
                    Type = FunctionType.Plugin,
                    Icon = FontAwesome.Solid.Lock
                }
            ]);

            overlayLayer.AddRange(
            [
                busyIndicator = new MultiBusyIndicator
                {
                    Anchor = Anchor.TopCentre,
                    Origin = Anchor.TopCentre,
                    Margin = new MarginPadding(12)
                },
                nightcoreBeatContainer,
                sidebar,
                tabControl,
                lLinMediaSource,
                SessionPluginManager
            ]);

            backgroundLayer.Add(backgroundTriangles);

            //配置绑定/设置
            inputIdle.BindTo(idleTracker.IsIdle);
            config.BindWith(HikariiiCoreSetting.BackgroundBlur, bgBlur);
            config.BindWith(HikariiiCoreSetting.IdleBackgroundDim, idleBgDim);
            config.BindWith(HikariiiCoreSetting.PlaybackSpeed, musicSpeed);
            config.BindWith(HikariiiCoreSetting.AdjustTrackPitch, adjustFreq);
            config.BindWith(HikariiiCoreSetting.NightcoreBeat, nightcoreBeat);
            config.BindWith(HikariiiCoreSetting.EcoMode, autoVsync);
            audioControlName = config.GetBindable<string>(HikariiiCoreSetting.AudioPluginName);
            functionBarName = config.GetBindable<string>(HikariiiCoreSetting.FunctionBarName);

            try
            {
                fcm.BindWith(FrameworkSetting.FrameSync, frameSyncMode);
                fcm.BindWith(FrameworkSetting.ExecutionMode, gameExecutionMode);
            }
            catch (Exception e)
            {
                Logging.LogError(e, "无法绑定Framework设置");
            }

            //加载插件
            foreach (var kvp in globalPluginManager.GetAllPluginProviders())
            {
                try
                {
                    if (sessionPluginManager.IsPluginProviderAllowed(kvp.Key))
                        loadPluginAsync((kvp.Key, SessionPluginManager.EnablePlugin(kvp.Key))).Wait();

                    foreach (var sidebarPageMetadata in kvp.Value.CreateSidebarPages())
                    {
                        PluginCustomPageContainer pageContainer;
                        sidebar.Add(pageContainer = new PluginCustomPageContainer(kvp.Key, sidebarPageMetadata.pageFunc)
                        {
                            Title = sidebarPageMetadata.name,
                            Icon = sidebarPageMetadata.icon
                        });

                        ButtonWrapper buttonWrapper;
                        functionControls.Add(buttonWrapper = new ButtonWrapper
                        {
                            Action = () =>
                            {
                                sidebar.ShowComponent(pageContainer);
                                return true;
                            },
                            Icon = sidebarPageMetadata.icon,
                            Title = sidebarPageMetadata.name,
                            Description = sidebarPageMetadata.description ?? default,
                            Type = FunctionType.Plugin
                        });

                        if (sidebarPageMetadata.preferredShortcutKey == null) continue;

                        //todo: FIXME implement this again
                        //customActions.Add(new HikariiiCustomAction((InputKey)sidebarPageMetadata.preferredShortcutKey, new HikariiiGeneratedAction(() => buttonWrapper.Active())));
                    }
                }
                catch (Exception e)
                {
                    Logging.LogError(e, $"Failed to load drawable plugin upon startup: {kvp.Key}.");
                }
            }

            SessionPluginManager.GetPluginWithTypeOrThrow<DrawableHikariiiCore>(HikariiiCore.ID).OnActionPressed += hikariiiActionPressed;

            SessionPluginManager.OnPluginEnable += pair => loadPluginAsync(pair);
            SessionPluginManager.OnPluginDisable += discardPlugin;

            bgBlur.BindValueChanged(v =>
            {
                if (this.IsCurrentScreen())
                    updateBackground(Beatmap.Value);
            });
            idleBgDim.BindValueChanged(v => applyBackgroundBrightness(true, v.NewValue));
            musicSpeed.BindValueChanged(_ => updateTrackAdjustments());
            adjustFreq.BindValueChanged(_ => updateTrackAdjustments());
            nightcoreBeat.BindValueChanged(v =>
            {
                if (v.NewValue)
                    nightcoreBeatContainer.Show();
                else
                    nightcoreBeatContainer.Hide();
            }, true);

            inputIdle.BindValueChanged(v =>
            {
                if (v.NewValue) tryMakeIdle(false);
            });

            //当插件卸载时调用onPluginUnload

            //添加选歌入口
            sidebar.Add(new SongSelectPage
            {
                Action = () => this.Push(new LLinSongSelect())
            });

            //更新当前音乐控制插件
            audioControlName.BindValueChanged(v =>
            {
                Schedule(() => changeAudioControlProvider(v.NewValue));
            }, true);

            //更新当前功能条
            functionBarName.BindValueChanged(v =>
            {
                Schedule(() => changeFunctionBarProvider(v.NewValue));
            }, true);

            blackBackground.BindValueChanged(_ => applyBackgroundBrightness());
        }

        //region plugin load/discard

        private readonly IDictionary<string, CancellationTokenSource> cancellationTokenSources = new ConcurrentDictionary<string, CancellationTokenSource>();

        // Remove a disabled plugin from the player
        private void discardPlugin((string id, DrawableHikariiiPlugin plugin) pair)
        {
            var plugin = pair.plugin;

            if (plugin.HasExitAnimation)
                plugin.PlayExit();

            Drawable targetDrawable = plugin;
            if (plugin.Parent is KeyBindingContainer and Drawable kbc)
                targetDrawable = kbc;

            if (targetDrawable.Parent is Container container)
                this.Delay(plugin.HasExitAnimation ? 3000 : 0).Schedule(() => container.Remove(targetDrawable, true));
            else
                throw new InvalidOperationException($"PANIC! Parent of the drawable plugin {pair.id} -> {plugin} is neither a Container nor a KeyBindingContainer, this should not happen! is the plugin already disabled?");

            if (this.currentFunctionBar != null && this.currentFunctionBar == plugin)
                changeFunctionBarProvider(BuiltinControlBar.ID);

            if (this.audioControlPlugin != null && this.audioControlPlugin == plugin)
                changeAudioControlProvider(OsuAudio.ID);
        }

        // Load an enabled plugin then add it to the player
        private Task loadPluginAsync((string id, DrawableHikariiiPlugin plugin) pair)
        {
            string id = pair.id;
            var targetPlugin = pair.plugin;

            bool hasExistingToken = cancellationTokenSources.TryGetValue(id, out var cancellationTokenSource);

            if (hasExistingToken)
            {
                cancellationTokenSources.Remove(id);
                cancellationTokenSource!.Cancel();
            }

            Logging.Log($"Loading {id}");
            var loadMaster = sessionPluginManager.GetPluginOrThrow(HikariiiCore.ID);

            ShowBusy(loadMaster, $"load_{id}", LLinBaseStrings.LoadingPluginX(globalPluginManager.GetPluginProviderOrThrow(id).GetPluginDescription().Name));

            var tokenSource = new CancellationTokenSource();
            cancellationTokenSources[id] = tokenSource;

            var provider = globalPluginManager.GetPluginProviderOrThrow(id);

            Drawable loadTarget;
            var keybindContainer = targetPlugin.CreateKeyBindingContainer();

            if (keybindContainer != null)
            {
                loadTarget = keybindContainer.WithChild(targetPlugin);
                keybindContainer.OnLoadComplete += _ =>
                {
                    if (keybindContainer is IPluginKeybindContainer pluginKeybindContainer)
                        pluginKeybindContainer.SetBindings(provider.GetPlayerKeyBindings());
                    else
                        Logging.Log($"WARN: The keybind container for plugin {id} does not implement the IPluginKeybindContainer interface, therefore we can't setup bindings for them!");
                };
            }
            else
            {
                loadTarget = targetPlugin;
            }

            return this.LoadComponentAsync(loadTarget, pl =>
            {
                //决定要把插件放在何处
                switch (targetPlugin.ContentLayer)
                {
                    case ContentLayerType.Background:
                        backgroundLayer.Add(pl);
                        break;

                    case ContentLayerType.Foreground:
                        foregroundLayer.Add(pl);
                        break;

                    case ContentLayerType.Overlay:
                        overlayLayer.Add(pl);
                        break;
                }
            }, tokenSource.Token).ContinueWith(t =>
            {
                HideBusy(loadMaster, $"load_{id}");
                Logging.Log($"Finished loading {id}");
                cancellationTokenSources.Remove(id);
            }, tokenSource.Token);
        }

        //endregion

        protected override void LoadComplete()
        {
            base.LoadComplete();

            autoVsync.BindValueChanged(v =>
            {
                //VSync
                previousFrameSync = frameSyncMode.Value;
                previousExecutionMode = gameExecutionMode.Value;

                frameSyncMode.Value = v.NewValue ? FrameSync.VSync : previousFrameSync;
                gameExecutionMode.Value = v.NewValue ? ExecutionMode.SingleThread : previousExecutionMode;
            }, true);
        }

        private readonly BindableFloat controlDisplayTemp = new();

        private void showFunctionControlTemporary()
        {
            if (controlDisplayTemp.Value <= 0f)
                currentFunctionBar?.ShowFunctionControl();

            controlDisplayTemp.Value = 114514f;

            this.TransformBindableTo(controlDisplayTemp, 0f, 4000)
                .OnComplete(_ => currentFunctionBar?.HideFunctionControl());
        }

        public override bool RequestsFocus => true;

        public override bool AcceptsFocus => this.IsCurrentScreen();

        protected override void OnFocus(FocusEvent e)
        {
            bool blockInput = tracker.ShouldBlockFirstInput();
            if (blockInput) tracker.ClearHistory();

            /*if (rulesetInput != null)
                rulesetInput.BlockNextAction = blockInput;*/

            focusNum++;
            int currentFocusNum = focusNum;

            this.Delay(2).Schedule(() =>
            {
                if (focusNum != currentFocusNum) return;

                /*if (rulesetInput != null)
                    rulesetInput.BlockNextAction = false;*/
            });

            base.OnFocus(e);
        }

        private int focusNum;

        protected override void OnFocusLost(FocusLostEvent e)
        {
            /*if (rulesetInput != null)
                rulesetInput.BlockNextAction = true;*/

            base.OnFocusLost(e);
        }

        private readonly InputManagerTracker tracker = new();

        private DrawableTrack? prevTrack;

        //todo: Replace this with a better implementation
        private bool trackRunning;

        protected override void Update()
        {
            songProgressButton.Bindable.Value = CurrentTrack.IsRunning;

            //this.AudioClock.Seek(CurrentTrack.CurrentTime);
            base.Update();

            var currentTrack = musicController.CurrentTrack;

            if (currentTrack != prevTrack)
                updateAudioClock(currentTrack);

            if (trackRunning != currentTrack.IsRunning)
            {
                trackRunning = currentTrack.IsRunning;
                OnTrackRunningToggle?.Invoke(!trackRunning);
            }
        }

        private void updateAudioClock(DrawableTrack? currentTrack)
        {
            prevTrack = currentTrack;
            AudioClock.ChangeSource(currentTrack);
            AudioClock.Seek(currentTrack?.CurrentTime ?? 0); //workaround: 有时候需要手动Seek一遍才能让AudioClock和当前音轨正确同步
        }

        private IReadOnlyList<Mod>? lastScreenMods;

        [Resolved(CanBeNull = true)]
        private MediaIntegration? mediaIntegration { get; set; }

        public override void OnEntering(ScreenTransitionEvent e)
        {
            base.OnEntering(e);

            if (mediaIntegration != null)
                mediaIntegration.MediaSource = this.lLinMediaSource;

            //保存上个屏幕的Mods
            lastScreenMods = Mods.Value;

            //覆盖mod列表
            Mods.Value = new List<Mod> { modRateAdjust };

            //动画
            backgroundLayer.FadeOut().Then().Delay(250).FadeIn(500);
            foregroundLayer.ScaleTo(0f).Then().ScaleTo(1f, 300, Easing.OutQuint);

            //触发一次onBeatmapChanged和onTrackRunningToggle
            Beatmap.BindValueChanged(onBeatmapChanged, true);
            OnTrackRunningToggle?.Invoke(CurrentTrack.IsRunning);

            showFunctionControlTemporary();
            tryMakeActive(true);
        }

        public override bool OnExiting(ScreenExitEvent e)
        {
            //重置Track
            CurrentTrack.ResetSpeedAdjustments();
            CurrentTrack.Looping = false;
            Beatmap.Disabled = false;

            if (mediaIntegration != null && mediaIntegration.MediaSource == this.lLinMediaSource)
                mediaIntegration.MediaSource = null;

            this.FadeOut(300);

            //恢复mods
            Mods.Value = lastScreenMods;

            //锁定变更
            lockButton.Bindable.Disabled = true;

            //非背景层的动画
            foregroundLayer.ScaleTo(0, 300, Easing.OutQuint);
            currentFunctionBar?.Hide();

            this.FadeOut(500, Easing.OutQuint);

            Exiting?.Invoke();

            if (autoVsync.Value)
            {
                frameSyncMode.Value = previousFrameSync;
                gameExecutionMode.Value = previousExecutionMode;
            }

            return base.OnExiting(e);
        }

        private WorkingBeatmap? suspendBeatmap;

        public override void OnSuspending(ScreenTransitionEvent e)
        {
            CurrentTrack.ResetSpeedAdjustments();
            Beatmap.Disabled = false;
            suspendBeatmap = Beatmap.Value;

            //恢复mods
            Mods.Value = lastScreenMods;

            //背景层的动画
            applyBackgroundBrightness(false, 1);

            this.FadeOut(300 * 0.6f, Easing.OutQuint)
                .ScaleTo(1.2f, 300 * 0.6f, Easing.OutQuint);

            Beatmap.UnbindEvents();
            Suspending?.Invoke();

            base.OnSuspending(e);
        }

        public override void OnResuming(ScreenTransitionEvent e)
        {
            base.OnResuming(e);

            /*if (rulesetInput != null)
                rulesetInput.BlockNextAction = false;*/

            //更新Mod
            lastScreenMods = ((OsuScreen)e.Last).Mods.Value;

            Mods.Value = new List<Mod> { modRateAdjust };

            Beatmap.Disabled = audioControlPlugin == null || !audioControlPlugin.AllowOsuControls;

            this.FadeIn(300 * 0.6f)
                .ScaleTo(1, 300 * 0.6f, Easing.OutQuint);

            updateTrackAdjustments();

            Beatmap.BindValueChanged(onBeatmapChanged);
            if (Beatmap.Value != suspendBeatmap) Beatmap.TriggerChange();
            else updateBackground(Beatmap.Value);

            //背景层的动画
            backgroundLayer.FadeOut().Then().Delay(300 * 0.6f).FadeIn(150);
            Resuming?.Invoke();
        }

        #region 激活、闲置界面

        private readonly IBindable<bool> inputIdle = new Bindable<bool>();

        private bool okForHide => IsHovered
                                  && inputIdle.Value
                                  && (currentFunctionBar?.OkForHide() ?? false)
                                  && !lockButton.Bindable.Value
                                  && !lockButton.Bindable.Disabled
                                  && inputManager?.DraggedDrawable == null
                                  && inputManager?.FocusedDrawable == null;

        private void tryMakeIdle(bool forceIdle)
        {
            if (!forceIdle && !okForHide)
                return;

            IsIdle = true;
            applyBackgroundBrightness(true, idleBgDim.Value);
            OnIdle?.Invoke();
        }

        private void tryMakeActive(bool forceActive)
        {
            if (!IsIdle && !forceActive) return;

            //如果界面已隐藏、不是强制显示并且已经锁定变更
            if (!forceActive && lockButton.Bindable.Value) return;

            IsIdle = false;

            showFunctionControlTemporary();
            currentFunctionBar?.Show();
            applyBackgroundBrightness();

            OnActive?.Invoke();
        }

        #endregion

        #region 侧边栏

        private readonly PluginOptionsContainer sidebar = new();

        private readonly OptionButtonFlow tabControl = new();

        #endregion

        private bool doBack()
        {
            if (sidebar.IsPresent && sidebar.State.Value == Visibility.Visible)
            {
                sidebar.Hide();
                return true;
            }

            if (IsIdle)
            {
                lockButton.Bindable.Disabled = false;
                lockButton.Bindable.Value = false;
                tryMakeActive(true);

                return true;
            }

            if (this.IsCurrentScreen())
                this.Exit();

            return true;
        }

        private void hikariiiActionPressed(HikariiiRulesetAction action)
        {
            switch (action)
            {
                case HikariiiRulesetAction.MusicPrev:
                    prevButton.Active();
                    break;

                case HikariiiRulesetAction.MusicNext:
                    nextButton.Active();
                    break;

                case HikariiiRulesetAction.OpenInSongSelect:
                    soloButton.Active();
                    break;

                case HikariiiRulesetAction.ToggleOverlayLock:
                    lockButton.Active();
                    break;

                case HikariiiRulesetAction.TogglePluginPage:
                    pluginButton.Active();
                    break;

                case HikariiiRulesetAction.TogglePause:
                    songProgressButton.Active();
                    break;

                case HikariiiRulesetAction.TrackLoop:
                    loopToggleButton.Active();
                    break;

                case HikariiiRulesetAction.TogglePlayList:
                    sidebarToggleButton.Active();
                    break;

                case HikariiiRulesetAction.LockOverlays:
                    disableChangesButton.Active();
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(action), action, null);
            }
        }

        public bool OnPressed(KeyBindingPressEvent<GlobalAction> e)
        {
            switch (e.Action)
            {
                case GlobalAction.MusicPrev:
                case GlobalAction.MusicNext:
                case GlobalAction.MusicPlay:
                    return true;

                case GlobalAction.Back:
                    return doBack();

                default:
                    return false;
            }
        }

        public void OnReleased(KeyBindingReleaseEvent<GlobalAction> e)
        {
        }
    }
}
