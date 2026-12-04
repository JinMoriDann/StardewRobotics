namespace StardewRobotics.Domain;

internal static class RobotControls
{
    public const int Edit = 899, Mode = 900;
    public static Tile Ahead(Tile tile, int facing) => facing switch
    {
        0 => new Tile(tile.X, tile.Y - 1),
        1 => new Tile(tile.X + 1, tile.Y),
        2 => new Tile(tile.X, tile.Y + 1),
        _ => new Tile(tile.X - 1, tile.Y)
    };

    public static (int Left, int Right, int Up, int Down) Neighbors(int slot, int total)
    {
        int column = slot % 12;
        return (column == 0 ? -1 : slot - 1,
            column == 11 || slot + 1 >= total ? -1 : slot + 1,
            slot >= 12 ? slot - 12 : column < 7 ? Edit : Mode,
            slot + 12 < total ? slot + 12 : -1);
    }
}
