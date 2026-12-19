using System;
using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Framework.Platform;
using osu.Game.Graphics.Sprites;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SettingsItems;
using osu.Game.Rulesets.Hikariii.Features.Player.Input;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Config;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Config;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Hikariii.Tests.HikariiiPlayerv2.test
{
    public class TestProviderA : IHikariiiPluginProvider
    {
        public string GetID() => "test-a";

        public IPluginConfigManager CreatePluginConfig(Storage storageAccess)
        {
            return new DummyPluginConfigManager();
        }

        public Type GetPluginConfigType()
        {
            return typeof(DummyPluginConfigManager);
        }

        public PluginDescription GetPluginDescription() => new("NameA", "DescriptionA", ["author1", "author2"]);

        public DrawableHikariiiPlugin CreateDrawablePlugin()
        {
            return new DrawableTestA();
        }

        public SettingsEntry[] GetSettingsEntries(IPluginConfigManager config) => [];

        public KeyBinding[] GetPlayerKeyBindings() =>
        [
            new(InputKey.A, TestAKeys.ActionA),
            new(InputKey.S, TestAKeys.ActionB)
        ];
    }

    public enum TestAKeys
    {
        ActionA,
        ActionB
    }

    public partial class DrawableTestA : DrawableHikariiiPlugin<TestAKeys>
    {
        private OsuSpriteText text;
        public override ContentLayerType ContentLayer => ContentLayerType.Foreground;

        [BackgroundDependencyLoader]
        private void load()
        {
            RelativeSizeAxes = Axes.Both;
            Size = new Vector2(0.1f, 0.1f);

            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;

            Scale = new Vector2(0);

            Children =
            [
                new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = Color4.Black
                },
                text = new OsuSpriteText
                {
                    Text = "DrawableA!",
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre
                }
            ];
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            this.FadeInFromZero(300)
                .ScaleTo(new Vector2(1f), 300, Easing.OutQuint);
        }

        public override bool HasExitAnimation => true;

        public override void PlayExit()
        {
            base.PlayExit();

            this.FadeOut(300)
                .ScaleTo(new Vector2(0.6f), 300, Easing.OutQuint);
        }

        public override bool OnPressed(KeyBindingPressEvent<TestAKeys> e)
        {
            text.Text = $"Pressed: {e.Action}";
            return true;
        }

        public override void OnReleased(KeyBindingReleaseEvent<TestAKeys> e)
        {
            text.Text = $"Released: {e.Action}";
        }

        public override KeyBindingContainer CreateKeyBindingContainer()
            => new TestAKeybindContainer();
    }

    public partial class TestAKeybindContainer : KeyBindingContainer<TestAKeys>
    {
        public override IEnumerable<IKeyBinding> DefaultKeyBindings { get; } =
        [
            new KeyBinding(InputKey.A, TestAKeys.ActionA),
            new KeyBinding(InputKey.S, TestAKeys.ActionB),
        ];
    }
}
