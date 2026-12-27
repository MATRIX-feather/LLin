using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Platform;
using osu.Game.Beatmaps;
using osu.Game.Database;
using osu.Game.Online.API;
using osu.Game.Online.Leaderboards;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Bundled.Replay.Config;
using osu.Game.Scoring;
using osu.Game.Screens.Play.Leaderboards;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Bundled.Replay;

public partial class DrawableBackgroundReplayPlugin : DrawableHikariiiPlugin
{
    public override ContentLayerType ContentLayer => ContentLayerType.Foreground;

    private ScoreManager scoreManager = null!;

    [Resolved]
    private RealmAccess realmAccess { get; set; } = null!;

    [Resolved]
    private RulesetStore rulesetStore { get; set; } = null!;

    [Resolved]
    private BeatmapManager beatmapManager { get; set; } = null!;

    [Resolved]
    private Storage storage { get; set; } = null!;

    [Resolved]
    private IAPIProvider api { get; set; } = null!;

    private LeaderboardManager leaderboardManager;

    private Drawable? displayingReplay;
    private Container contentContainer = null!;

    private readonly Bindable<AutoplayPreference> autoplayPreference = new Bindable<AutoplayPreference>();
    private readonly BindableBool onlyPassedScores = new BindableBool();

    [BackgroundDependencyLoader]
    private void load(ReplayConfigManager config)
    {
        Depth = float.MaxValue;
        RelativeSizeAxes = Axes.Both;
        InternalChild = contentContainer = new Container
        {
            RelativeSizeAxes = Axes.Both,
            Name = "Replay player container"
        };

        config.BindWith(ReplaySettings.UseAutoplay, autoplayPreference);
        config.BindWith(ReplaySettings.OnlyUsePassedScores, onlyPassedScores);

        this.scoreManager = new ScoreManager(rulesetStore, () => beatmapManager, storage, realmAccess, api);
        this.leaderboardManager = new LeaderboardManager();
        Add(leaderboardManager);

        currentBeatmap.BindTo(Player.CurrentBeatmap);
    }

    private readonly IBindable<WorkingBeatmap> currentBeatmap = new Bindable<WorkingBeatmap>();

    protected override void LoadComplete()
    {
        // We can't FetchWithCriteria when not on the update thread, thus we can't load replays along with the player :(
        currentBeatmap.BindValueChanged(v => onBeatmapChanged(v.NewValue), true);
        leaderboardManager.Scores.BindValueChanged(onScoresRefreshed, true);

        contentContainer.FadeIn(300);

        base.LoadComplete();
    }

    private void onBeatmapChanged(WorkingBeatmap beatmap)
    {
        removeCurrentReplayFromStage();

        var cr = new LeaderboardCriteria(beatmap.BeatmapInfo,
            beatmap.BeatmapInfo.Ruleset,
            BeatmapLeaderboardScope.Local,
            null);

        leaderboardManager.FetchWithCriteria(cr);
    }

    private void onScoresRefreshed(ValueChangedEvent<LeaderboardScores?> e)
    {
        var newValue = e.NewValue;
        if (newValue == null) return;

        var tokenSource = cancelLoad();
        removeCurrentReplayFromStage();

        Task.Run(() => doLoadReplay(pickScore(newValue), tokenSource.Token), tokenSource.Token);
    }

    /// <summary>
    /// Pick a score from the given <see cref="LeaderboardScores"/>
    /// </summary>
    /// <returns>A <see cref="Score"/>, null if none found.</returns>
    private Score? pickScore(LeaderboardScores scores)
    {
        var targetBeatmap = currentBeatmap.Value;

        // Cannot use ScoreInfo.Passed here since false positives exist
        Score? targetScore = scores.AllScores.Select(scoreInfo => scoreManager.GetScore(scoreInfo))
                                   .FirstOrDefault(score => !onlyPassedScores.Value || score?.ScoreInfo.Rank != ScoreRank.F);

        if (targetScore == null) return null;

        // Prevent selecting scores that does not match the current beatmap
        if (!targetScore.ScoreInfo.BeatmapInfo?.Equals(targetBeatmap?.BeatmapInfo ?? null) ?? false)
            return null;

        return targetScore;
    }

    /// <summary>
    /// Remove the current playing replay from the stage.
    /// </summary>
    private void removeCurrentReplayFromStage()
    {
        var currentReplay = this.displayingReplay;

        if (currentReplay == null)
            return;

        currentReplay.Hide();
        currentReplay.Expire();

        displayingReplay = null;
    }

    public override bool HasExitAnimation => true;

    public override void PlayExit()
    {
        cancelLoad();
        contentContainer.FadeOut(300);

        base.PlayExit();
    }

    private CancellationTokenSource? replayLoadingCancellationTokenSource;

    private CancellationTokenSource cancelLoad()
    {
        replayLoadingCancellationTokenSource?.Cancel();
        return replayLoadingCancellationTokenSource = new CancellationTokenSource();
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="viewingScore">The score to view, leave null for autoplay for the current beatmap</param>
    /// <param name="cancellationToken">The cancellation token that can be used to cancel the task halfway</param>
    private Task doLoadReplay(Score? viewingScore, CancellationToken cancellationToken)
    {
        var targetBeatmap = currentBeatmap.Value;

        if ((autoplayPreference.Value is AutoplayPreference.AsAlternative && viewingScore == null)
            || autoplayPreference.Value is AutoplayPreference.Always)
        {
            viewingScore = tryAutoMod(targetBeatmap);
        }

        if (viewingScore == null)
            return Task.CompletedTask;

        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled(cancellationToken);

        string componentReplay = $"replay-{targetBeatmap.BeatmapInfo.Hash}";
        Player.ShowBusy(this, componentReplay, $"Loading replay for: {targetBeatmap.Metadata.Title}");

        var replayContainer = new ReplayContainer(viewingScore)
        {
            RelativeSizeAxes = Axes.Both
        };

        LoadComponent(replayContainer);

        Schedule(() =>
        {
            Player.HideBusy(this, componentReplay);

            if (cancellationToken.IsCancellationRequested)
            {
                replayContainer.Dispose();
                return;
            }

            this.displayingReplay = replayContainer;
            contentContainer.Add(replayContainer);
            replayContainer.Show();
        });

        return Task.CompletedTask;
    }

    private Score? tryAutoMod(WorkingBeatmap workingBeatmap)
    {
        if (!workingBeatmap.BeatmapInfo.Ruleset.Available)
            return null;

        var ruleset = workingBeatmap.BeatmapInfo.Ruleset.CreateInstance();
        var autoPlay = ruleset.GetAutoplayMod();

        Player.ShowBusy(this, $"automod-{workingBeatmap.BeatmapInfo.Hash}", $"Creating autoplay for: {workingBeatmap.Metadata.Title}");
        var playableBeatmap = workingBeatmap.GetPlayableBeatmap(ruleset.RulesetInfo);

        // Using `autoPlay?.CreateScoreFromReplayData(workingBeatmap.Beatmap, []);` would produce a replay with invalid BeatmapInfo, why?
        var replay = autoPlay?.CreateReplayData(playableBeatmap, []);
        Player.HideBusy(this, $"automod-{workingBeatmap.BeatmapInfo.Hash}");

        if (replay == null)
            return null;

        return new Score
        {
            Replay = replay.Replay,
            ScoreInfo = new ScoreInfo(playableBeatmap.BeatmapInfo, ruleset.RulesetInfo)
            {
                Date = DateTimeOffset.Now
            }
        };
    }
}
