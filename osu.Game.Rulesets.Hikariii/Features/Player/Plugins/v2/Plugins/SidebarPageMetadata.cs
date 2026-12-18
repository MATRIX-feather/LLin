using System;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Bindings;
using osu.Framework.Localisation;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins;

public record SidebarPageMetadata(
    IconUsage icon,
    LocalisableString name,
    LocalisableString? description,
    Func<Drawable> pageFunc,
    InputKey? preferredShortcutKey);
