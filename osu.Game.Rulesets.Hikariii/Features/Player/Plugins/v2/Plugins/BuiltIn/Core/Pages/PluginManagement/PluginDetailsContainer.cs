using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Game.Graphics.Sprites;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.Core.Pages.PluginManagement;

public partial class PluginDetailsContainer : Container
{
    private OsuSpriteText idText;
    public Bindable<IHikariiiPluginProvider> Current { get; private set; } = new();

    [BackgroundDependencyLoader]
    private void load()
    {
        InternalChildren =
        [
            new Box
            {
                Colour = Color4.Black.Opacity(0.5f),
                RelativeSizeAxes = Axes.Both
            },
            idText = new OsuSpriteText
            {
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre
            }
        ];

        Current.BindValueChanged(v =>
        {
            var nowDisplaying = v.NewValue;
            var description = nowDisplaying.GetPluginDescription();

            idText.Text = $"stub {description.Name} :: {v.NewValue.GetID()}";
        });
    }
}
