namespace AstriaXFloat.Core.Models;

/// <summary>
/// Represents the distinct visual and operational states of the Dynamic Island.
/// </summary>
public enum IslandState
{
    /// <summary>
    /// Baseline compact pill (e.g. 160x32px) showing minimal clock or status dot.
    /// </summary>
    Idle = 0,

    /// <summary>
    /// Subtle smooth expansion when cursor hovers over the island.
    /// </summary>
    HoverPeek = 1,

    /// <summary>
    /// Media mode showing playback, track details, album art, and controls.
    /// </summary>
    Media = 2,

    /// <summary>
    /// Transient hardware/system event HUD (Volume, Brightness, Battery, Mute).
    /// </summary>
    SystemHud = 3,

    /// <summary>
    /// Incoming notification toast preview banner.
    /// </summary>
    Notification = 4,

    /// <summary>
    /// Comprehensive glass card dashboard with clock, weather, media, and quick stats.
    /// </summary>
    Expanded = 5,

    /// <summary>
    /// Island is hidden (e.g. in Fullscreen game mode or Paused).
    /// </summary>
    Hidden = 6
}

/// <summary>
/// Priority rankings for conflicting state requests. Higher values preempt lower values.
/// </summary>
public enum StatePriority
{
    Idle = 0,
    Media = 10,
    HoverPeek = 20,
    Expanded = 30,
    Notification = 40,
    SystemHud = 50,
    ManualOverride = 100
}
