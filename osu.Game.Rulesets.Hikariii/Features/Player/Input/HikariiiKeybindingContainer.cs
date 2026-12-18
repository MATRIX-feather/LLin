using System;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Graphics;
using osu.Framework.Input.Bindings;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Input;

public partial class HikariiiKeybindingContainer : KeyBindingContainer<HikariiiCustomAction>
{
    public HikariiiKeybindingContainer()
        : base(SimultaneousBindingMode.Unique, KeyCombinationMatchingMode.Modifiers)
    {
    }

    public override IEnumerable<IKeyBinding> DefaultKeyBindings { get; } = [];

    public void SetBindings(IEnumerable<HikariiiCustomAction> actions)
    {
        if (LoadState != LoadState.Loaded)
            throw new Exception("The keybinding container is not loaded.");

        var asOsuBinding = actions.Select(a => new KeyBinding(a.KeyCombination, a));
        KeyBindings = asOsuBinding;
    }
}
