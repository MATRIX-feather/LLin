#nullable disable

using osu.Framework.Allocation;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using osu.Game.Graphics.Containers;
using osu.Game.Rulesets.Hikariii.Features.Player.Screens.LLin;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SideBar.Tabs
{
    internal partial class TabControlItem : OsuClickableContainer
    {
        private readonly Box activeBox;
        private readonly SpriteIcon iconDisplay;
        private bool isActive;

        private readonly Box flashBox;

        [Resolved]
        private CustomColourProvider colourProvider { get; set; }

        private Color4 iconActiveColor => colourProvider.ForegroundTextColor;
        private Color4 activeColor => colourProvider.AccentColor;
        private Color4 inActiveColor => colourProvider.Dark4.Opacity(0);

        public string ID { get; private set; }

        public TabControlItem(string id, IconUsage icon, LocalisableString title)
        {
            this.ID = id;
            TooltipText = title;

            Size = new Vector2(45);
            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;
            Masking = true;
            CornerRadius = 5;
            Children = new Drawable[]
            {
                activeBox = new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Anchor = Anchor.BottomLeft,
                    Origin = Anchor.BottomLeft
                },
                iconDisplay = new SpriteIcon
                {
                    Icon = icon,
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                    Size = new Vector2(18),
                    Shadow = true
                },
                flashBox = new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = Color4.White,
                    Alpha = 0,
                }
            };
        }

        protected override void LoadComplete()
        {
            colourProvider.HueColour.BindValueChanged(_ =>
            {
                activeBox.Colour = isActive ? activeColor : inActiveColor;
                iconDisplay.Colour = isActive ? iconActiveColor : Color4.White;
            }, true);

            base.LoadComplete();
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

        public void MakeActive()
        {
            isActive = true;
            activeBox.FadeColour(activeColor, 300, Easing.OutQuint);
            iconDisplay.Colour = iconActiveColor;
            iconDisplay.RotateTo(25, 150, Easing.OutQuint)
                       .Then()
                       .RotateTo(-15, 150, Easing.OutQuint)
                       .Then()
                       .RotateTo(0, 150, Easing.OutQuint);

            this.ScaleTo(1.25f, 150 * 3, Easing.OutQuint);
        }

        public void MakeInActive()
        {
            isActive = false;
            activeBox.FadeColour(inActiveColor, 300, Easing.OutQuint);
            iconDisplay.Colour = Color4.White;
            this.ScaleTo(1, 150 * 3, Easing.OutQuint);
        }
    }
}
