using System;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Game.Graphics.Containers;
using osu.Game.Rulesets.Hikariii.Features.Player.Interfaces.Plugins;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.BuiltinControlBar;

public partial class DrawableBuiltinControls : DrawableHikariiiPlugin, IFunctionBarProvider
{
    public bool OkForHide() => IsHovered;

    private readonly FillFlowContainer<SimpleBarButton> contentContainer;

    private readonly List<IPluginFunctionProvider> pluginButtons = new List<IPluginFunctionProvider>();
    private readonly Box idleIndicator;
    private readonly Box hideIndicator;

    public override ContentLayerType ContentLayer => ContentLayerType.Overlay;

    public DrawableBuiltinControls()
    {
        Height = 40;
        RelativeSizeAxes = Axes.X;

        Anchor = Origin = Anchor.BottomCentre;

        InternalChildren = new Drawable[]
        {
            new Box
            {
                RelativeSizeAxes = Axes.Both,
                Colour = Color4Extensions.FromHex("#2d353f")
            },
            new OsuScrollContainer(Direction.Horizontal)
            {
                RelativeSizeAxes = Axes.Both,
                ScrollbarVisible = false,
                Child = contentContainer = new FillFlowContainer<SimpleBarButton>
                {
                    AutoSizeAxes = Axes.X,
                    RelativeSizeAxes = Axes.Y,
                    Spacing = new Vector2(5)
                }
            },
            idleIndicator = new Box
            {
                Width = 5,
                RelativeSizeAxes = Axes.Y,
                Anchor = Anchor.TopRight,
                Origin = Anchor.TopRight,
                Colour = Color4.Gold
            },
            hideIndicator = new Box
            {
                Width = 5,
                RelativeSizeAxes = Axes.Y,
                Anchor = Anchor.TopRight,
                Origin = Anchor.TopRight,
                Colour = Color4Extensions.FromHex("#365960"),
                Margin = new MarginPadding { Right = 5 }
            }
        };
    }

    public override void Show()
    {
        Player?.AddBottomSafeArea(this, this.Height);
        base.Show();
    }

    private readonly IBindable<bool> playerIdle = new Bindable<bool>();
    private readonly IBindable<PlayerVisibility> playerVisibility = new Bindable<PlayerVisibility>();

    [BackgroundDependencyLoader]
    private void load()
    {
        playerIdle.BindTo(Player.PlayerIdle);
        playerVisibility.BindTo(Player.Visibility);

        playerIdle.BindValueChanged(v => idleStateChanged(v.NewValue));
        playerVisibility.BindValueChanged(v => playerStateChanged(v.NewValue));
    }

    private void playerStateChanged(PlayerVisibility newState)
    {
        if (newState == PlayerVisibility.Visible)
            resumeFromIdle();
    }

    private void resumeFromIdle()
    {
        hideIndicator.FadeOut(300, Easing.OutQuint);
    }

    private void idleStateChanged(bool isIdle)
    {
        if (isIdle)
            hideIndicator.FadeIn(300, Easing.OutQuint);
    }

    public bool AddFunctionControl(IFunctionProvider provider)
    {
        SimpleBarButton button;

        if (provider is IToggleableFunctionProvider toggleableFunctionProvider)
            button = new ToggleableBarButton(toggleableFunctionProvider);
        else
            button = new SimpleBarButton(provider);

        switch (provider.Type)
        {
            case FunctionType.ProgressDisplay:
                button.Dispose();
                contentContainer.Add(new SongProgressButton((IToggleableFunctionProvider)provider));
                break;

            default:
                contentContainer.Add(button);
                break;
        }

        provider.OnActive = b =>
        {
            if (!b) button.FlashColour(Color4.Red, 1000, Easing.OutQuint);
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
        contentContainer.Clear();

        return AddFunctionControls(providers);
    }

    public void Remove(IFunctionProvider provider)
    {
        var target = contentContainer.FirstOrDefault(b => b.Provider == provider);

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
        idleIndicator.FlashColour(Color4.Green, 500);
    }

    public void HideFunctionControl()
    {
        idleIndicator.FlashColour(Color4.Aqua, 500);
    }

    public List<IPluginFunctionProvider> GetAllPluginFunctionButton() => pluginButtons;

    public Action? OnDisable { get; set; }

    public class ButtonNotFoundException : Exception
    {
        public ButtonNotFoundException(IFunctionProvider provider)
            : base($"无法找到与{provider.ToString()}对应的按钮")
        {
        }
    }
}
