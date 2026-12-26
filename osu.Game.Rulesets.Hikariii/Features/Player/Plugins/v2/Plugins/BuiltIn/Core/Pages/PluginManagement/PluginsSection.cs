using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Sprites;
using osu.Game.Graphics;
using osu.Game.Graphics.Containers;
using osu.Game.Graphics.Sprites;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.Core.Pages.PluginManagement
{
    internal partial class PluginsSection : CompositeDrawable
    {
        [Resolved]
        private SessionPluginManager manager { get; set; } = null!;

        [Resolved]
        private IHikariiiPluginManager globalPlugins { get; set; }

        private FillFlowContainer? placeholder;

        private FillFlowContainer pluginList = null!;
        private PluginDetailsContainer detailsDisplay = null!;

        public readonly Bindable<IHikariiiPluginProvider> Current = new();

        [BackgroundDependencyLoader]
        private void load()
        {
            RelativeSizeAxes = Axes.Both;
            Padding = new MarginPadding(10);

            InternalChildren =
            [
                placeholder = new FillFlowContainer
                {
                    AutoSizeAxes = Axes.Both,
                    Direction = FillDirection.Vertical,
                    Anchor = Anchor.TopRight,
                    Origin = Anchor.TopRight,
                    Colour = Color4.White.Opacity(0.6f),
                    Margin = new MarginPadding(40),
                    Depth = -1,
                    Children =
                    [
                        new SpriteIcon
                        {
                            Icon = FontAwesome.Solid.Boxes,
                            Size = new Vector2(60),
                            Anchor = Anchor.Centre,
                            Origin = Anchor.Centre,
                        },
                        new OsuSpriteText
                        {
                            Text = "没有插件",
                            Font = OsuFont.GetFont(size: 45, weight: FontWeight.Bold),
                            Anchor = Anchor.Centre,
                            Origin = Anchor.Centre,
                        }
                    ]
                },

                new OsuScrollContainer
                {
                    RelativeSizeAxes = Axes.Both,
                    Width = 0.3f,
                    Padding = new MarginPadding { Right = 5 },
                    Child = pluginList = new FillFlowContainer
                    {
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        Direction = FillDirection.Vertical,
                        Spacing = new Vector2(5),
                    }
                },

                detailsDisplay = new PluginDetailsContainer
                {
                    Current = { BindTarget = this.Current },
                    Padding = new MarginPadding { Left = 5 },
                    RelativeSizeAxes = Axes.Both,
                    Width = 0.7f,
                    Anchor = Anchor.TopRight,
                    Origin = Anchor.TopRight
                }
            ];

            bool hasPlugin = false;

            foreach (var pl in globalPlugins.GetAllPluginProviders())
            {
                hasPlugin = true;

                pluginList.Add(new PluginPiece(pl.Key)
                {
                    OnClicked = () => this.Current.Value = pl.Value
                });
            }

            if (!hasPlugin) return;

            placeholder.Expire();
            placeholder = null;
        }
    }
}
