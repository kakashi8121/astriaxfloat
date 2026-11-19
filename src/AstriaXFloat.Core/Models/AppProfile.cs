namespace AstriaXFloat.Core.Models;

public enum ProfileType
{
    Minimal,
    Gaming,
    Work,
    BatterySaver,
    Custom
}

public sealed record AppProfile
{
    public ProfileType Type { get; init; } = ProfileType.Custom;
    public string Name { get; init; } = "Custom";
    public string Description { get; init; } = "User configured profile";
    public bool DisableBackdropBlur { get; init; }
    public bool DisableAnimations { get; init; }
    public bool SuppressNonUrgentNotifications { get; init; }
    public bool AutoHideOnFullscreen { get; init; } = true;
    public double IdleWidthOverride { get; init; } = 0; // 0 means default
    public double IdleHeightOverride { get; init; } = 0;
}
