using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterface;
using osu.Game.Rulesets.Hikariii.Features.Player.Interfaces.Plugins;
using osu.Game.Rulesets.Hikariii.Features.Player.Screens.LLin;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Bundled.FancyControls.Buttons
{
    public partial class BottomBarButton : CompositeDrawable, IHasTooltip
    {
        [Resolved]
        private CustomColourProvider colourProvider { get; set; }

        protected CustomColourProvider ColourProvider => colourProvider;
        protected FillFlowContainer ContentFillFlow;

        public IconUsage Icon
        {
            get => SpriteIcon.Icon;
            set => SpriteIcon.Icon = value;
        }

        public LocalisableString Title
        {
            get => SpriteText.Text;
            set => SpriteText.Text = value;
        }

        protected Box BgBox;
        private Box flashBox;

        private IconUsage emptyIcon => new();

        protected virtual Container CreateContentContainer() => new()
        {
            RelativeSizeAxes = Axes.Both,
            Anchor = Anchor.Centre,
            Origin = Anchor.Centre,
            Shear = new Vector2(-ShearStrength, 0f),
            Masking = true,
        };

        protected Container Content { get; }

        protected virtual Container CreateOuterContentContainer() => new()
        {
            Masking = true,
            Shear = new Vector2(ShearStrength, 0f),
            CornerRadius = 7,
            BorderThickness = 2,
            RelativeSizeAxes = Axes.Both,
            Anchor = Anchor.Centre,
            Origin = Anchor.Centre,
        };

        protected Container OuterContent { get; }

        public LocalisableString TooltipText { get; set; }

        protected readonly OsuSpriteText SpriteText = new OsuSpriteText
        {
            Anchor = Anchor.Centre,
            Origin = Anchor.Centre
        };

        protected SpriteIcon SpriteIcon = new SpriteIcon
        {
            Anchor = Anchor.Centre,
            Origin = Anchor.Centre,
            Size = new Vector2(13),
        };

        public readonly IFunctionProvider Provider;

        public float ShearStrength
        {
            get;
            set
            {
                field = value;
                OuterContent.Shear = new Vector2(ShearStrength, 0f);
                Content.Shear = new Vector2(-ShearStrength, 0f);
            }
        }

        public BottomBarButton(IFunctionProvider provider)
        {
            RelativeSizeAxes = Axes.Both;
            FillMode = FillMode.Fit;

            Content = CreateContentContainer();
            OuterContent = CreateOuterContentContainer();

            Icon = provider.Icon;
            SpriteText.Text = provider.Title;
            SpriteIcon.Icon = provider.Icon;
            TooltipText = provider.Description;
            //Size = provider.Size;
            Provider = provider;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            InternalChild = OuterContent;

            OuterContent.AddRange(
            [
                BgBox = new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = ColourProvider.Background3
                },
                Content,
                flashBox = new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = Color4.White,
                    Alpha = 0,
                },
                new HoverClickSounds()
            ]);

            Content.Add(ContentFillFlow = new FillFlowContainer
            {
                Margin = new MarginPadding { Left = 15, Right = 15 },
                AutoSizeAxes = Axes.X,
                RelativeSizeAxes = Axes.Y,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Spacing = new Vector2(5),
                Direction = FillDirection.Horizontal
            });

            if (!Icon.Equals(emptyIcon))
                ContentFillFlow.Add(SpriteIcon);

            if (string.IsNullOrEmpty(Title.ToString()))
                ContentFillFlow.Add(SpriteText);

            colourProvider.HueColour.BindValueChanged(_ =>
            {
                BgBox.Colour = ColourProvider.Background3;
                OuterContent.BorderColour = ColourInfo.GradientVertical(colourProvider.Background3, colourProvider.Background1);
            }, true);
        }

        protected override bool OnMouseDown(MouseDownEvent e)
        {
            var mouseSpace = ToLocalSpace(e.ScreenSpaceMousePosition);

            OuterContent.ScaleTo(0.9f, 2000, Easing.OutQuint);
            return base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseUpEvent e)
        {
            OuterContent.ScaleTo(1f, 1000, Easing.OutElastic);
            flashBox.FadeOut(1000, Easing.OutQuint);

            base.OnMouseUp(e);
        }

        protected override bool OnClick(ClickEvent e)
        {
            OnClickAnimation();
            Provider.Active();

            return true;
        }

        protected override bool OnHover(HoverEvent e)
        {
            flashBox.FadeTo(0.2f, 300);
            return base.OnHover(e);
        }

        protected override void OnHoverLost(HoverLostEvent e)
        {
            base.OnHoverLost(e);
            flashBox.FadeTo(0f, 300);
        }

        protected virtual void OnClickAnimation()
        {
            flashBox?.FadeTo(0.35f).Then().FadeTo(IsHovered ? 0.1f : 0f, 300);
        }

        public void DoFlash() => OnClickAnimation();
    }
}
