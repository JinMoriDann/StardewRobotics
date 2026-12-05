using System;
using System.Linq;
using StardewRobotics.Domain;
using StardewValley;
using StardewValley.Characters;

namespace StardewRobotics;

internal static class GiftService
{
    public static void Deliver(Farmer owner,NPC recipient,StardewValley.Object item)
    {
        if (!recipient.CanReceiveGifts()) return;
        int points = GiftFriendship.Points(recipient.getGiftTasteForThisItem(item),item.Quality,
            recipient.isBirthday(),owner.spouse == recipient.Name && owner.isMarriedOrRoommates());
        // receiveGift(showResponse:false) still replaces the owner's animation
        // and its tool-completion callback. Only apply the social transaction.
        owner.onGiftGiven(recipient,item);
        Game1.stats.GiftsGiven++;
        if (!IsTea(item))
        {
            var friendship = owner.friendshipData[recipient.Name];
            friendship.GiftsToday++;
            friendship.GiftsThisWeek++;
            friendship.LastGiftDate = new WorldDate(Game1.Date);
        }
        owner.changeFriendship(points,recipient);
    }

    public static bool ItemAllowed(Item? item) => item is StardewValley.Object obj && obj.Stack > 0 &&
        obj is not StardewValley.Objects.Trinkets.Trinket && !obj.bigCraftable.Value && !obj.questItem.Value && !obj.specialItem && !obj.isLostItem &&
        string.IsNullOrEmpty(obj.questId.Value) && string.IsNullOrEmpty(obj.orderData.Value) &&
        obj.QualifiedItemId is not ("(O)809" or "(O)458" or "(O)277" or "(O)460" or "(O)808" or "(O)71" or "(O)897" or "(O)867" or "(O)864" or "(O)865" or "(O)866" or "(O)868" or "(O)869" or "(O)870") &&
        obj.canBeGivenAsGift() && !obj.HasContextTag("not_giftable");

    public static bool IsTea(Item? item) => item?.QualifiedItemId == "(O)StardropTea";

    public static int GiftHistory(Farmer owner,string recipient,string itemId) =>
        owner.giftedItems.TryGetValue(recipient,out var history) && history.TryGetValue(itemId,out int count) ? count : 0;

    public static NPC[] Known(Farmer owner) => owner.friendshipData.Keys.Select(name=>Game1.getCharacterFromName(name))
        .OfType<NPC>().Where(n=>n is not Child && n.CanSocialize && n.CanReceiveGifts()).OrderBy(n=>n.displayName).ToArray();

    public static bool Available(Farmer owner,NPC n,Item? item = null) =>
        n.CanSocialize && n.CanReceiveGifts() && owner.friendshipData.TryGetValue(n.Name,out var f) &&
        !f.IsDivorced() && GiftDeliveryMission.WithinLimit(f.GiftsToday,f.GiftsThisWeek,n.isBirthday(),owner.spouse == n.Name,IsTea(item)) &&
        !(owner.spouse is not null && owner.spouse != n.Name && f.IsDating() && !n.isBirthday()) &&
        (!n.SpeaksDwarvish() || owner.canUnderstandDwarves);

    public static bool Accepts(Farmer owner,NPC npc,Item item) =>
        Available(owner,npc,item) && npc.currentLocation is not null && ItemAllowed(item) &&
        !(owner.hasQuest("130") && (npc.TryGetDialogue("accept_"+item.ItemId) is not null || npc.TryGetDialogue("reject_"+item.ItemId) is not null)) && !item.HasContextTag(ItemContextTagManager.SanitizeContextTag("propose_roommate_"+npc.Name)) &&
        npc.TryGetDialogue("RejectItem_"+item.QualifiedItemId) is null &&
        !item.GetContextTags().Any(tag=>npc.TryGetDialogue("RejectItem_"+tag) is not null) &&
        !owner.activeDialogueEvents.Keys.Any(key=>key.Contains("dumped") && npc.Dialogue.ContainsKey(key)) &&
        !(Game1.year == 1 && Game1.IsGreenRainingHere(npc.currentLocation) && !npc.isMarried());
}
