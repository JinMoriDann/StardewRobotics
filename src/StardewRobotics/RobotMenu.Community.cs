using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Locations;
using StardewValley.Menus;
using StardewRobotics.Domain;

namespace StardewRobotics;

internal partial class RobotMenu
{
    private readonly Action<CommunityOrder,IReadOnlyDictionary<int,string>> donate;
    private List<CommunityDonations.Requirement> requirements = new();
    private readonly Dictionary<(int,int),CommunityLine> donations = new();
    private int requirementIndex;

    private void CommunityAction(int id)
    {
        if (id == 175)
        {
            requirements = CommunityDonations.Center() is { } center ? CommunityDonations.List(center).ToList() : new();
            donations.Clear();
            requirementIndex = 0;
            Switch(PanelTab.Community);
            return;
        }
        if (id == 182) { Switch(PanelTab.Missions); return; }
        if (id == 181 && bot.Mission != null) { Open(PanelDialog.Recall,id); return; }
        if (requirements.Count == 0) return;
        if (id == 176) requirementIndex = (requirementIndex+requirements.Count-1)%requirements.Count;
        if (id == 177) requirementIndex = (requirementIndex+1)%requirements.Count;
        if (bot.Mission != null) return;
        var pack = RobotCargo.Open(bot);
        if (id == 178)
        {
            var r = requirements[requirementIndex];
            if (!donations.Remove((r.Id,r.Index))) SelectDonation(r,pack);
        }
        if (id == 179)
            foreach (var r in requirements) SelectDonation(r,pack);
        if (id == 180) donations.Clear();
        if (id == 181 && donations.Count > 0)
        {
            if (CommunityDonations.Center() is not { } center) return;
            var current = CommunityDonations.List(center).ToDictionary(r => (r.Id,r.Index));
            var lines = donations.Values.Where(line => line.Slot < pack.Count &&
                current.TryGetValue((line.Bundle,line.Ingredient),out var r) &&
                r.Area == line.Area && r.Ingredient.stack == line.Quantity &&
                CommunityDonations.Eligible(r,pack[line.Slot])).ToList();
            if (lines.Count != donations.Count)
            {
                requirements = current.Values.ToList();
                donations.Clear();
                requirementIndex = 0;
                return;
            }
            donate(new CommunityOrder(Game1.player.UniqueMultiplayerID,lines),
                lines.ToDictionary(line=>line.Slot,line=>RobotCargo.Signature(pack[line.Slot])));
            Switch(PanelTab.Missions);
        }
    }

    private void SelectDonation(CommunityDonations.Requirement r,IList<Item> pack)
    {
        if (donations.ContainsKey((r.Id,r.Index))) return;
        int slot = DonationSlot(r,pack);
        if (slot >= 0) donations.Add((r.Id,r.Index),new CommunityLine(r.Area,r.Id,r.Index,slot,r.Ingredient.stack));
    }

    private int DonationSlot(CommunityDonations.Requirement r,IList<Item> pack)
    {
        for (int i=0;i<pack.Count;i++)
            if (!donations.Values.Any(line=>line.Slot==i) && CommunityDonations.Eligible(r,pack[i])) return i;
        return -1;
    }

    private void DrawCommunity(SpriteBatch b)
    {
        if (requirements.Count == 0)
            Label(b,text("community.unavailable"),Box(32,120,768,58),true);
        else
        {
            var r = requirements[requirementIndex];
            string room = CommunityCenter.getAreaDisplayNameFromNumber(r.Area);
            Label(b,$"{room} / {r.Name} ({r.Done}/{r.Required})",Box(32,107,768,52),true);
            var pack = RobotCargo.Open(bot);
            bool selected = donations.TryGetValue((r.Id,r.Index),out var line);
            int slot = selected ? line!.Slot : DonationSlot(r,pack);
            var item = slot >= 0 && slot < pack.Count ? pack[slot] : null;
            item ??= ItemRegistry.Create(JunimoNoteMenu.GetRepresentativeItemId(r.Ingredient));
            var icon = Box(35,161,52,52);
            item.drawInMenu(b,new Vector2(icon.X,icon.Y),icon.Width/64f,1f,0.9f,StackDrawType.Hide);
            string state = r.Ingredient.completed ? "community.done" : r.Manual ? "community.manual" :
                selected ? "community.selected" : slot >= 0 ? "community.eligible" : "community.missing";
            Label(b,$"{item.DisplayName} ×{r.Ingredient.stack} | {text("community.quality")} {r.Ingredient.quality}",Box(100,155,700,45),true);
            Label(b,$"{requirementIndex+1}/{requirements.Count} | {text(state)} | {text("community.selected")} {donations.Count}",Box(32,204,768,42),true);
        }
        string[] labels = { "log.prevItem","log.nextItem","community.toggle","community.all","community.clear",
            bot.Mission == null ? "ui.confirm" : "mission.cancel","ui.cancel" };
        for (int id=176;id<=182;id++) Button(b,Bounds(id),text(labels[id-176]));
    }
}
