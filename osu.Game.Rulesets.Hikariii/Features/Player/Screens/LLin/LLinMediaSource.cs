using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Game.Overlays;
using osu.Game.Rulesets.Hikariii.Features.Player.Interfaces;
using osu.Game.Rulesets.Hikariii.Features.SystemIntegration.Media.Source;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Screens.LLin;

public partial class LLinMediaSource : OsuMediaSource
{
    private readonly IImplementLLin llin;

    public LLinMediaSource(IImplementLLin screen)
    {
        this.llin = screen;
    }

    [Resolved]
    private MusicController musicController { get; set; } = null!;

    private readonly IBindable<bool> playPauseState = new Bindable<bool>();

    [BackgroundDependencyLoader]
    private void load()
    {
        playPauseState.BindTo(llin.PlayPauseState);
        playPauseState.BindValueChanged(v => OnPlayPauseUpdate?.Invoke(!v.NewValue), true);
    }

    public override void OnExternalNext()
    {
        llin.Next();
    }

    public override void OnExternalPrevious()
    {
        llin.Previous();
    }
}
