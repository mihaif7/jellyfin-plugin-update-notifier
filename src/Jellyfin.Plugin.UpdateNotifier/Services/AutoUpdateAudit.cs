using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Jellyfin.Plugin.UpdateNotifier.Models;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.UpdateNotifier.Services;

/// <summary>
/// Lists the installed plugins whose auto-updates are turned off.
/// </summary>
/// <remarks>
/// Read-only by design: the flag can be off on purpose, to keep a version that
/// works, so this only reports it and never writes another plugin's manifest.
/// It reads Jellyfin's in-memory manifests and makes no network calls.
/// </remarks>
public class AutoUpdateAudit
{
    private readonly IPluginManager _pluginManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="AutoUpdateAudit"/> class.
    /// </summary>
    /// <param name="pluginManager">The plugin manager.</param>
    public AutoUpdateAudit(IPluginManager pluginManager)
    {
        _pluginManager = pluginManager;
    }

    /// <summary>
    /// Gets the plugins with auto-updates turned off, sorted by name.
    /// </summary>
    /// <returns>One entry per plugin.</returns>
    public IReadOnlyList<AutoUpdateEntry> GetDisabled()
    {
        // Snapshot first: installs and removals change the list underneath.
        // A plugin can sit on disk in several versions; only the newest one
        // that is not on its way out decides what the update task does.
        return _pluginManager.Plugins
            .ToList()
            .Where(p => p.Manifest.Status is not (PluginStatus.Deleted or PluginStatus.Superseded))
            .GroupBy(p => p.Id)
            .Select(g => g.MaxBy(p => p.Version)!)
            .Where(p => !p.Manifest.AutoUpdate)
            .Select(ToEntry)
            .OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    // How a plugin was installed is not recorded: Jellyfin copies catalog
    // metadata into any installed plugin whose version a repository carries,
    // so a manual install soon looks like a repository one. The list is flat.
    private static AutoUpdateEntry ToEntry(LocalPlugin plugin)
    {
        var manifest = plugin.Manifest;
        return new AutoUpdateEntry
        {
            Id = plugin.Id,
            Name = plugin.Name,
            Version = plugin.Version.ToString(),
            Status = manifest.Status.ToString(),
            MetaPath = Path.Combine(plugin.Path, "meta.json"),
        };
    }
}
