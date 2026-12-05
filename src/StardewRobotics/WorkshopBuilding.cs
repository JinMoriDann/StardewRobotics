using Microsoft.Xna.Framework;
using StardewValley.GameData.Buildings;

namespace StardewRobotics;

internal static class WorkshopBuilding
{
    internal static BuildingData Create(bool open, string name, string description, string texture, string interior, string discover) =>
        new BuildingData {
            Name = name, Description = description,
            Texture = texture, Builder = "", BuildCondition = "FALSE", BuildDays = 0,
            Size = new Point(2,2), HumanDoor = open ? new Point(1,1) : new Point(-1,-1),
            IndoorMap = open ? interior : null,
            ActionTiles = open ? null : new() { new BuildingActionTile { Id="Door", Tile=new Point(1,1), Action=discover }, new BuildingActionTile { Id="Facade", Tile=new Point(0,1), Action=discover } }
        };
}
