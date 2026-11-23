using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Localisation;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterface;
using osu.Game.Rulesets.Hikariii.Features.Player.Screens.LLin;
using osu.Game.Rulesets.Hikariii.Localisation.LLin;
using osuTK;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Graphics;

public partial class BusyIndicator : CompositeDrawable
{
    private Box backgroundBox = null!;
    private FillFlowContainer contentFillFlow = null!;
    private LoadingSpinner loadingSpinner = null!;
    protected OsuSpriteText ComponentName = null!;
    protected TextFlowContainer ContentDescription = null!;

    [Resolved]
    private CustomColourProvider colourProvider { get; set; } = null!;

    [BackgroundDependencyLoader]
    private void load()
    {
        AutoSizeAxes = Axes.Both;
        AutoSizeDuration = 300;
        AutoSizeEasing = Easing.OutQuint;

        Masking = true;

        CornerRadius = 16;
        BorderThickness = 6;

        InternalChildren =
        [
            backgroundBox = new Box
            {
                RelativeSizeAxes = Axes.Both,
            },
            contentFillFlow = new FillFlowContainer
            {
                AutoSizeAxes = Axes.Both,
                Direction = FillDirection.Vertical,
                Spacing = new Vector2(5),
                Padding = new MarginPadding(16),

                Anchor = Anchor.TopCentre,
                Origin = Anchor.TopCentre,

                Children =
                [
                    loadingSpinner = new LoadingSpinner(true)
                    {
                        Anchor = Anchor.TopCentre,
                        Origin = Anchor.TopCentre,
                    },
                    ComponentName = new TruncatingSpriteText
                    {
                        Anchor = Anchor.TopCentre,
                        Origin = Anchor.TopCentre,
                        Text = "componentName",
                        Font = OsuFont.GetFont(weight: FontWeight.Bold, size: 18),
                        MaxWidth = 400
                    },
                    ContentDescription = new TextFlowContainer(s => s.Font = OsuFont.GetFont(size: 16))
                    {
                        Anchor = Anchor.TopCentre,
                        Origin = Anchor.TopCentre,

                        AutoSizeAxes = Axes.Both,
                        MaximumSize = new Vector2(400, 200),

                        Text = "placeholder"
                    }
                ]
            }
        ];

        colourProvider.HueColour.BindValueChanged(this.updateColor, true);
    }

    public virtual void UpdateText(LocalisableString componentName, LocalisableString contentDescription)
    {
        this.ComponentName.Text = LLinBaseStrings.ComponentLoading(componentName);
        this.ContentDescription.Text = contentDescription;
    }

    public override void Hide()
    {
        contentFillFlow.AutoSizeAxes = Axes.None;
        contentFillFlow.Size = new Vector2(0);
        this.FadeOut(300, Easing.OutQuint);
    }

    public override void Show()
    {
        contentFillFlow.Size = new Vector2(1);
        contentFillFlow.AutoSizeAxes = Axes.Both;
        this.FadeIn(300, Easing.OutQuint);
    }

    private void updateColor(ValueChangedEvent<float> obj)
    {
        backgroundBox.Colour = colourProvider.Background6;

        BorderColour = ColourInfo.GradientVertical(
            colourProvider.Background5,
            colourProvider.Background4
        );
    }

    protected override void LoadComplete()
    {
        loadingSpinner.Show();
    }
}
