using System;
using osu.Framework.Allocation;
using osu.Framework.Graphics.Containers;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Game.Rulesets.Hikariii.Features.Player.Interfaces;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins
{
    public abstract partial class DrawableHikariiiPlugin<TKeybind> : DrawableHikariiiPlugin, IKeyBindingHandler<TKeybind>
        where TKeybind : struct
    {
        /// <summary>
        /// See <see cref="IKeyBindingHandler"/>
        /// </summary>
        /// <returns>True if this plugin handled the input.</returns>
        public abstract bool OnPressed(KeyBindingPressEvent<TKeybind> e);

        public abstract void OnReleased(KeyBindingReleaseEvent<TKeybind> e);
    }

    public abstract partial class DrawableHikariiiPlugin : Container
    {
        public virtual KeyBindingContainer? CreateKeyBindingContainer() => null;

        /// <summary>
        ///
        /// </summary>
        public virtual ContentLayerType ContentLayer => ContentLayerType.Foreground;

        [Resolved]
        private IImplementLLin llin { get; set; } = null!;

        [Obsolete("Only for migrating old plugins to the new form, use Player instead")]
        protected IImplementLLin LLin => llin;

        protected IImplementLLin Player => llin;

        /// <summary>
        /// true if this plugin has an exit animation, otherwise false.
        /// </summary>
        public virtual bool HasExitAnimation => false;

        /// <summary>
        /// Play exit animation within 3 seconds.
        /// If <see cref="HasExitAnimation"/> is set to false, this will be ignored.
        /// </summary>
        public virtual void PlayExit()
        {
        }
    }

    public enum ContentLayerType
    {
        Background,
        Foreground,

        /// <summary>
        /// Currently not supported
        /// </summary>
        Overlay
    }
}
