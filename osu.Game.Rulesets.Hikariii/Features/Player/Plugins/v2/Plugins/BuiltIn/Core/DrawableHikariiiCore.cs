using System;
using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Game.Rulesets.Hikariii.Features.Player.Input;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.Core;

public partial class DrawableHikariiiCore : DrawableHikariiiPlugin, IKeyBindingHandler<HikariiiRulesetAction>
{
    public override KeyBindingContainer CreateKeyBindingContainer() => new HikariiiCoreKeybindContainer();

    public event Action<HikariiiRulesetAction>? OnActionPressed;
    public event Action<string>? OnSidebarPagePressed;

    [BackgroundDependencyLoader]
    private void load(IHikariiiPluginManager globalPluginManager)
    {
        List<KeyBinding> keyBindings = [];

        foreach (var provider in globalPluginManager.GetAllPluginProviders())
            keyBindings.AddRange(globalPluginManager.GetManagedSidebarBindings(provider.Value));

        InternalChild = new SidebarPageKeyBindingContainer(keyBindings).WithChild(new SidebarPageActionHandler
        {
            Pressed = s => OnSidebarPagePressed?.Invoke(s)
        });
    }

    private partial class SidebarPageKeyBindingContainer(IEnumerable<IKeyBinding> bindings) : KeyBindingContainer<SidebarActionRecord>
    {
        public override IEnumerable<IKeyBinding> DefaultKeyBindings => bindings;
    }

    // I wish we can find a way so that we won't do this horrible hack
    private partial class SidebarPageActionHandler : Drawable, IKeyBindingHandler<SidebarActionRecord>
    {
        public Action<string>? Pressed;

        public bool OnPressed(KeyBindingPressEvent<SidebarActionRecord> e)
        {
            Pressed?.Invoke(e.Action.PluginID);
            return true;
        }

        public void OnReleased(KeyBindingReleaseEvent<SidebarActionRecord> e) { }
    }

    public bool OnPressed(KeyBindingPressEvent<HikariiiRulesetAction> e)
    {
        OnActionPressed?.Invoke(e.Action);
        return true;
    }

    public void OnReleased(KeyBindingReleaseEvent<HikariiiRulesetAction> e)
    {
    }
}
