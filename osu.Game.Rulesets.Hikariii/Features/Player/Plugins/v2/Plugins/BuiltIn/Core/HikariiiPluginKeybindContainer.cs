using System;
using System.Collections.Generic;
using osu.Framework.Graphics;
using osu.Framework.Input.Bindings;
using osu.Game.Rulesets.Hikariii.Features.Player.Input;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.Core;

public partial class HikariiiCoreKeybindContainer : KeyBindingContainer<HikariiiRulesetAction>, IPluginKeybindContainer
{
    public override IEnumerable<IKeyBinding> DefaultKeyBindings => [];

    public void SetBindings(IEnumerable<KeyBinding> keyBindings)
    {
        if (this.LoadState != LoadState.Loaded)
            throw new Exception("The keybinding container is not loaded.");

        KeyBindings = keyBindings;
    }
}
