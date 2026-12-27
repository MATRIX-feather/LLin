using System;
using System.Threading;
using System.Threading.Tasks;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Development;
using osu.Framework.Graphics;
using osu.Framework.Timing;
using osu.Game.Beatmaps;
using osu.Game.Overlays;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Bundled.Storyboard.Storyboard;
using osu.Game.Rulesets.Hikariii.Localisation.LLin;
using osu.Game.Rulesets.Hikariii.Localisation.LLin.Plugins;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Bundled.Storyboard
{
    ///<summary>
    /// 负责故事版的异步加载功能
    ///</summary>
    public partial class DrawableBackgroundStoryboard : DrawableHikariiiPlugin
    {
        public const float STORYBOARD_FADEIN_DURATION = 750;
        public const float STORYBOARD_FADEOUT_DURATION = STORYBOARD_FADEIN_DURATION / 2;

        public readonly BindableBool NeedToHideTriangles = new BindableBool();
        public readonly BindableBool StoryboardReplacesBackground = new BindableBool();

        private BackgroundStoryboardContainer? currentStoryboard;

        public override ContentLayerType ContentLayer => ContentLayerType.Background;

        [Resolved]
        private MusicController music { get; set; } = null!;

        public DrawableBackgroundStoryboard()
        {
            RelativeSizeAxes = Axes.Both;

            Name = "故事版加载器";
        }

        private readonly IBindable<WorkingBeatmap> currentBeatmap = new Bindable<WorkingBeatmap>();
        private readonly IBindable<PlayerVisibility> playerVisibility = new Bindable<PlayerVisibility>();

        [BackgroundDependencyLoader]
        private void load()
        {
            //DependenciesContainer.Cache(new OverlayColourProvider(OverlayColourScheme.Lime));

            currentBeatmap.BindTo(Player.CurrentBeatmap);
            loadStoryboardAsync(currentBeatmap.Value, cancelStoryboardLoad().Token).Wait(); // We want to wait for storyboard to load, this looks good.
            currentBeatmap.BindValueChanged(v => reloadStoryboard(v.NewValue));

            playerVisibility.BindTo(Player.Visibility);
            playerVisibility.BindValueChanged(v => playerStateChanged(v.NewValue));

            NeedToHideTriangles.BindValueChanged(v =>
            {
                if (v.NewValue)
                    Player.RequestCleanBackground(this);
                else
                    Player.RequestNonCleanBackground(this);
            });

            StoryboardReplacesBackground.BindValueChanged(v =>
            {
                if (v.NewValue)
                    Player.RequestBlackBackground(this);
                else
                    Player.RequestNonBlackBackground(this);
            });
        }

        private void playerStateChanged(PlayerVisibility newState)
        {
            switch (newState)
            {
                case PlayerVisibility.Visible:
                {
                    if (StoryboardReplacesBackground.Value)
                        Player.RequestBlackBackground(this);

                    break;
                }

                case PlayerVisibility.Suspended:
                {
                    Player.RequestNonBlackBackground(this);
                    break;
                }

                case PlayerVisibility.Exiting:
                {
                    PlayExit();
                    break;
                }

                default: // Do nothing
                    break;
            }
        }

        protected BackgroundStoryboardContainer CreateStoryboard(WorkingBeatmap workingBeatmap)
        {
            DecouplingFramedClock storyboardClock = new DecouplingFramedClock()
            {
                AllowDecoupling = false
            };

            storyboardClock.ChangeSource(Player.AudioClock);

            return new BackgroundStoryboardContainer(workingBeatmap)
            {
                RunningClock = storyboardClock,
                Alpha = 0.1f
            };
        }

        public override bool HasExitAnimation => true;

        public override void PlayExit()
        {
            Player.RequestNonCleanBackground(this);
            Player.RequestNonBlackBackground(this);

            exitCurrentStoryboard();
            cancelStoryboardLoad();

            this.FadeTo(0.01f, 300, Easing.OutQuint);

            base.PlayExit();
        }

        private void exitCurrentStoryboard()
        {
            if (currentStoryboard == null)
                return;

            var sbClock = (DecouplingFramedClock)currentStoryboard.RunningClock;

            double time = sbClock.CurrentTime;
            sbClock.AllowDecoupling = true;
            sbClock.ChangeSource(null);
            sbClock.Seek(time);
            sbClock.Stop();

            currentStoryboard.FadeTo(0.01f, STORYBOARD_FADEOUT_DURATION, Easing.OutQuint).Then().Expire();
        }

        private CancellationTokenSource cancelStoryboardLoad()
        {
            storyboardCancellationTokenSource?.Cancel();
            return storyboardCancellationTokenSource = new CancellationTokenSource();
        }

        private CancellationTokenSource? storyboardCancellationTokenSource;

        private void reloadStoryboard(WorkingBeatmap workingBeatmap)
        {
            if (!ThreadSafety.IsUpdateThread)
                throw new Exception("Calling reloadStoryboard while not on Update thread.");

            NeedToHideTriangles.Value = false;
            StoryboardReplacesBackground.Value = false;

            exitCurrentStoryboard();
            var token = cancelStoryboardLoad().Token;
            Task.Run(() => loadStoryboardAsync(workingBeatmap, token), token);
        }

        /// <summary>
        /// If on Update Thread, load next storyboard asynchronously.
        /// Otherwise, load synchronously.
        /// </summary>
        /// <param name="targetBeatmap"></param>
        /// <param name="cancellationToken">The cancellation token that can be used to cancel the task halfway</param>
        private Task loadStoryboardAsync(WorkingBeatmap targetBeatmap, CancellationToken cancellationToken)
        {
            string componentWaitBeatmap = $"wait-beatmap-{targetBeatmap.BeatmapInfo.Hash}";
            Player.ShowBusy(this, componentWaitBeatmap, LLinGenericStrings.WaitingForBeatmapToLoad(targetBeatmap));
            var variableToWaitForBeatmapLoad = targetBeatmap.Beatmap;
            Player.HideBusy(this, componentWaitBeatmap);

            if (cancellationToken.IsCancellationRequested)
                return Task.FromCanceled(cancellationToken);

            string componentWaitStoryboard = $"storyboard-load-{targetBeatmap.BeatmapInfo.Hash}";
            Player.ShowBusy(this, componentWaitStoryboard, StoryboardSupportStrings.LoadingStoryboard(targetBeatmap));
            var nextStoryboard = CreateStoryboard(targetBeatmap);
            LoadComponent(nextStoryboard);

            Schedule(() =>
            {
                Player.HideBusy(this, componentWaitStoryboard);

                if (cancellationToken.IsCancellationRequested)
                {
                    nextStoryboard.Dispose();
                    return;
                }

                onStoryboardLoaded(nextStoryboard, targetBeatmap);
            });

            return Task.CompletedTask;
        }

        private void onStoryboardLoaded(BackgroundStoryboardContainer storyboard, WorkingBeatmap parentBeatmap)
        {
            this.Add(storyboard);
            currentStoryboard = storyboard;

            storyboard.FadeIn(300, Easing.OutQuint);

            NeedToHideTriangles.Value = parentBeatmap.Storyboard.HasDrawable;
            StoryboardReplacesBackground.Value = parentBeatmap.Storyboard.ReplacesBackground;
        }
    }
}
