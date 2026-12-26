using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics.Containers;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Extensions;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.BuiltIn.Core;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins;

public partial class SessionPluginManager : CompositeDrawable
{
    private readonly ConcurrentDictionary<string, DrawableHikariiiPlugin> trackingPlugins = new();
    private readonly ConcurrentDictionary<string, BindableBool> trackingPluginStates = new();

    private readonly Bindable<string> configEnabledPluginNames = new();
    private readonly List<string> allowedPlugins = [];

    [Resolved]
    private IHikariiiPluginManager plugins { get; set; } = null!;

    [BackgroundDependencyLoader]
    private void load(HikariiiCoreConfigManager config)
    {
        config.BindWith(HikariiiCoreSetting.EnabledPlugins, configEnabledPluginNames);
        findAllowedPlugins(configEnabledPluginNames.Value);

        if (!IsPluginProviderAllowed(HikariiiCore.ID))
        {
            Logging.Log("Someone made a stupid decision...");
            EnablePlugin(HikariiiCore.ID);
        }
    }

    private void findAllowedPlugins(string configValue)
    {
        string[] fullList = [.. configValue.Split(",").Where(s => !string.IsNullOrEmpty(s))];
        allowedPlugins.AddRange(fullList);
    }

    public IHikariiiPluginProvider[] AllowedPluginProviders()
    {
        return
        [
            .. allowedPlugins.Select(name => plugins.GetPluginProvider(name))
                             .Where(r => r != null)
                             .Select(r => r!)
        ];
    }

    public bool IsPluginProviderAllowed(string id)
    {
        return allowedPlugins.Contains(id);
    }

    public string? LookupID(DrawableHikariiiPlugin plugin)
    {
        foreach (var keyValuePair in trackingPlugins!)
        {
            if (keyValuePair.Value == plugin)
                return keyValuePair.Key;
        }

        return null;
    }

    public DrawableHikariiiPlugin? GetPlugin(string id)
    {
        return trackingPlugins!.GetValueOrDefault(id, null);
    }

    public DrawableHikariiiPlugin GetPluginOrThrow(string id)
    {
        return GetPlugin(id) ?? throw new Exception($"Could not find plugin with id {id}");
    }

    public X? GetPluginWithType<X>(string id)
        where X : class
    {
        return GetPlugin(id) as X;
    }

    public X GetPluginWithTypeOrThrow<X>(string id)
        where X : class
    {
        var result = GetPluginWithType<X>(id);

        return result ?? throw new Exception($"Could not find plugin with id {id}");
    }

    public Dictionary<string, DrawableHikariiiPlugin> PluginsDictionary()
    {
        return new Dictionary<string, DrawableHikariiiPlugin>(trackingPlugins);
    }

    public DrawableHikariiiPlugin EnablePlugin(string id)
    {
        DrawableHikariiiPlugin? existing = null;
        if (trackingPlugins.TryGetValue(id, out existing))
            return existing;

        var plugin = plugins.GetPluginProviderOrThrow(id).CreateDrawablePlugin();
        trackingPlugins[id] = plugin;

        getPluginStateBindable(id).Value = true;
        OnPluginEnable?.Invoke((id, plugin));

        if (!allowedPlugins.Contains(id))
        {
            allowedPlugins.Add(id);
            savePlugins();
        }

        return plugin;
    }

    public void DisablePlugin(string id)
    {
        if (id == HikariiiCore.ID)
            return;

        DrawableHikariiiPlugin? plugin;
        trackingPlugins.Remove(id, out plugin);

        if (plugin == null) return;

        getPluginStateBindable(id).Value = false;
        OnPluginDisable?.Invoke((id, plugin));
        allowedPlugins.Remove(id);
        savePlugins();
    }

    private void savePlugins()
    {
        StringBuilder builder = new StringBuilder();
        allowedPlugins.ForEach(p => builder.Append($",{p}"));

        configEnabledPluginNames.Value = builder.ToString();
    }

    public bool IsPluginEnabled(string id)
    {
        return trackingPlugins.ContainsKey(id);
    }

    private BindableBool getPluginStateBindable(string id)
    {
        return trackingPluginStates.GetOrAdd(id, _ => new BindableBool());
    }

    public IBindable<bool> GetPluginStateBindable(string id)
    {
        return getPluginStateBindable(id);
    }

    public Action<(string id, DrawableHikariiiPlugin drawablePlugin)>? OnPluginEnable;
    public Action<(string id, DrawableHikariiiPlugin drawablePlugin)>? OnPluginDisable;
}
