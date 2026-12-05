using StardewModdingAPI;

namespace StardewRobotics;

internal sealed class ModConfig
{
#if ROBOTICS_MOBILE_DEBUG
    public bool ShowMobileSpawnButton { get; set; }
#endif
    public SButton DebugSpawnKey { get; set; } = SButton.F8;
}
