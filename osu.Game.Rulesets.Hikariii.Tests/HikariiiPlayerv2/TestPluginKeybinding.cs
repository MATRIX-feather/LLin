using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Game.Graphics.Sprites;
using osu.Game.Rulesets.Hikariii.Features.Player.Input;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Extensions;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Loader;
using osu.Game.Tests.Visual;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Hikariii.Tests.HikariiiPlayerv2;

public partial class TestPluginKeybinding : OsuTestScene
{
    protected readonly HikariiiPluginHub PluginHub = new HikariiiPluginHub();
    private FillFlowContainer keyBindFillFlow = null!;
    private HikariiiKeybindingContainer inputManager;
    private TestInputHandler keyHandler;

    private void cacheAndAdd(Drawable drawable)
    {
        Dependencies.Cache(drawable);
        Add(drawable);
    }

    [BackgroundDependencyLoader]
    private void load()
    {
        cacheAndAdd(PluginHub);
        Dependencies.CacheAs(typeof(IHikariiiPluginManager), PluginHub);
        PluginHub.LoadFrom(new HikariiiCorePluginLoader(), out _);
        PluginHub.LoadFrom(new HikariiiExternalPluginLoader(), out _);
        PluginHub.LoadFrom(new HikariiiBundledPluginLoader(), out _);
        PluginHub.AttachAudioAndFunctionbarConfigChanges();

        Child = inputManager = new HikariiiKeybindingContainer
        {
            RelativeSizeAxes = Axes.Both,
            Child = keyHandler = new TestInputHandler
            {
                RelativeSizeAxes = Axes.Both,
                Children =
                [
                    new Box
                    {
                        RelativeSizeAxes = Axes.Both,
                        Colour = Color4.DarkGreen
                    },
                    keyBindFillFlow = new FillFlowContainer
                    {
                        RelativeSizeAxes = Axes.Both,
                        Width = 0.2f,
                        Direction = FillDirection.Vertical,
                        Spacing = new Vector2(5)
                    }
                ]
            }
        };

        HikariiiCustomAction[] pluginBindings = PluginHub.GetAllPluginProviders()
                                                         .Values
                                                         .SelectMany(p => p.GetPlayerKeyBindings())
                                                         .Select(kb => new HikariiiCustomAction(kb.KeyCombination, kb.Action))
                                                         .ToArray();

        inputManager.OnLoadComplete += d =>
        {
            inputManager.SetBindings(pluginBindings);
        };
    }

    public partial class TestInputHandler : Container, IKeyBindingHandler<HikariiiCustomAction>
    {
        private readonly OsuSpriteText text;

        public TestInputHandler()
        {
            text = new OsuSpriteText
            {
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Text = @"Hikariii Plugin Keybinding",
            };
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            Add(text);
        }

        public bool OnPressed(KeyBindingPressEvent<HikariiiCustomAction> e)
        {
            switch (e.Action.Handle)
            {
                case HikariiiRulesetAction.MusicNext:
                    text.Text = "MusicNext! " + e.Action;
                    break;

                default:
                    text.Text = "Pressed: " + e.Action.Handle;
                    break;
            }

            Logging.Log("OnPressed: " + e.Action.Handle);
            return true;
        }

        public void OnReleased(KeyBindingReleaseEvent<HikariiiCustomAction> e)
        {
            text.Text = "Released: " + e.Action;
            Logging.Log("OnReleased: " + e.Action);
        }
    }
}
