using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Localisation;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Bundled.Collection.Sidebar
{
    public partial class TooltipContainer : Container, IHasTooltip
    {
        public LocalisableString TooltipText { get; set; }
    }
}
