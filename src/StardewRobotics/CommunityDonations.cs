using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Locations;
using StardewValley.Menus;
using StardewRobotics.Domain;

namespace StardewRobotics;

internal static class CommunityDonations
{
    private static readonly MethodInfo? NotePosition = typeof(CommunityCenter).GetMethod("getNotePosition", BindingFlags.Instance | BindingFlags.NonPublic);
    internal sealed record Requirement(int Area, int Id, int Index, string Name, int Required, int Done,
        BundleIngredientDescription Ingredient, Bundle Matcher, bool Manual);

    public static CommunityCenter? Center()
        => Game1.IsMasterGame && NotePosition != null && Game1.player.hasOrWillReceiveMail("canReadJunimoText") &&
           !Game1.MasterPlayer.hasOrWillReceiveMail("JojaMember")
            ? Game1.getLocationFromName("CommunityCenter") as CommunityCenter : null;

    public static Tile? Note(CommunityCenter center, int area)
        => NotePosition?.Invoke(center, new object[] { area }) is Point p ? new Tile(p.X,p.Y) : null;

    public static IEnumerable<Requirement> List(CommunityCenter center)
    {
        var data = Game1.netWorldState.Value.BundleData.Select(pair =>
        {
            var key = pair.Key.Split('/');
            return (Area: CommunityCenter.getAreaNumberFromName(key[0]), Id: int.Parse(key[1]), Fields: pair.Value.Split('/'));
        }).Where(entry => entry.Area is >= 0 and <= 5 and not 4 && center.bundles.ContainsKey(entry.Id)).ToArray();

        foreach (var entry in data)
        {
            if (!center.shouldNoteAppearInArea(entry.Area)) continue;
            var bits = center.bundles[entry.Id];
            var values = entry.Fields[2].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var ingredients = new List<BundleIngredientDescription>();
            for (int i = 0; i < values.Length / 3 && i < bits.Length; i++)
                ingredients.Add(new BundleIngredientDescription(values[i*3],int.Parse(values[i*3+1]),int.Parse(values[i*3+2]),bits[i]));
            if (ingredients.Count == 0) continue;
            int required = entry.Fields.Length > 4 && int.TryParse(entry.Fields[4],out int count) ? count : ingredients.Count;
            int done = Math.Min(required,bits.Count(x=>x));
            string name = entry.Fields.Length > 6 ? entry.Fields[6] : entry.Fields[0];
            var matcher = new Bundle(entry.Fields[0],name,ingredients,bits.ToArray());
            bool lastBundle = !data.Any(other => other.Area == entry.Area && other.Id != entry.Id &&
                center.bundles[other.Id].Any(bit => !bit));
            for (int i=0;i<ingredients.Count;i++)
                yield return new Requirement(entry.Area,entry.Id,i,name,required,done,ingredients[i],matcher,
                    !CommunityOrder.CanSubmit(required-done,lastBundle));
        }
    }

    public static bool Eligible(Requirement r, Item? item)
        => !r.Manual && !r.Ingredient.completed && item is StardewValley.Object obj && !obj.questItem.Value &&
           !item.specialItem && !item.isLostItem && CommunityOrder.HasQuantity(item.Stack,r.Ingredient.stack) &&
           r.Matcher.IsValidItemForThisIngredientDescription(item,r.Ingredient);

    public static bool Settle(CommunityCenter center, RobotMission mission, CommunityLine line, IList<Item> cargo)
    {
        if (line.Processed) return true;
        if (line.Area is < 0 or > 5 or 4) { line.Processed = true; return true; }
        if (center.bundleMutexes[line.Area].IsLocked()) return false;
        var requirement = List(center).FirstOrDefault(r => r.Area == line.Area && r.Id == line.Bundle && r.Index == line.Ingredient);
        if (requirement != null && line.Quantity == requirement.Ingredient.stack && line.Slot >= 0 && line.Slot < cargo.Count &&
            Eligible(requirement,cargo[line.Slot]))
        {
            var bits = center.bundles.FieldDict[line.Bundle];
            bool complete = requirement.Done + 1 == requirement.Required;
            string name = cargo[line.Slot].DisplayName;
            if (RobotCargo.ConsumeCommunity(mission,cargo,line))
            {
                bits[line.Ingredient] = true;
                if (complete)
                {
                    for (int i=0;i<bits.Length;i++) bits[i] = true;
                    center.bundleRewards[line.Bundle] = true;
                }
                line.Donated = line.Quantity;
                line.Name = name;
            }
        }
        line.Processed = true;
        return true;
    }
}
