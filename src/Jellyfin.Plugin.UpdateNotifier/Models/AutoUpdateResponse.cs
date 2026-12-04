using System.Collections.Generic;

namespace Jellyfin.Plugin.UpdateNotifier.Models;

/// <summary>
/// The payload returned by the auto-update endpoint.
/// </summary>
public class AutoUpdateResponse
{
    /// <summary>Gets or sets the plugins with auto-updates turned off, by name.</summary>
    public IReadOnlyList<AutoUpdateEntry> Plugins { get; set; } = new List<AutoUpdateEntry>();
}
