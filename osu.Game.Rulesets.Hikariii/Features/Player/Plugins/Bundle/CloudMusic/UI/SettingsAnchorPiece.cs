using System.Linq;
using osu.Framework.Extensions;
using osu.Framework.Graphics;
using osu.Framework.Localisation;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.Core.Pages.Settings.Items;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Bundle.CloudMusic.UI
{
    public partial class SettingsAnchorPiece : SettingsListPiece<Anchor>
    {
        public SettingsAnchorPiece()
        {
            var anchorArray = new[]
            {
                Anchor.TopLeft,
                Anchor.TopCentre,
                Anchor.TopRight,
                Anchor.CentreLeft,
                Anchor.Centre,
                Anchor.CentreRight,
                Anchor.BottomLeft,
                Anchor.BottomCentre,
                Anchor.BottomRight,
            };

            Values = anchorArray.ToList();
        }

        protected override LocalisableString GetValueText(Anchor newValue) => newValue.GetLocalisableDescription();
    }
}
