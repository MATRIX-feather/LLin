using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics;
using osu.Game.Rulesets.Hikariii.Features.Player.Screens.LLin;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Hikariii.Tests.HikariiiPlayerv2;

public partial class TestMultiBusyIndicator : OsuTestScene
{
    private CustomColourProvider colorProvider;

    private MultiBusyIndicator indicator;

    [BackgroundDependencyLoader]
    private void load()
    {
        Dependencies.Cache(colorProvider = new CustomColourProvider());
        Dependencies.Cache(new OverlayColourProvider(OverlayColourScheme.Aquamarine));
        Add(indicator = new MultiBusyIndicator()
        {
            Anchor = Anchor.TopCentre,
            Origin = Anchor.TopCentre,
            Margin = new MarginPadding(12),
        });

        FormTextBox nameTextBox, descriptionTextBox, idTextBox;
        Add(new FillFlowContainer
        {
            AutoSizeAxes = Axes.Y,
            Width = 200,
            Direction = FillDirection.Vertical,

            Children =
            [
                idTextBox = new FormTextBox
                {
                    PlaceholderText = "ID"
                },
                nameTextBox = new FormTextBox(),
                descriptionTextBox = new FormTextBox(),
                new FormButton.Button
                {
                    Width = 60,
                    Text = "Put!",
                    Action = () =>
                    {
                        indicator.PutBusy(idTextBox.Current.Value ?? "~nil", nameTextBox.Current.Value ?? "~nil", descriptionTextBox.Current.Value ?? "~nil");
                    }
                }
            ],
        });

        FormTextBox rmIdBox;
        Add(new FillFlowContainer
        {
            AutoSizeAxes = Axes.Y,
            Width = 200,
            Direction = FillDirection.Vertical,

            Y = 500,
            Children =
            [
                rmIdBox = new FormTextBox(),
                new FormButton.Button
                {
                    Width = 60,
                    Text = "Remove!",
                    Action = () =>
                    {
                        indicator.RemoveBusy(rmIdBox.Current.Value ?? "~nil");
                    }
                }
            ]
        });

        AddSliderStep("Hue", 0, 360, 127, h => colorProvider.HueColour.Value = h);
        AddStep("Toggle Visibility", () =>
        {
            if (indicator.IsPresent)
                indicator.Hide();
            else
                indicator.Show();
        });
        AddStep("Put multi", () =>
        {
            indicator.PutBusy("s1", "s1C", "s1D");
            indicator.PutBusy("s2", "s2C", "s2D");
            indicator.PutBusy("s3", "s3C", "s3D");
        });
    }

    private void addForm()
    {
    }

    private void submitNameAndDescription()
    {
    }

    private void cacheAndAdd(Drawable drawable)
    {
        Dependencies.Cache(drawable);
        Add(drawable);
    }
}
