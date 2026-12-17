using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics;
using osu.Game.Rulesets.Hikariii.Features.Player.Screens.LLin;
using osu.Game.Tests.Visual;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Hikariii.Tests.HikariiiPlayerv2;

public partial class TestBusyIndicator : OsuTestScene
{
    private CustomColourProvider colorProvider;

    private string name;
    private string description;
    private BusyIndicator indicator;

    [BackgroundDependencyLoader]
    private void load()
    {
        Dependencies.Cache(colorProvider = new CustomColourProvider());
        Dependencies.Cache(new OverlayColourProvider(OverlayColourScheme.Aquamarine));
        Add(indicator = new BusyIndicator()
        {
            Anchor = Anchor.TopCentre,
            Origin = Anchor.TopCentre,
            Margin = new MarginPadding(12),
        });

        FormTextBox nameTextBox, descriptionTextBox;
        Add(new FillFlowContainer
        {
            AutoSizeAxes = Axes.Y,
            Width = 200,
            Direction = FillDirection.Vertical,

            Children =
            [
                nameTextBox = new FormTextBox(),
                descriptionTextBox = new FormTextBox()
            ],
        });

        nameTextBox.OnCommit += (sender, args) =>
        {
            name = sender.Text;
            submitNameAndDescription();
        };

        descriptionTextBox.OnCommit += (sender, args) =>
        {
            description = sender.Text;
            submitNameAndDescription();
        };

        AddSliderStep("Hue", 0, 360, 127, h => colorProvider.HueColour.Value = h);
        AddStep("Toggle Visibility", () =>
        {
            if (indicator.State.Value == Visibility.Visible)
                indicator.Hide();
            else
                indicator.Show();
        });
    }

    private void submitNameAndDescription()
    {
        indicator.UpdateText(name ?? "~nil", description ?? "~nil");
    }

    private void cacheAndAdd(Drawable drawable)
    {
        Dependencies.Cache(drawable);
        Add(drawable);
    }
}
