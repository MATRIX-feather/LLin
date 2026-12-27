using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Logging;
using osu.Framework.Screens;
using osu.Game.Beatmaps;
using osu.Game.Graphics.UserInterface;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics;
using osu.Game.Rulesets.Hikariii.Features.Player.Interfaces;
using osu.Game.Rulesets.Hikariii.Features.Player.Interfaces.Plugins;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Bundle.CloudMusic.Sidebar.Graphic;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Bundle.CloudMusic.Sidebar.Screens;
using osu.Game.Rulesets.Hikariii.Features.Player.Screens.LLin;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Bundle.CloudMusic.Sidebar
{
    public partial class LyricSidebarSectionContainer : PluginSidebarPage
    {
        private LoadingSpinner loading = null!;

        public LyricSidebarSectionContainer(string id)
            : base(id)
        {
            Icon = FontAwesome.Solid.Music;
        }

        public override IPluginFunctionProvider GetFunctionEntry()
            => new LyricFunctionProvider(this);

        [Resolved]
        private IImplementLLin mvisScreen { get; set; } = null!;

        public int BeatmapSetId;

        private ScreenStack screenStack = null!;

        private Toolbox toolbox = null!;

        [BackgroundDependencyLoader]
        private void load(CustomColourProvider provider)
        {
            Children = new Drawable[]
            {
                new FillFlowContainer
                {
                    RelativeSizeAxes = Axes.Both,
                    Direction = FillDirection.Horizontal,
                    Children = new Drawable[]
                    {
                        screenStack = new SidebarScreenStack
                        {
                            RelativeSizeAxes = Axes.Both,
                            Anchor = Anchor.TopRight,
                            Origin = Anchor.TopRight,
                            Width = 0.4f
                        },
                        toolbox = new Toolbox
                        {
                            OnBackAction = screenStack.Exit
                        }
                    }
                },
                loading = new LoadingLayer
                {
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                }
            };

            Logging.Log(level: LogLevel.Important, message: "FIXME: fix lyric sidebar plugin status detection");
            /*plugin.CurrentStatus.BindValueChanged(v =>
            {
                switch (v.NewValue)
                {
                    case LyricPlugin.Status.Finish:
                    case LyricPlugin.Status.Failed:
                        loading.Hide();
                        break;

                    default:
                        loading.Show();
                        break;
                }
            }, true);*/

            screenStack.ScreenPushed += onScreenChanged;
            screenStack.ScreenExited += onScreenChanged;
        }

        private void onScreenChanged(IScreen lastscreen, IScreen newscreen)
        {
            if (newscreen is SidebarScreen screen)
                toolbox.AddButtonRange(screen.Entries, (screen is LyricViewScreen));
        }

        protected override void LoadComplete()
        {
            //todo: FIXME port to new API
            //mvisScreen.OnBeatmapChanged(refreshBeatmap, this);
            refreshBeatmap(mvisScreen.CurrentBeatmap.Value);

            screenStack.Push(new LyricViewScreen());
            base.LoadComplete();
        }

        private void refreshBeatmap(WorkingBeatmap working)
        {
            BeatmapSetId = working.BeatmapSetInfo.OnlineID;
            toolbox.IdText = $"ID: {BeatmapSetId}";
        }
    }
}
