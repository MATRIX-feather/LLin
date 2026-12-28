using System;
using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Audio;
using osu.Framework.Audio.Sample;
using osu.Framework.Bindables;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Game.Overlays;
using osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SideBar.Tabs;
using osu.Game.Rulesets.Hikariii.Features.Player.Interfaces;
using osu.Game.Rulesets.Hikariii.Features.Player.Screens.LLin;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SideBar
{
    internal partial class PluginOptionsContainer : VisibilityContainer
    {
        [Resolved]
        private CustomColourProvider colourProvider { get; set; } = null!;

        [Resolved(CanBeNull = true)]
        private IImplementLLin? llin { get; set; }

        public readonly Dictionary<string, Drawable> Components = new();

        public OptionButtonFlow Header = null!;

        private const float duration = 400;

        public Bindable<string?> CurrentDisplay = new();

        private readonly Container<Drawable> contentContainer;

        private Sample? sampleToggle;
        private Sample? samplePopIn;
        private Sample? samplePopOut;

        private bool startFromHiddenState;
        private bool isFirstHide = true;
        private readonly Box bgBox;
        private readonly LLinBottombarPaddingIndicatorMaybe dropdown;

        [Cached]
        private OverlayColourProvider overlayColourProvider = new(OverlayColourScheme.Blue);

        public PluginOptionsContainer()
        {
            RelativeSizeAxes = Axes.Both;

            InternalChildren =
            [
                bgBox = new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = Color4.Black.Opacity(0.6f)
                },
                contentContainer = new Container
                {
                    Name = "Content",
                    RelativeSizeAxes = Axes.Both,
                    Anchor = Anchor.BottomRight,
                    Origin = Anchor.BottomRight,
                },
                dropdown = new LLinBottombarPaddingIndicatorMaybe
                {
                    RelativeSizeAxes = Axes.X,
                    Anchor = Anchor.BottomLeft,
                    Origin = Anchor.BottomLeft,
                }
            ];
        }

        [BackgroundDependencyLoader]
        private void load(AudioManager audio)
        {
            sampleToggle = audio.Samples.Get("UI/overlay-pop-in");
            samplePopIn = audio.Samples.Get("UI/overlay-pop-in");
            samplePopOut = audio.Samples.Get("UI/overlay-pop-out");

            colourProvider.HueColour.BindValueChanged(v =>
            {
                bgBox.Colour = colourProvider.Background5.Opacity(0.8f);
            }, true);

            Header.Current.BindTo(CurrentDisplay);
            CurrentDisplay.BindValueChanged(onCurrentDisplayChanged);
        }

        protected override void LoadComplete()
        {
            llin?.BottomSafeAreaPadding.BindValueChanged(this.onBottomSafeAreaChange, true);

            base.LoadComplete();
        }

        private void onCurrentDisplayChanged(ValueChangedEvent<string?> v)
        {
            string? lastDisplay = v.OldValue;
            string? nextDisplay = v.NewValue;

            if (lastDisplay != null)
            {
                Drawable? lastDrawable = GetComponent(lastDisplay);

                lastDrawable?.FadeOut(duration / 2, Easing.OutQuint)
                            ?.OnComplete(_ => contentContainer.Remove(lastDrawable, false));
            }

            if (nextDisplay == null)
            {
                if (this.State.Value != Visibility.Hidden)
                    Hide();

                return;
            }

            if (!startFromHiddenState)
                sampleToggle?.Play();

            var nextDrawable = GetComponent(nextDisplay);

            if (nextDrawable == null)
                throw new InvalidOperationException($"Unknown page '{nextDisplay}'");

            if (nextDrawable.Parent == null)
                contentContainer.Add(nextDrawable);
            else if (nextDrawable.Parent != contentContainer)
                throw new Exception($"Parent error: Going to present {nextDrawable}, but its existing parent is not the content container");

            nextDrawable.ClearTransforms();
            nextDrawable.FadeOut().Then().FadeIn(duration / 2);

            Show();
        }

        private void onBottomSafeAreaChange(ValueChangedEvent<float> v)
        {
            var contentNewPadding = new MarginPadding
            {
                Right = Header.GetRightUnavaliableSpace(),
                Left = Header.GetLeftUnavaliableSpace(),
                Top = Header.GetTopUnavaliableSpace(),
                Bottom = v.NewValue
            };

            contentContainer.TransformTo(nameof(contentContainer.Padding), contentNewPadding, duration, Easing.OutQuint);

            dropdown.ResizeHeightTo(v.NewValue, duration, Easing.OutQuint);
        }

        public void ShowComponent(string? id) => CurrentDisplay.Value = id;
        public void ShowComponentOrHide(string id) => CurrentDisplay.Value = (CurrentDisplay.Value == id ? null : id);

        public void RegisterComponent(string id, IconUsage icon, LocalisableString title, Drawable drawable)
        {
            Components[id] = drawable;
            Header.AddTab(id, icon, title);
        }

        public Drawable? GetComponent(string id) => Components.GetValueOrDefault(id);

        public override void Clear(bool disposeChildren)
        {
            Components.Clear();
            Header.Tabs.Clear(disposeChildren);
            contentContainer.Clear(disposeChildren);
        }

        public void UnregisterComponent(string id)
        {
            Components.Remove(id);

            if (CurrentDisplay.Value != id)
                return;

            contentContainer.Clear();
            Header.RemoveTab(id);
        }

        protected override void PopOut()
        {
            if (!isFirstHide)
                samplePopOut?.Play();
            else
                isFirstHide = false;

            Header.SidebarActive = false;
            Header.Hide();
            bgBox.FadeOut(duration, Easing.OutQuint);

            contentContainer.FadeOut(duration, Easing.OutQuint)
                            .MoveToX(35, duration, Easing.OutQuint);

            dropdown.FadeOut(duration, Easing.OutQuint);

            CurrentDisplay.Value = null;
        }

        protected override void PopIn()
        {
            samplePopIn?.Play();

            dropdown.FadeIn(duration, Easing.OutQuint);

            Header.SidebarActive = true;
            Header.Show();
            bgBox.FadeIn(duration, Easing.OutQuint);

            contentContainer.FadeIn(duration, Easing.OutQuint)
                            .MoveToX(0, duration, Easing.OutQuint);
        }
    }
}
