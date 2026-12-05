using xTile;
using xTile.Layers;
using xTile.Tiles;
namespace StardewRobotics;
internal static class WorkshopInterior
{
    private const string WorkshopTiles = "Mods/CaioPariz.StardewRobotics/WorkshopTiles";
    private const string BenchAction = "CaioPariz.StardewRobotics_Bench";
    internal static Map CreateWorkshopMap()
    {
        var map = new Map();
        var size = new xTile.Dimensions.Size(12, 10);
        var tileSize = new xTile.Dimensions.Size(16, 16);
        var sheet = new TileSheet("workshop", map, WorkshopTiles, new xTile.Dimensions.Size(12, 12), tileSize);
        map.AddTileSheet(sheet);
        var worldTile = new xTile.Dimensions.Size(64, 64);
        var back = new Layer("Back", map, size, worldTile);
        var buildings = new Layer("Buildings", map, size, worldTile);
        var front = new Layer("Front", map, size, worldTile);
        map.AddLayer(back); map.AddLayer(buildings); map.AddLayer(front);
        for (int y = 0; y < 10; y++)
            for (int x = 0; x < 12; x++)
            {
                back.Tiles[x, y] = new StaticTile(back, sheet, BlendMode.Alpha, 12 + y * 12 + x);
                if (x == 0 || x == 11 || y == 0 || y == 9 && x != 5)
                    buildings.Tiles[x, y] = new StaticTile(buildings, sheet, BlendMode.Alpha, y == 0 ? 12 + x : 1);
            }
        for (int x = 4; x <= 6; x++)
        {
            var bench = new StaticTile(buildings, sheet, BlendMode.Alpha, 132 + x - 4);
            bench.Properties["Action"] = BenchAction;
            buildings.Tiles[x, 3] = bench;
        }
        var machine = new StaticTile(buildings, sheet, BlendMode.Alpha, 4);
        machine.Properties["Action"] = "CaioPariz.StardewRobotics_Activate";
        buildings.Tiles[8, 4] = machine;
        front.Tiles[8, 3] = new StaticTile(front, sheet, BlendMode.Alpha, 5);
        map.Properties["Warp"] = "5 9 Farm 0 0";
        map.Properties["Indoor"] = "T";
        return map;
    }
}
