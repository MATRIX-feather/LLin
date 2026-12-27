using osu.Framework.Allocation;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Game.Graphics;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.EpilepsyWarning;

public partial class WarningContainer(LocalisableString title, LocalisableString desc) : CompositeDrawable
{
    [BackgroundDependencyLoader]
    private void load()
    {
        TextFlowContainer textFlow;
        InternalChildren =
        [
            new Box
            {
                Colour = Color4.Black.Opacity(0.85f),
                RelativeSizeAxes = Axes.Both
            },
            new FillFlowContainer
            {
                RelativeSizeAxes = Axes.Both,
                Spacing = new Vector2(10),
                Direction = FillDirection.Vertical,
                Children =
                [
                    new SpriteIcon
                    {
                        Colour = Color4.Orange,
                        Size = new Vector2(64),
                        Icon = FontAwesome.Solid.ExclamationTriangle,
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre
                    },
                    textFlow = new TextFlowContainer(t =>
                    {
                        t.Font = OsuFont.GetFont(size: 32);
                    })
                    {
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                        TextAnchor = Anchor.Centre
                    }
                ]
            }
        ];

        textFlow.AddParagraph(title);
        textFlow.AddParagraph(desc);
    }
}
