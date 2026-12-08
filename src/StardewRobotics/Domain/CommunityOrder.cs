using System.Collections.Generic;
using System.Linq;

namespace StardewRobotics.Domain;

internal sealed record CommunityLine(int Area, int Bundle, int Ingredient, int Slot, int Quantity)
{
    public bool Processed { get; set; }
    public int Donated { get; set; }
    public string? Name { get; set; }
}

internal sealed record CommunityOrder(long Owner, List<CommunityLine> Lines)
{
    public CommunityLine? Next() => Lines.FirstOrDefault(line => !line.Processed);
    public static bool CanSubmit(int remaining, bool completesRoom) => remaining > 0 && !(remaining == 1 && completesRoom);
    public static bool HasQuantity(int available, int required) => required > 0 && available >= required;
}
