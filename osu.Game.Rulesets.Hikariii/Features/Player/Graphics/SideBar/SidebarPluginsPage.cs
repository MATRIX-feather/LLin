using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Game.Graphics.Containers;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SideBar.PluginsPage;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SideBar
{
    internal partial class SidebarPluginsPage : OsuScrollContainer
    {
        [BackgroundDependencyLoader]
        private void load()
        {
            ScrollbarVisible = false;
            RelativeSizeAxes = Axes.Both;

            Add(new PluginsSection());
        }
    }
}
