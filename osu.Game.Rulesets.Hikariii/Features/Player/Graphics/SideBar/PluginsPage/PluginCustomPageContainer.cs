using System;
using System.Threading;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Game.Online.Placeholders;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.Config;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Extensions;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins;
using osuTK;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Graphics.SideBar.PluginsPage;

public partial class PluginCustomPageContainer(string pluginID, Func<Drawable> pluginPageProvider) : CompositeDrawable, ISidebarContent
{
    [Resolved]
    private SessionPluginManager sessionPluginManager { get; set; } = null!;

    private NestedPageContainer? pageContainer;

    public Drawable? DisplayingPage => pageContainer?.DisplayingPage;

    private ClickablePlaceholder placeholder = null!;

    [BackgroundDependencyLoader]
    private void load()
    {
        RelativeSizeAxes = Axes.Both;

        InternalChild = placeholder = new ClickablePlaceholder("请先启用该插件!", FontAwesome.Solid.Plug)
        {
            Anchor = Anchor.Centre,
            Origin = Anchor.Centre,
            Action = () => sessionPluginManager.EnablePlugin(pluginID),
            Scale = new Vector2(1.25f)
        };

        sessionPluginManager.GetPluginStateBindable(pluginID).BindValueChanged(e =>
        {
            if (e.NewValue) onPluginEnabled();
            else onPluginDisabled();
        }, true);
    }

    private CancellationTokenSource? cancellationTokenSource;

    private void onPluginEnabled()
    {
        cancellationTokenSource?.Cancel();
        cancellationTokenSource = new CancellationTokenSource();

        this.LoadComponentAsync(new NestedPageContainer(pluginID, pluginPageProvider)
        {
            Depth = float.MaxValue,
        }, loaded =>
        {
            AddInternal(loaded);
            pageContainer = loaded;
        }, cancellationTokenSource.Token);

        placeholder.Hide();
    }

    private void onPluginDisabled()
    {
        cancellationTokenSource?.Cancel();
        pageContainer?.Expire();
        pageContainer = null;

        placeholder?.Show();
    }

    public LocalisableString Title { get; set; }
    public IconUsage Icon { get; set; }
}

public partial class NestedPageContainer(string pluginID, Func<Drawable> pluginPageProvider) : Container
{
    private DependencyContainer dependencies;

    protected override IReadOnlyDependencyContainer CreateChildDependencies(IReadOnlyDependencyContainer parent)
        => dependencies = new DependencyContainer(base.CreateChildDependencies(parent));

    [Resolved]
    private SessionPluginManager sessionPluginManager { get; set; } = null!;

    [Resolved]
    private IHikariiiPluginManager globalPluginManager { get; set; } = null!;

    public Drawable? DisplayingPage { get; private set; }

    [BackgroundDependencyLoader]
    private void load()
    {
        RelativeSizeAxes = Axes.Both;

        var provider = globalPluginManager.GetPluginProviderOrThrow(pluginID);
        var config = globalPluginManager.TryGetPluginConfigOrThrow<IPluginConfigManager>(pluginID);

        if (!provider.GetPluginConfigType().IsInstanceOfType(config))
            throw new ArgumentException($"Global registered config {config} is not an instance of expected type {provider.GetPluginConfigType()}");

        dependencies.CacheAs(typeof(IPluginConfigManager), config);
        dependencies.CacheAs(provider.GetPluginConfigType(), config);

        dependencies.Cache(sessionPluginManager.GetPluginOrThrow(pluginID));

        var page = pluginPageProvider.Invoke();
        LoadComponent(page);
        AddInternal(page);

        DisplayingPage = page;
    }
}
