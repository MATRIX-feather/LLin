using System;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osuTK.Input;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins;

public record SidebarPageMetadata(
    IconUsage icon,
    LocalisableString name,
    LocalisableString? description,
    Func<Drawable> pageFunc,
    Key? preferredShortcutKey);
