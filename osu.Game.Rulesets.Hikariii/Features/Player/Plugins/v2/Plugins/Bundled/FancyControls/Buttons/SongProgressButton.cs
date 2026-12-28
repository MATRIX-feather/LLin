using System;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Audio;
using osu.Framework.Graphics.Containers;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Hikariii.Features.Player.Interfaces;
using osu.Game.Rulesets.Hikariii.Features.Player.Interfaces.Plugins;
using osuTK;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Bundled.FancyControls.Buttons
{
    public partial class SongProgressButton : BottomBarSwitchButton
    {
        private string? timeCurrent;
        private string? timeTotal;

        [Resolved]
        private IImplementLLin mvis { get; set; } = null!;

        private DrawableTrack track => mvis.CurrentTrack;

        private string formatTime(TimeSpan timeSpan) => $"{(timeSpan < TimeSpan.Zero ? "-" : "")}{Math.Floor(timeSpan.Duration().TotalMinutes)}:{timeSpan.Duration().Seconds:D2}";

        public SongProgressButton(IToggleableFunctionProvider provider)
            : base(provider)
        {
            FillMode = FillMode.Stretch;
            RelativeSizeAxes = Axes.Y;
            AutoSizeAxes = Axes.X;
        }

        private readonly IBindable<WorkingBeatmap> beatmap = new Bindable<WorkingBeatmap>();

        protected override Container CreateOuterContentContainer()
        {
            var container = base.CreateOuterContentContainer();
            container.RelativeSizeAxes = Axes.Y;
            container.AutoSizeAxes = Axes.X;

            return container;
        }

        protected override Container CreateContentContainer()
        {
            var container = base.CreateContentContainer();
            container.RelativeSizeAxes = Axes.Y;
            container.AutoSizeAxes = Axes.X;

            return container;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            beatmap.BindTo(mvis.CurrentBeatmap);
            beatmap.BindValueChanged(v => onBeatmapChanged(v.NewValue), true);

            SpriteText.Scale = new Vector2(1.15f);
        }

        private void onBeatmapChanged(WorkingBeatmap? obj) => lastSecond = -1;

        private int lastSecond;

        protected override void Update()
        {
            base.Update();

            int currentSecond = (int)Math.Floor(track.CurrentTime / 1000.0);
            if (lastSecond == currentSecond) return;

            lastSecond = currentSecond;
            timeCurrent = formatTime(TimeSpan.FromSeconds(currentSecond));
            timeTotal = formatTime(TimeSpan.FromMilliseconds(track.Length));
            Title = $"{timeCurrent} / {timeTotal}";
        }
    }
}
