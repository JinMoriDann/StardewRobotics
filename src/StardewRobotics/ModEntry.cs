using StardewModdingAPI;

namespace StardewRobotics;

internal sealed class ModEntry : Mod
{
    public override void Entry(IModHelper helper)
    {
        Monitor.Log(helper.Translation.Get("mod.loaded"), LogLevel.Info);
    }
}
