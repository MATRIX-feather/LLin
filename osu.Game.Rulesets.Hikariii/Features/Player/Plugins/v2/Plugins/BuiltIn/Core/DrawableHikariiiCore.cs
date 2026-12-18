using System;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Game.Rulesets.Hikariii.Features.Player.Input;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.Core;

public partial class DrawableHikariiiCore : DrawableHikariiiPlugin<HikariiiRulesetAction>
{
    public event Action<HikariiiRulesetAction>? OnActionPressed;

    [BackgroundDependencyLoader]
    private void load()
    {
        InternalChild = new InputHandle();
    }

    // I wish we can find a way so that we won't do this horrible hack
    private partial class InputHandle : Drawable, IKeyBindingHandler<HikariiiCustomAction>
    {
        public bool OnPressed(KeyBindingPressEvent<HikariiiCustomAction> e)
        {
            if (e.Action.Handle is not HikariiiGeneratedAction hikariiiGeneratedAction)
                return false;

            hikariiiGeneratedAction.Action?.Invoke();
            return true;
        }

        public void OnReleased(KeyBindingReleaseEvent<HikariiiCustomAction> e)
        {
        }
    }

    protected override bool OnPressed(KeyBindingPressEvent<HikariiiRulesetAction> e)
    {
        OnActionPressed?.Invoke((HikariiiRulesetAction)e.Action);

        return true;
    }

    protected override void OnReleased(KeyBindingReleaseEvent<HikariiiRulesetAction> e)
    {
    }
}
