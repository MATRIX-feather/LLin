using System;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.Core;

public partial class DrawableHikariiiCore : DrawableHikariiiPlugin, IKeyBindingHandler<HikariiiRulesetAction>
{
    public override KeyBindingContainer CreateKeyBindingContainer() => new HikariiiCoreKeybindContainer();

    public event Action<HikariiiRulesetAction>? OnActionPressed;
/*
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
*/
    public bool OnPressed(KeyBindingPressEvent<HikariiiRulesetAction> e)
    {
        OnActionPressed?.Invoke((HikariiiRulesetAction)e.Action);

        return true;
    }

    public void OnReleased(KeyBindingReleaseEvent<HikariiiRulesetAction> e)
    {
    }
}
