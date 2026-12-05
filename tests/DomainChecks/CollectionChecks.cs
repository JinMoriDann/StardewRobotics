using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using StardewRobotics;
using StardewRobotics.Domain;
using StardewValley;
internal static class CollectionChecks
{
    public static void Run(Action<bool,string> check)
    {
        var bot = new FarmBot();
        var pack = new List<Item> { ItemRegistry.Create("(O)382",3), ItemRegistry.Create("(O)388",20), ItemRegistry.Create("(O)382",4) };
        check(!CollectionFuel.Renew(bot,10,()=>CollectionService.Pay(pack)) && CollectionService.Coal(pack)==7,
            "collection defaults off and never charges for follow");
        bot.AutoCollect=true;
        check(CollectionFuel.Renew(bot,10,()=>CollectionService.Pay(pack)) && CollectionService.Coal(pack)==2 && pack[1].Stack==20,
            "daily coal charge exactly five across stacks leaves other items");
        bot.AutoCollect=false;
        CollectionFuel.Renew(bot,10,()=>throw new Exception("disabled charged"));
        bot.AutoCollect=true;
        var reload = JsonConvert.DeserializeObject<FarmBot>(JsonConvert.SerializeObject(bot))!;
        check(reload.AutoCollect && CollectionFuel.Renew(reload,10,()=>throw new Exception("double charge")),
            "enabled and paid day persist, toggle and reload do not charge again");
        check(!CollectionFuel.Renew(reload,11,()=>CollectionService.Pay(pack)) && CollectionService.Coal(pack)==2 && reload.CollectionPaidDay==10,
            "new day insufficient fuel suspends without partial payment");
        pack.Add(ItemRegistry.Create("(O)382",3));
        check(CollectionFuel.Renew(reload,11,()=>CollectionService.Pay(pack)) && CollectionService.Coal(pack)==0,
            "refill resumes same day with one full charge");
        var other = new FarmBot { AutoCollect=true };
        check(!CollectionFuel.Renew(other,11,()=>CollectionService.Pay(pack)) && other.CollectionPaidDay==-1,
            "second robot cannot reuse another robot payment");
        pack.Add(ItemRegistry.Create("(O)382",10));
        reload.Mission = new RobotMission();
        check(!CollectionFuel.Renew(reload,12,()=>CollectionService.Pay(pack)) && CollectionService.Coal(pack)==10,
            "mission cargo protected from daily renewal");
        reload.Mission=null;
        check(CollectionFuel.Renew(reload,12,()=>CollectionService.Pay(pack)) && CollectionService.Coal(pack)==5,
            "renewal after mission charges once");
        check(!JsonConvert.DeserializeObject<FarmBot>("{}")!.AutoCollect && JsonConvert.DeserializeObject<FarmBot>("{}")!.CollectionPaidDay==-1,
            "old save fields default safely");
        Debris Drop(Item item)
        {
            var debris = new Debris { item=item };
            debris.debrisType.Value=Debris.DebrisType.OBJECT;
            debris.Chunks.Add(new Chunk { bounces=3 });
            return debris;
        }
        var gift = ItemRegistry.Create("(O)24",17,4);
        gift.modData["test/metadata"]="preserved";
        var drop=Drop(gift);
        var chunk=drop.Chunks[0];
        var cargo=new List<Item>();
        drop.player.Value=Game1.player;
        check(CollectionService.Collect(drop,chunk,cargo,36)==0 && drop.item.Stack==17,
            "native player pickup claim prevents robot collection");
        drop.player.Value=null;
        check(CollectionService.Collect(drop,chunk,cargo,36)==17 && ReferenceEquals(cargo[0],gift)
            && cargo[0].Quality==4 && cargo[0].modData["test/metadata"]=="preserved" && drop.Chunks.Count==0,
            "collection preserves quantity quality metadata and original item");
        var second=new List<Item>();
        check(CollectionService.Collect(drop,chunk,second,36)==0 && second.Count==0 && cargo[0].Stack==17,
            "second robot and repeated tick cannot duplicate removed chunk");
        var full=new List<Item>{ItemRegistry.Create("(O)388",999)};
        drop=Drop(ItemRegistry.Create("(O)24",3));chunk=drop.Chunks[0];
        check(CollectionService.Collect(drop,chunk,full,1)==0 && drop.item.Stack==3 && drop.Chunks.Count==1,
            "full inventory preserves ground item");
        full[0]=ItemRegistry.Create("(O)24",998);
        check(CollectionService.Collect(drop,chunk,full,1)==1 && full[0].Stack==999 && drop.item.Stack==2 && drop.Chunks.Count==1,
            "partial stack collection leaves exact remainder on ground");
        check(CollectionService.Collect(drop,chunk,full,1)==0 && drop.item.Stack==2,
            "repeated partial transfer cannot exceed capacity");
        drop=Drop(ItemRegistry.Create("(O)24",2));chunk=drop.Chunks[0];
        full[0]=ItemRegistry.Create("(O)24",1); full[0].modData["test/different"]="yes";
        check(CollectionService.Collect(drop,chunk,full,1)==0 && drop.item.Stack==2,
            "different metadata never silently merges");
        drop.isSinking.Value=true;
        check(CollectionService.Collect(drop,chunk,new List<Item>(),36)==0,"sinking debris excluded");
        drop.isSinking.Value=false; chunk.bounces=1;
        check(CollectionService.Collect(drop,chunk,new List<Item>(),36)==0,"airborne debris excluded");
        chunk.bounces=3;drop.debrisType.Value=Debris.DebrisType.ARCHAEOLOGY;
        check(CollectionService.Collect(drop,chunk,new List<Item>(),36)==0,"special native artifact behavior excluded");
        drop=new Debris();drop.itemId.Value="(O)382";drop.itemQuality=2;drop.debrisType.Value=Debris.DebrisType.RESOURCE;
        drop.Chunks.Add(new Chunk {bounces=3});drop.Chunks.Add(new Chunk {bounces=3});
        cargo.Clear();
        check(CollectionService.Collect(drop,drop.Chunks[0],cargo,36)==1 && drop.Chunks.Count==1 && cargo[0].Quality==2,
            "resource chunks transfer one unit each with quality");
        int movedSecond = CollectionService.Collect(drop,drop.Chunks[0],cargo,36);
        check(movedSecond==1 && System.Linq.Enumerable.Sum(cargo,i=>i.Stack)==2 && drop.Chunks.Count==0,
            "multiple resource chunks conserve exact quantity");
        var nav=new PanelNavigation(PanelTab.Settings,PanelDialog.None,36,false);
        check(nav.Rows.Exists(row=>Array.IndexOf(row,PanelNavigation.Collect)>=0)
            && nav.Neighbor(PanelNavigation.Dismantle,2)==PanelNavigation.Collect,
            "collection toggle reachable with controller and keyboard");
        var walker = new FarmFollowers();
        var collector = new FarmBot { Id=Guid.NewGuid(), X=0, Y=1 };
        var fleet = new List<FarmBot>{collector};
        var goals = new Dictionary<Guid,Tile>{{collector.Id,new(3,1)}};
        bool Walkable(Tile t) => t.X>=0 && t.X<=7 && t.Y>=0 && t.Y<=3 && t!=new Tile(1,1);
        bool safe=true;
        for(int i=0;i<200;i++)
        {
            walker.Update(fleet,new(3,3),.05,4,Walkable,collectionGoals:goals);
            safe &= new Tile(collector.X,collector.Y)!=new Tile(1,1);
        }
        check(safe && new Tile(collector.X,collector.Y)==new Tile(3,1),"collection walks around obstacles to exact item tile");
        for(int i=0;i<200;i++) walker.Update(fleet,new(7,3),.05,4,Walkable);
        check(!walker.Get(collector.Id)!.Collecting && new Tile(collector.X,collector.Y).Distance(new(7,3))<=1,
            "collection completion resumes owner follow");
        collector.Mission=new RobotMission();
        var missionGoals=new Dictionary<Guid,Tile>{{collector.Id,new(0,3)}};
        for(int i=0;i<200;i++) walker.Update(fleet,new(7,3),.05,4,Walkable,missionGoals,collectionGoals:goals);
        check(!walker.Get(collector.Id)!.Collecting && new Tile(collector.X,collector.Y).Distance(new(0,3))==1,
            "autonomous mission overrides collection goal");
    }
}
