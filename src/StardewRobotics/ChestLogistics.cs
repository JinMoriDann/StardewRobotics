using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using StardewRobotics.Domain;
using StardewValley;
using StardewValley.Objects;

namespace StardewRobotics;

internal static class ChestLogistics
{
    internal const string Key = "CaioPariz.StardewRobotics/Chest";
    internal static bool Supported(Chest chest) => chest.playerChest.Value && chest.SpecialChestType == Chest.SpecialChestTypes.None && !chest.fridge.Value;

    internal static Chest? Resolve(ChestDestination destination)
    {
        var map = Game1.getLocationFromName(destination.Map);
        return MissionTravel.Supported(map) && map!.Objects.TryGetValue(new Vector2(destination.X,destination.Y),out var obj)
            && obj is Chest chest && Supported(chest) && chest.modData.TryGetValue(Key,out var token)
            && token == destination.Id.ToString() ? chest : null;
    }

}
