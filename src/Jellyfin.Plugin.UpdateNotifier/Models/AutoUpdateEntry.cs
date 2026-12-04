using System;

namespace Jellyfin.Plugin.UpdateNotifier.Models;

/// <summary>
/// An installed plugin that Jellyfin's Update Plugins task will skip because
/// its manifest has auto-updates turned off.
/// </summary>
public class AutoUpdateEntry
{
    /// <summary>Gets or sets the plugin id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the plugin name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the installed version.</summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>Gets or sets the plugin's load status, such as Active or Disabled.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the path of the meta.json that holds the flag.</summary>
    public string MetaPath { get; set; } = string.Empty;
}
