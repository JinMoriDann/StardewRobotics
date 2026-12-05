using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using StardewRobotics;
using StardewRobotics.Domain;
using StardewValley;
using StardewValley.Menus;

internal static class GiftChecks
{
    private sealed class TestMenu : IClickableMenu { }

    private static void Initialize(object target,Type declaring,string name,object? value = null)
    {
        var field = declaring.GetField(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!;
        field.SetValue(target,value ?? Activator.CreateInstance(field.FieldType));
    }

    public static void Run(Action<bool,string> check)
    {
        check(GiftFriendship.Points(0,4,true,false)==960 && GiftFriendship.Points(2,1,false,false)==49,
            "gift quality and birthday match native base friendship");
        check(GiftFriendship.Points(6,4,true,false)==-320 && GiftFriendship.Points(4,4,false,false)==-20 &&
            GiftFriendship.Points(8,4,false,false)==20,"negative and neutral gifts ignore quality");
        check(GiftFriendship.Points(7,4,true,false)==750 && GiftFriendship.Points(7,0,false,true)==125 &&
            GiftFriendship.Points(0,2,false,true)==50,"tea cap and spouse multiplier match native gifts");

        // No graphics device in this runner. Initialize only native social/state
        // fields, bypassing Farmer/FarmerTeam constructors which load textures.
        var owner = (Farmer)FormatterServices.GetUninitializedObject(typeof(Farmer));
        foreach (string field in new[]{"uniqueMultiplayerID","stats","giftedItems","friendshipData","netSpouse","netGender","usingTool","movementDirections"})
            Initialize(owner,typeof(Farmer),field);
        var team = (FarmerTeam)FormatterServices.GetUninitializedObject(typeof(FarmerTeam));
        Initialize(team,typeof(FarmerTeam),"friendshipData");
        Initialize(owner,typeof(Farmer),"teamRoot",Activator.CreateInstance(typeof(Farmer).GetField("teamRoot")!.FieldType,team));
        foreach (string field in new[]{"sprite","position","currentLocationRef"}) Initialize(owner,typeof(Character),field);
        var sprite = (FarmerSprite)FormatterServices.GetUninitializedObject(typeof(FarmerSprite));
        owner.Sprite = sprite;
        typeof(Game1).GetField("_player",BindingFlags.Static|BindingFlags.NonPublic)!.SetValue(null,owner);
        CraftingRecipe.cookingRecipes = new Dictionary<string,string>();
        CraftingRecipe.craftingRecipes = new Dictionary<string,string>();
        Game1.netWorldState = new Netcode.NetRoot<StardewValley.Network.NetWorldState>(new StardewValley.Network.NetWorldState());
        Game1.dayOfMonth = 1;
        Game1.year = 1;
        Game1.currentSeason = "spring";
        Game1.characterData = DataLoader.Characters(Game1.content);
        var robin = new NPC { Name="Robin" };
        var gift = ItemRegistry.Create<StardewValley.Object>("(O)426"); // goat cheese, loved by Robin
        owner.friendshipData["Robin"] = new Friendship();
        Game1.game1 = (Game1)FormatterServices.GetUninitializedObject(typeof(Game1));
        var farm = new GameLocation();
        var shop = new GameLocation();
        robin.currentLocation = shop;
        var menu = (IClickableMenu)FormatterServices.GetUninitializedObject(typeof(TestMenu));
        var callbackField = typeof(AnimatedSprite).GetField("endOfAnimationFunction",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        check(callbackField is not null,"native animation completion callback located");
        int completions=0;
        AnimatedSprite.endOfAnimationBehavior callback = _=>completions++;
        foreach (string state in new[]{"tool","walking","other map","open menu","idle","animation"})
        {
            owner.friendshipData["Robin"] = new Friendship();
            owner.CanMove = state is not ("tool" or "animation" or "open menu");
            owner.UsingTool = state=="tool";
            owner.movementDirections.Clear();
            if (state=="walking") owner.movementDirections.Add(1);
            owner.currentLocation = state is "other map" or "tool" ? farm : shop;

            owner.freezePause = state=="animation" ? 300 : 0;
            typeof(Game1).GetField("_activeClickableMenu",BindingFlags.Static|BindingFlags.NonPublic)!.SetValue(null,state=="open menu" ? menu : null);
            Game1.dialogueUp = state=="open menu";
            sprite.currentSingleAnimation = state=="tool" ? 248 : 80;
            callbackField!.SetValue(sprite,callback);
            bool canMove=owner.CanMove, usingTool=owner.UsingTool, dialogue=Game1.dialogueUp;
            int freeze=owner.freezePause, animation=sprite.currentSingleAnimation;
            var location=owner.currentLocation;
            var position=owner.position;
            var directions=owner.movementDirections.ToArray();
            var ui=Game1.activeClickableMenu;
            uint gifts=Game1.stats.GiftsGiven;
            int history=GiftService.GiftHistory(owner,"Robin",gift.ItemId);
            GiftService.Deliver(owner,robin,gift);
            check(owner.CanMove==canMove && owner.UsingTool==usingTool && owner.freezePause==freeze &&
                ReferenceEquals(owner.position,position) && owner.currentLocation==location && owner.movementDirections.SequenceEqual(directions) &&
                Game1.activeClickableMenu==ui && Game1.dialogueUp==dialogue && sprite.currentSingleAnimation==animation &&
                ReferenceEquals(callbackField.GetValue(sprite),callback),"autonomous gift preserves player: "+state);
            check(owner.friendshipData["Robin"].Points==80 && owner.friendshipData["Robin"].GiftsToday==1 &&
                owner.friendshipData["Robin"].GiftsThisWeek==1 && Game1.stats.GiftsGiven==gifts+1 &&
                GiftService.GiftHistory(owner,"Robin",gift.ItemId)==history+1,"native social receipt without player interaction: "+state);
        }
        owner.friendshipData["Robin"] = new Friendship { GiftsToday=1,GiftsThisWeek=2 };
        GiftService.Deliver(owner,robin,ItemRegistry.Create<StardewValley.Object>("(O)StardropTea"));
        check(owner.friendshipData["Robin"].Points==250 && owner.friendshipData["Robin"].GiftsToday==1 &&
            owner.friendshipData["Robin"].GiftsThisWeek==2,"autonomous tea preserves ordinary gift quota");
        ((AnimatedSprite.endOfAnimationBehavior)callbackField!.GetValue(sprite)!)(owner);
        check(completions==1,"original animation completion remains callable after delivery");
        typeof(Game1).GetField("_activeClickableMenu",BindingFlags.Static|BindingFlags.NonPublic)!.SetValue(null,null);
        Game1.dialogueUp=false;
    }
}












