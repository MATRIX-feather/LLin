using System;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Rulesets.Hikariii.Features.Player.Interfaces.Plugins;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Bundled.FancyControls.Buttons;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Bundled.FancyControls
{
    internal partial class DrawableFancyControls : DrawableHikariiiPlugin, IFunctionBarProvider
    {
        private readonly FillFlowContainer<BottomBarButton> leftContent;
        private readonly FillFlowContainer<BottomBarButton> centreContent;
        private readonly FillFlowContainer<BottomBarButton> rightContent;
        private readonly FillFlowContainer<BottomBarButton> floatingContent;

        private readonly SongProgressBar progressBar;
        private readonly Container contentContainer;

        public override ContentLayerType ContentLayer => ContentLayerType.Overlay;

        private const float button_height_small = 30f;
        private const float button_height_large = button_height_small * 1.25f;

        public DrawableFancyControls()
        {
            Name = "底栏";
            Depth = -1;

            Anchor = Anchor.BottomCentre;
            Origin = Anchor.BottomCentre;
            RelativeSizeAxes = Axes.Both;

            InternalChildren =
            [
                contentContainer = new Container
                {
                    Anchor = Anchor.BottomCentre,
                    Origin = Anchor.BottomCentre,
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Margin = new MarginPadding { Bottom = 10 },
                    Padding = new MarginPadding { Horizontal = 5 },
                    Children =
                    [
                        leftContent = new FillFlowContainer<BottomBarButton>
                        {
                            Name = "Left Container",
                            Anchor = Anchor.BottomLeft,
                            Origin = Anchor.BottomLeft,
                            RelativeSizeAxes = Axes.X,
                            Height = button_height_small,
                            Spacing = new Vector2(5)
                        },
                        centreContent = new FillFlowContainer<BottomBarButton>
                        {
                            Name = "Centre Container",
                            Anchor = Anchor.BottomCentre,
                            Origin = Anchor.BottomCentre,
                            RelativeSizeAxes = Axes.X,
                            Height = button_height_large,
                            Spacing = new Vector2(2.5f)
                        },
                        rightContent = new FillFlowContainer<BottomBarButton>
                        {
                            Name = "Right Container",
                            Anchor = Anchor.BottomRight,
                            Origin = Anchor.BottomRight,
                            RelativeSizeAxes = Axes.X,
                            Height = button_height_small,
                            Spacing = new Vector2(5)
                        }
                    ]
                },
                floatingContent = new FillFlowContainer<BottomBarButton>
                {
                    Name = "Plugin Entries Container",
                    Anchor = Anchor.BottomCentre,
                    Origin = Anchor.BottomCentre,
                    RelativeSizeAxes = Axes.X,
                    Height = button_height_small,
                    Spacing = new Vector2(5),
                    Margin = new MarginPadding { Bottom = (button_height_large + contentContainer.Margin.Bottom) + 5 },
                    Alpha = 0
                },
                progressBar = new SongProgressBar()
            ];
        }

        private readonly IBindable<bool> playerIdle = new Bindable<bool>();

        [BackgroundDependencyLoader]
        private void load()
        {
            playerIdle.BindTo(Player.IdleState);
            playerIdle.BindValueChanged(v => idleStateChanged(v.NewValue));

            progressBar.OnSeek = target =>
            {
                if (!LLin.SeekTo(target))
                    progressBar.FlashColour(Color4.Red, 1000, Easing.OutQuint);
            };

            // todo: FIXME figure out why Show() is not called, see LLinScreen#tryMakeActive()
            setSafeAreaModifier("base_container", button_height_large + contentContainer.Margin.Bottom);
        }

        private void idleStateChanged(bool isIdle)
        {
            if (isIdle) Hide();
            else Show();
        }

        protected override void Update()
        {
            progressBar.CurrentTime = LLin!.CurrentTrack.CurrentTime;
            progressBar.EndTime = LLin.CurrentTrack.Length;

            base.Update();
        }

        public override void Show()
        {
            contentContainer.MoveToY(0, 300, Easing.OutQuint)
                            .OnComplete(_ => setSafeAreaModifier("base_container", button_height_large + contentContainer.Margin.Bottom));

            floatingContent.MoveToY(0, 300, Easing.OutQuint);

            progressBar.MoveToY(0, 300, Easing.OutQuint);
        }

        public override void Hide()
        {
            contentContainer.MoveToY(floatingContent.Margin.Bottom - 5, 300, Easing.OutQuint);
            floatingContent.MoveToY(floatingContent.Margin.Bottom - 5, 300, Easing.OutQuint);

            progressBar.MoveToY(4f, 300, Easing.OutQuint);

            setSafeAreaModifier("base_container", 0f);
        }

        private void setSafeAreaModifier(string name, float amount)
        {
            if (amount > 0f)
                safeAreaModifiers[name] = amount;
            else
                safeAreaModifiers.Remove(name);

            updatePlayerSafeArea();
        }

        private readonly Dictionary<string, float> safeAreaModifiers = new();

        private void updatePlayerSafeArea()
        {
            float total = safeAreaModifiers.Values.Sum();

            Logging.Log($"SUM {total}");
            foreach (var safeAreaModifier in safeAreaModifiers)
            {
                Logging.Log($"SUM -- K {safeAreaModifier.Key} -- V {safeAreaModifier.Value}");
            }

            if (total <= 0f)
                Player.RemoveBottomSafeArea(this);
            else
                Player.AddBottomSafeArea(this, total + 15);
        }

        public bool OkForHide() => !IsHovered;

        private void checkForPluginControls(IFunctionProvider provider)
        {
            if (provider is IPluginFunctionProvider pluginFunctionProvider)
                pluginButtons.Add(pluginFunctionProvider);
        }

        public bool AddFunctionControl(IFunctionProvider provider)
        {
            checkForPluginControls(provider);

            var button = provider is IToggleableFunctionProvider functionProvider
                ? new BottomBarSwitchButton(functionProvider)
                : new BottomBarButton(provider);

            switch (provider.Type)
            {
                case FunctionType.Audio:
                    button.ShearStrength = 0.1f;
                    button.Anchor = Anchor.BottomCentre;
                    button.Origin = Anchor.BottomCentre;
                    button.FillAspectRatio = 1.35f;
                    centreContent.Add(button);
                    break;

                case FunctionType.Base:
                    button.Anchor = Anchor.BottomLeft;
                    button.Origin = Anchor.BottomLeft;
                    leftContent.Add(button);
                    break;

                case FunctionType.Misc:
                    button.Anchor = Anchor.BottomRight;
                    button.Origin = Anchor.BottomRight;
                    rightContent.Add(button);
                    break;

                case FunctionType.Plugin:
                    button.Anchor = Anchor.BottomCentre;
                    button.Origin = Anchor.BottomCentre;
                    floatingContent.Add(button);
                    break;

                case FunctionType.ProgressDisplay:
                    button.Dispose();

                    var newButton = new SongProgressButton((IToggleableFunctionProvider)provider)
                    {
                        ShearStrength = 0.1f
                    };

                    newButton.Anchor = Anchor.BottomCentre;
                    newButton.Origin = Anchor.BottomCentre;
                    centreContent.Add(newButton);
                    break;

                default:
                    throw new InvalidOperationException("???");
            }

            provider.OnActive = success =>
            {
                if (!success) button.FlashColour(Color4.Red, 1000, Easing.OutQuint);
                else button.DoFlash();
            };

            return true;
        }

        public bool AddFunctionControls(List<IFunctionProvider> providers)
        {
            foreach (var provider in providers)
            {
                AddFunctionControl(provider);
            }

            return true;
        }

        public bool SetFunctionControls(List<IFunctionProvider> providers)
        {
            leftContent.Clear();
            centreContent.Clear();
            rightContent.Clear();
            floatingContent.Clear();

            return AddFunctionControls(providers);
        }

        private readonly List<IPluginFunctionProvider> pluginButtons = new List<IPluginFunctionProvider>();

        public void Remove(IFunctionProvider provider)
        {
            BottomBarButton? target;

            switch (provider.Type)
            {
                case FunctionType.ProgressDisplay:
                case FunctionType.Audio:
                    target = centreContent.FirstOrDefault(b => b.Provider == provider);
                    break;

                case FunctionType.Base:
                    target = leftContent.FirstOrDefault(b => b.Provider == provider);
                    break;

                case FunctionType.Misc:
                    target = rightContent.FirstOrDefault(b => b.Provider == provider);
                    break;

                case FunctionType.Plugin:
                    target = floatingContent.FirstOrDefault(b => b.Provider == provider);
                    break;

                default:
                    throw new InvalidOperationException("???");
            }

            if (target != null)
            {
                target.Expire();

                if (provider is IPluginFunctionProvider pluginFunctionProvider)
                    pluginButtons.Remove(pluginFunctionProvider);
            }
            else
                throw new ButtonNotFoundException(provider);
        }

        public void ShowFunctionControl()
        {
            floatingContent.FadeIn(500, Easing.OutQuint);
            setSafeAreaModifier("floating", floatingContent.Height);
        }

        public void HideFunctionControl()
        {
            setSafeAreaModifier("floating", 0);

            floatingContent.FadeOut(500, Easing.OutQuint);
        }

        public List<IPluginFunctionProvider> GetAllPluginFunctionButton() => pluginButtons;

        public class ButtonNotFoundException : Exception
        {
            public ButtonNotFoundException(IFunctionProvider provider)
                : base($"无法找到与{provider.ToString()}对应的按钮")
            {
            }
        }
    }
}
