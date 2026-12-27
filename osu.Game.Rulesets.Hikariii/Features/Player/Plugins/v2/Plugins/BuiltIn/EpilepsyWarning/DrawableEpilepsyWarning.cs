using System.Threading;
using System.Threading.Tasks;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Game.Beatmaps;
using osu.Game.Localisation;
using osu.Game.Rulesets.Hikariii.Localisation.LLin;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.EpilepsyWarning;

public partial class DrawableEpilepsyWarning : DrawableHikariiiPlugin
{
    public override ContentLayerType ContentLayer => ContentLayerType.Foreground;

    private WarningContainer warning = null!;

    private readonly BindableBool hasEpilepsyWarning = new();

    private readonly IBindable<WorkingBeatmap> currentBeatmap = new Bindable<WorkingBeatmap>();

    [BackgroundDependencyLoader]
    private void load()
    {
        RelativeSizeAxes = Axes.Both;
        Depth = float.MinValue;

        InternalChild = warning = new WarningContainer(PlayerLoaderStrings.EpilepsyWarningTitle, PlayerLoaderStrings.EpilepsyWarningContent)
        {
            Anchor = Anchor.Centre,
            Origin = Anchor.Centre,
            Depth = -1,
            RelativeSizeAxes = Axes.Both,
            Alpha = 0
        };

        currentBeatmap.BindTo(Player.CurrentBeatmap);
        waitBeatmapAsync(Player.CurrentBeatmap.Value).Wait();
    }

    protected override void LoadComplete()
    {
        hasEpilepsyWarning.BindValueChanged(v =>
        {
            warning.FinishTransforms();

            if (v.NewValue)
                warning.FadeIn(750).Then().Delay(5000).FadeOut(2000);
            else
                warning.FadeOut(2000);
        }, true);

        currentBeatmap.BindValueChanged(v => waitAsync(v.NewValue));

        base.LoadComplete();
    }

    private CancellationTokenSource cancelLastWaiting()
    {
        cancellationTokenSource?.Cancel();
        return cancellationTokenSource = new CancellationTokenSource();
    }

    private CancellationTokenSource? cancellationTokenSource;

    private void waitAsync(WorkingBeatmap beatmap)
    {
        hasEpilepsyWarning.Value = false;
        var token = cancelLastWaiting().Token;
        Task.Run(() => waitBeatmapAsync(beatmap), token);
    }

    private Task waitBeatmapAsync(WorkingBeatmap targetBeatmap)
    {
        string componentWaitBeatmap = $"wait-beatmap-{targetBeatmap.BeatmapInfo.Hash}";
        Player.ShowBusy(this, componentWaitBeatmap, LLinGenericStrings.WaitingForBeatmapToLoad(targetBeatmap));
        var variableToWaitForBeatmapLoad = targetBeatmap.Beatmap;
        Player.HideBusy(this, componentWaitBeatmap);

        Schedule(() => hasEpilepsyWarning.Value = targetBeatmap.Beatmap.EpilepsyWarning);
        return Task.CompletedTask;
    }
}
