namespace StardewRobotics.Domain;

internal static class NavigationSurface
{
    public static bool Allows(bool water, bool buildingTile, bool passableDeck) =>
        water ? buildingTile && passableDeck : !buildingTile || passableDeck;

    public static string MineEntrance(int floor) => floor > 120 ? "SkullCave" : "Mine";

    public static bool ElevatorServes(int floor, int unlocked) =>
        floor >= 5 && floor <= 120 && floor <= unlocked && floor % 5 == 0;
}
