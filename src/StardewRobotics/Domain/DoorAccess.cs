using System;
namespace StardewRobotics.Domain;
internal readonly record struct TravelDoor(Tile Arrival, string Map, int Open, int Close, string? Npc, int Friendship, bool CommunityCenter = false, bool Locked = false)
{
    public static bool TryParse(string? action, out TravelDoor door)
    {
        door = default;
        var p = action?.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (p is { Length: 1 } && p[0] == "WarpCommunityCenter")
        {
            door = new(new(32,23),"CommunityCenter",0,2800,null,0,CommunityCenter: true);
            return true;
        }
        if (p is null || p.Length < 4 || !int.TryParse(p[1], out int x) || !int.TryParse(p[2], out int y)) return false;
        if (p[0] == "Warp" && p.Length == 4) { door = new(new(x,y),p[3],0,2800,null,0); return true; }
        if (p[0] != "LockedDoorWarp" || p.Length < 6 || p.Length > 8 || !int.TryParse(p[4],out int open) || !int.TryParse(p[5],out int close)) return false;
        int friendship = 0;
        if (p.Length == 8 && !int.TryParse(p[7],out friendship)) return false;
        door = new(new(x,y),p[3],open,close,p.Length > 6 ? p[6] : null,friendship, Locked: true);
        return true;
    }
}
internal static class DoorAccess
{
    public static bool CommunityCenterUnlocked(bool unlocked, bool joja) => unlocked || joja;

    // Ordering matches GameLocation.lockedDoorWarp in 1.6.15.
    public static string? Blocked(TravelDoor door, int time, int points, bool winter, bool key,
        bool festival, bool closedWednesday, bool greenRain)
    {
        if (festival || closedWednesday && !key) return "doorWait";
        if (greenRain) return null;
        if (!key && (time < door.Open || time >= door.Close)) return "doorWait";
        return door.Friendship > 0 && !winter && points < door.Friendship ? "doorFriendship" : null;
    }
}
