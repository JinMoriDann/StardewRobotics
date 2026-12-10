using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewRobotics.Domain;
using StardewValley;
using StardewValley.Mods;

namespace StardewRobotics;

internal sealed partial class ModEntry : Mod
{
    private const string SaveKey = "farmbots";
    private RobotSave? session;
    private Texture2D sprite = null!;
    private double animationTime;
    private bool dirty;
    private readonly MapArrival arrivals = new();
    private readonly EventRecovery eventRecovery = new();
    private bool NativeSceneActive => Game1.eventUp || Game1.currentLocation?.currentEvent is not null;
    private readonly List<FarmBot> localFleet = new();
    private GameLocation? activeMap;
    private string? activeId;
    private bool placeImmediately;
    private Guid? removalPreview;
    private FarmFollowers followers = new();
    private readonly Dictionary<Tile, bool> walkability = new();
    private readonly SpawnQueue pendingSpawn = new();
    private readonly PushContact pressure = new();
    private ModConfig config = null!;

    public override void Entry(IModHelper helper)
    {
        RobotCollision.Install(ModManifest.UniqueID, BlocksPlayer);
        config = helper.ReadConfig<ModConfig>();
#if ROBOTICS_ANDROID
        if (config.TraceMobileInput)
        {
            helper.Events.Input.ButtonPressed += (_, e) => TraceInput("press", e.Button);
            helper.Events.Input.ButtonReleased += (_, e) => TraceInput("release", e.Button);
            helper.Events.Display.MenuChanged += (_, _) => TraceInput("menu", SButton.None);
        }
#endif
        sprite = helper.ModContent.Load<Texture2D>("assets/farmbot-walk.png");
        InitializeWorkshop();
        if (config.EnableDebugTools)
        {
#if DEBUG || WORKSHOP_DEV
            helper.ConsoleCommands.Add("robot_workshop_info", "Show workshop stage and tile.", (_,_) =>
            {
                if (!Ready) { Monitor.Log("Load a single-player farm.", LogLevel.Info); return; }
                var b = Game1.getFarm().buildings.FirstOrDefault(b => b.buildingType.Value is Shed or Workshop);
                Monitor.Log($"Workshop stage={session!.WorkshopStage}, location={(b == null ? "absent" : $"{b.tileX.Value},{b.tileY.Value}")}", LogLevel.Info);
            });
            helper.ConsoleCommands.Add("robot_workshop_retry", "Retry workshop placement on the farm.", (_,_) =>
            {
                if (Ready && Game1.currentLocation == Game1.getFarm()) EnsureWorkshop();
                else Monitor.Log("Enter the farm to retry placement.", LogLevel.Info);
            });
            helper.ConsoleCommands.Add("robot_workshop_reset_discovery", "Reset discovery before hiring Robin.", (_,_) =>
            {
                if (!Ready || !session!.CanOfferRepair) return;
                session.WorkshopStage = 0;
                dirty = true;
                WorkshopTrace("Workshop discovery reset.");
            });
            helper.ConsoleCommands.Add("robot_workshop_complete_repair", "Finish a paid repair.", (_,_) =>
            {
                if (!Ready || session!.WorkshopStage != 2) return;
                session.WorkshopDueDay = Game1.Date.TotalDays;
                EnsureWorkshop();
            });
#endif
            helper.ConsoleCommands.Add("robot_spawn", T("help.spawn"), Spawn);
            helper.ConsoleCommands.Add("robot_spawn_cancel", T("help.cancel"), (_, _) =>
            {
                ExpirePending();
                Monitor.Log(T(pendingSpawn.Cancel() ? "spawn.cancel.user" : "spawn.empty"), LogLevel.Info);
            });
            helper.ConsoleCommands.Add("robot_list", T("help.list"), ListRobots);
            helper.ConsoleCommands.Add("robot_remove_nearest", T("help.nearest"), RemoveNearest);
            helper.ConsoleCommands.Add("robot_remove", T("help.remove"), Remove);
        }
        helper.Events.GameLoop.SaveLoaded += Load;
        helper.Events.GameLoop.Saving += Save;
        helper.Events.GameLoop.UpdateTicked += OnTick;
        helper.Events.GameLoop.UpdateTicked += FollowPlayer;
        helper.Events.GameLoop.DayStarted += (_, _) => RenewCollectionFuel();
        helper.Events.GameLoop.UpdateTicked += (_, e) => { if (e.IsMultipleOf(60)) RenewCollectionFuel(); };
        helper.Events.GameLoop.DayEnding += (_, _) => CancelPending();
        helper.Events.Player.Warped += (_, e) =>
        {
            if (e.IsLocalPlayer)
            {
                CancelPending();
                if (!ObserveNativeScene() && !eventRecovery.Pending) BeginMap(e.NewLocation);
            }
        };
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => Reset();
        helper.Events.Display.RenderingStep += Draw;
#if ROBOTICS_MOBILE_DEBUG
        helper.Events.Display.RenderedHud += (_, e) =>
        {
            if (!ShowMobileSpawn) return;
            e.SpriteBatch.Draw(Game1.staminaRect, MobileSpawnBounds, Color.DarkGreen);
            e.SpriteBatch.DrawString(Game1.smallFont, "+ Bot", new Vector2(MobileSpawnBounds.X + 8, MobileSpawnBounds.Y + 8), Color.White);
        };
#endif
        helper.Events.Input.ButtonPressed += Interact;
        Monitor.Log(T("mod.loaded"), LogLevel.Info);
    }

    private string T(string key, object? tokens = null) => Helper.Translation.Get(key, tokens);

    private void Reset()
    {
        animationTime = 0;
        CloseRobotMenu();
        pressure.Clear();
        ClearMissions();
        CancelPending();
        followers.Clear();
        arrivals.Reset();
        eventRecovery.Take();
        localFleet.Clear();
        activeMap = null;
        activeId = null;
        removalPreview = null;
        session = null;
        dirty = false;
    }

    private void Load(object? sender, SaveLoadedEventArgs e)
    {
        Reset();
        if (Context.IsMultiplayer || !Context.IsMainPlayer)
            return;
        try
        {
            var data = Helper.Data.ReadSaveData<RobotSave>(SaveKey) ?? RobotSave.Empty();
            if (!data.IsValid())
                throw new FormatException(T("error.schema"));
            session = data.Upgrade();
            dirty = data.Schema != session.Schema;
            BeginMap(Game1.currentLocation, loading: true);
        }
        catch (Exception ex)
        {
            Monitor.Log(T("error.load") + Environment.NewLine + ex, LogLevel.Error);
        }
    }

    private void Save(object? sender, SavingEventArgs e)
    {
        if (!dirty || session is null || Context.IsMultiplayer || !Context.IsMainPlayer)
            return;
        try
        {
            Helper.Data.WriteSaveData(SaveKey, session);
            dirty = false;
        }
        catch (Exception ex)
        {
            Monitor.Log(T("error.save") + Environment.NewLine + ex, LogLevel.Error);
        }
    }

    private bool Ready => Context.IsWorldReady && Context.IsMainPlayer && !Context.IsMultiplayer && session is not null;
    private static bool IsFarmExterior => Game1.currentLocation is Farm { NameOrUniqueName: "Farm" };
    internal static string MapId(GameLocation map) => map is StardewValley.Locations.MineShaft mine
        ? $"{map.NameOrUniqueName}#mine-{mine.mineLevel}" : map.NameOrUniqueName;

    private void BeginMap(GameLocation? map, bool loading = false)
    {
        CloseRobotMenu();
        pressure.Clear();
        refreshTravel = true;
        if (activeId is not null && session?.Robots is { } fleet)
            mapWalkers.Leave(activeId, fleet);
        activeMap = map;
        activeId = map is null ? null : MapId(map);
        removalPreview = null;
        localFleet.Clear();
        followers = activeId is null ? new() : mapWalkers.For(activeId);
        if (session?.Robots is not { } robots) return;
        var id = activeId;
        // A normal saved map retains its positions. Dynamic floors can be regenerated.
        arrivals.Begin(loading && map?.Map is not null && map is not StardewValley.Locations.MineShaft
            ? robots.Where(b => b.Location != id || !CanWalk(map, new Tile(b.X,b.Y))) : robots,
            b => b.Location == id && map?.Map is not null && !CanWalk(map, new Tile(b.X,b.Y)));
        placeImmediately = true;
    }

    private bool Visible(FarmBot bot) => activeMap == Game1.currentLocation && activeMap is not null
        && bot.Location == activeId && !arrivals.Waiting(bot.Id);

    private static bool CanWalk(GameLocation map, Tile tile)
    {
        if (!map.isTileOnMap(tile.X,tile.Y)) return false;
        var back = map.Map.GetLayer("Back")?.Tiles[tile.X,tile.Y];
        var deck = map.Map.GetLayer("Buildings")?.Tiles[tile.X,tile.Y];
        bool openDeck = deck != null && (deck.Properties.ContainsKey("Passable") ||
            deck.TileIndexProperties.ContainsKey("Passable") || deck.TileIndexProperties.ContainsKey("Shadow"));
        if (back == null || back.Properties.ContainsKey("TemporaryBarrier") ||
            back.Properties.ContainsKey("Passable") || back.TileIndexProperties.ContainsKey("Passable") ||
            !NavigationSurface.Allows(map.isWaterTile(tile.X,tile.Y), deck != null, openDeck)) return false;
        var point = new Vector2(tile.X,tile.Y);
        return (!map.IsTileBlockedBy(point, CollisionMask.All, CollisionMask.All, false) ||
            (deck?.Properties.ContainsKey("Passable") == true && !map.IsTileOccupiedBy(point, CollisionMask.All, CollisionMask.All, false)))
            && !map.warps.Any(w => w.X == tile.X && w.Y == tile.Y)
            && map.doesTileHaveProperty(tile.X,tile.Y,"TouchAction","Back") is null;
    }

    private SpawnContext InspectSpawn() => new(Context.IsWorldReady, Context.IsMainPlayer,
        Context.IsMultiplayer, session is not null, IsFarmExterior, Game1.eventUp,
        Game1.game1.IsActive, Game1.paused, Game1.activeClickableMenu is not null,
        Game1.dialogueUp, Context.IsPlayerFree);

    private void Diagnose(string stage, SpawnContext state)
    {
        var location = Game1.currentLocation;
        Monitor.Log($"robot_spawn [{stage}] blocker={state.Blocker() ?? "none"}", LogLevel.Info);
        foreach (var detail in new[]
        {
            $"Context.IsWorldReady={state.WorldReady}", $"Context.IsMainPlayer={state.MainPlayer}",
            $"Context.IsMultiplayer={state.Multiplayer}", $"sessionLoaded={state.SessionLoaded}",
            $"Game1.currentLocation={location?.NameOrUniqueName ?? "null"} ({location?.GetType().FullName ?? "null"})",
            $"isFarmExterior={state.IsFarm}", $"Context.IsPlayerFree={state.PlayerFree}",
            $"Game1.activeClickableMenu={Game1.activeClickableMenu?.GetType().FullName ?? "null"}",
            $"Game1.dialogueUp={state.DialogueUp}", $"Game1.eventUp={state.EventUp}",
            $"Game1.game1.IsActive={state.WindowActive}", $"Game1.paused={state.Paused}"
        })
            Monitor.Log($"robot_spawn [{stage}] {detail}", LogLevel.Debug);
    }

    private void CancelPending()
    {
        if (!pendingSpawn.Cancel()) return;
        Monitor.Log(T("spawn.cancelled"), LogLevel.Info);
    }

    private void Spawn(string command, string[] args)
    {
        var state = InspectSpawn();
        Diagnose(command, state);
        ExpirePending();
        string name = args.Length == 0 ? FarmBot.Mk1 : string.Join(" ", args).Trim();
        if (!RobotSave.IsValidName(name))
        {
            Monitor.Log(T("error.name"), LogLevel.Info);
            return;
        }
        if (pendingSpawn.HasRequest)
        {
            Monitor.Log(T("spawn.pending"), LogLevel.Info);
            return;
        }
        var blocker = state.Blocker();
        if (SpawnContext.CanWait(blocker))
        {
            pendingSpawn.TryEnqueue(name, Environment.TickCount64);
            Monitor.Log(T("spawn.wait"), LogLevel.Info);
            return;
        }
        FinishSpawn(name, blocker);
    }

    private void ExpirePending()
    {
        if (pendingSpawn.Expire(Environment.TickCount64))
            Monitor.Log(T("spawn.timeout"), LogLevel.Info);
    }

    private void OnTick(object? sender, UpdateTickedEventArgs e)
    {
        if (!pendingSpawn.HasRequest) return;
        ExpirePending();
        if (!pendingSpawn.HasRequest) return;
        var state = InspectSpawn();
        var blocker = state.Blocker();
        string? name = pendingSpawn.TakeResolved(blocker);
        if (name is null) return;
        Diagnose("tick", state);
        FinishSpawn(name, blocker);
    }

    private bool ObserveNativeScene()
    {
        bool wasPending = eventRecovery.Pending;
        bool active = eventRecovery.Observe(NativeSceneActive);
        if (active && !wasPending && config.EnableDebugTools)
            Monitor.Log($"Robot travel paused for native event at {activeId}.", LogLevel.Debug);
        return active;
    }

    private void FollowPlayer(object? sender, UpdateTickedEventArgs e)
    {
        if (!Ready || ObserveNativeScene() || Game1.currentLocation?.Map is null || !Context.IsPlayerFree || Game1.paused || !Game1.game1.IsActive
            || session!.Robots!.Count == 0) return;
        animationTime += Math.Clamp(Game1.currentGameTime.ElapsedGameTime.TotalSeconds, 0, .1);
        var map = Game1.currentLocation;
        var id = MapId(map);
        if (string.IsNullOrWhiteSpace(id)) return;
        bool recovering = eventRecovery.Take();
        if (recovering || !ReferenceEquals(map, activeMap) || activeId != id) BeginMap(map);
        if (recovering && config.EnableDebugTools)
            Monitor.Log($"Robot travel resumed after native event at {id}. Followers pending: {arrivals.Pending}.", LogLevel.Debug);
        walkability.Clear();
        bool Walkable(Tile tile)
        {
            if (walkability.TryGetValue(tile, out bool valid)) return valid;
            valid = CanWalk(map, tile);
            walkability[tile] = valid;
            return valid;
        }
        var player = Game1.player;
        var center = new Tile(player.TilePoint.X, player.TilePoint.Y);
        if (arrivals.Pending && (placeImmediately || e.IsMultipleOf(60)) && map.isTileOnMap(center.X,center.Y))
        {
            placeImmediately = false;
            bool Unavailable(Tile t) => followers.Reserved(t) || map.objects.ContainsKey(new Vector2(t.X,t.Y))
                || map.doesTileHaveProperty(t.X,t.Y,"Action","Buildings") is not null;
            dirty |= arrivals.Place(session.Robots, id, center, Walkable, Unavailable);
        }
        localFleet.Clear();
        foreach (var bot in session.Robots)
            if (Visible(bot)) localFleet.Add(bot);
        PlanCollection(map, center);
        double tilesPerSecond = Math.Clamp(player.getMovementSpeed() * 60d / Game1.tileSize, 2, 12);
        if (session.Robots.Any(b => b.Mission is not null))
        {
            RunMissions(map, center, tilesPerSecond, e);
            return;
        }
        dirty |= followers.Update(localFleet, center,
            Game1.currentGameTime.ElapsedGameTime.TotalSeconds, tilesPerSecond, Walkable, collectionGoals: collectionGoals);
    }

    private (double X, double Y) Position(FarmBot bot) =>
        followers.Get(bot.Id)?.Position(bot) ?? (bot.X, bot.Y);

    private void FinishSpawn(string name, string? blocker)
    {
        if (blocker is not null)
        {
            Monitor.Log(T("spawn.block." + blocker), LogLevel.Info);
            return;
        }
        var bot = PlaceRobot((Farm)Game1.currentLocation, name, Game1.player.TilePoint.X,
            Game1.player.TilePoint.Y, Game1.player.FacingDirection);
        if (bot is null) Monitor.Log(T("error.full"), LogLevel.Info);
    }

    private FarmBot? PlaceRobot(Farm farm, string name, int anchorX, int anchorY, int facing)
    {
        bool CanPlace(int x, int y)
        {
            var tile = new Vector2(x, y);
            return !followers.Reserved(new Tile(x, y)) && farm.isTileOnMap(tile) && !farm.isWaterTile(x, y)
                && farm.CanItemBePlacedHere(tile, false, CollisionMask.All, CollisionMask.None, ignorePassablesExactly: true)
                && !farm.warps.Any(warp => warp.X == x && warp.Y == y);
        }
        var bot = session!.Spawn(name, anchorX, anchorY, facing, CanPlace);
        if (bot is not null)
        {
            dirty = true;
            Monitor.Log(T("spawned", new { bot.Name, bot.Id, bot.X, bot.Y }), LogLevel.Info);
        }
        return bot;
    }

    private void Remove(string command, string[] args)
    {
        if (!Ready)
        {
            Monitor.Log(T("error.session"), LogLevel.Info);
            return;
        }
        if (args.Length != 1 || !Guid.TryParse(args[0], out var id))
        {
            Monitor.Log(T("help.remove"), LogLevel.Info);
            return;
        }
        var bot = session!.Robots!.FirstOrDefault(b => b.Id == id);
        bool removed = RobotCargo.TryRemove(Game1.player.team, session, id);
        if (bot is not null && !removed)
        {
            Monitor.Log(T(bot.Mission is not null ? "mission.active" : RobotHat.Occupied(Game1.player.team,id) ? "hat.guard" : "error.cargo"), LogLevel.Info);
            return;
        }
        if (Game1.activeClickableMenu is RobotMenu menu && menu.RobotId == id) CloseRobotMenu();
        if (bot is not null)
        {
            pressure.Forget(bot.Id);
            localFleet.Remove(bot);
            if (Visible(bot)) followers.Remove(bot);
            arrivals.Forget(bot.Id);
            if (removalPreview == bot.Id) removalPreview = null;
        }
        dirty |= removed;
        Monitor.Log(T(removed ? "removed" : "error.missing", new { id }), LogLevel.Info);
    }

    private void ListRobots(string command, string[] args)
    {
        if (!Ready) { Monitor.Log(T("error.session"), LogLevel.Info); return; }
        if (session!.Robots!.Count == 0) Monitor.Log(T("list.empty"), LogLevel.Info);
        foreach (var bot in session.Robots)
            Monitor.Log(T("list.row", new { bot.Name, bot.Id, bot.Location, bot.X, bot.Y }), LogLevel.Info);
    }

    private void RemoveNearest(string command, string[] args)
    {
        if (!Ready) { Monitor.Log(T("error.session"), LogLevel.Info); return; }
        var player = Game1.player.Tile;
        var nearest = MapArrival.Nearest(session!.Robots!.Where(Visible), b =>
        {
            var at = Position(b);
            return Math.Abs(player.X - at.X) + Math.Abs(player.Y - at.Y);
        });
        if (args.Length == 0)
        {
            removalPreview = nearest?.Id;
            Monitor.Log(nearest is null ? T("nearest.none") : T("nearest.preview", new { nearest.Name, nearest.Id }), LogLevel.Info);
            return;
        }
        if (args.Length == 2 && args[0] == "confirm" && Guid.TryParse(args[1], out var requested)
            && MapArrival.Confirm(removalPreview, requested, nearest))
            Remove(command, new[] { requested.ToString() });
        else
            Monitor.Log(T("help.nearest"), LogLevel.Info);
        removalPreview = null;
    }

    private void Draw(object? sender, RenderingStepEventArgs e)
    {
        if (e.Step != RenderSteps.World_Sorted || !Ready || NativeSceneActive)
            return;
        foreach (var bot in session!.Robots!)
        {
            if (!Visible(bot)) continue;
            var position = Position(bot);
            var state = followers.Get(bot.Id);
            var pose = RobotAnimation.Sample(state?.Gait ?? 0, state?.Next is not null,
                animationTime, unchecked((uint)bot.Id.GetHashCode()));
            bool gesturing = gestures.TryGetValue(bot.Id,out var gesture);
            var transaction = gesturing ? RobotTransactionAnimation.Sample(animationTime-gesture.Start,gesture.Kind) : default;
            if (transaction.Active) pose = new RobotPose(0,0,0,transaction.HeadY);
            int frame = pose.Frame;
            var source = new Rectangle(frame * 16, (state?.Facing ?? 2) * 24, 16, 24);
            Vector2 foot = new(((float)position.X + .5f) * Game1.tileSize, ((float)position.Y + 1) * Game1.tileSize);
            if (!Utility.isOnScreen(foot, Game1.tileSize * 2))
                continue;
            var screen = Game1.GlobalToLocal(Game1.viewport,foot);
            float depth = foot.Y / 10000f;
            // Native shadow remains on the ground, independent of the upper body.
            var shadow = Game1.shadowTexture;
            e.SpriteBatch.Draw(shadow,screen-new Vector2(0,3),null,Color.White*.45f,0f,
                new Vector2(shadow.Width/2f,shadow.Height/2f),
                new Vector2(44f/shadow.Width,14f/shadow.Height),SpriteEffects.None,depth-.00001f);
            var hat = RobotHat.Get(Game1.player.team,bot.Id);
            int facing = state?.Facing ?? 2;
            int trim = hat is null ? 0 : facing is 1 or 3 ? 4 : 5;
            // Split at the neck: idle curiosity moves the head, never the feet/hitbox.
            // One overlapping neck row keeps a raised head connected to the torso.
            var body = new Rectangle(source.X,source.Y+11,16,13);
            var head = new Rectangle(0,source.Y+trim,16,12-trim);
            var bodyScreen = screen + new Vector2(0,pose.BodyY*Game1.pixelZoom);
            var headScreen = bodyScreen + new Vector2(pose.HeadX,pose.HeadY)*Game1.pixelZoom;
            e.SpriteBatch.Draw(sprite,bodyScreen,body,Color.White,0f,new Vector2(8,13),
                Game1.pixelZoom,SpriteEffects.None,depth);
            e.SpriteBatch.Draw(sprite,headScreen,head,Color.White,0f,new Vector2(8,24-trim),
                Game1.pixelZoom,SpriteEffects.None,depth);
            if (transaction.Active)
            {
                // Present the transferred item toward the robot's facing direction.
                var direction = facing == 1 ? new Vector2(1,0) : facing == 3 ? new Vector2(-1,0) :
                    facing == 0 ? new Vector2(0,-1) : new Vector2(0,1);
                var itemPosition = screen + direction*transaction.Reach - new Vector2(32,64+transaction.Lift);
                gesture.Item.drawInMenu(e.SpriteBatch,itemPosition,.65f,transaction.Alpha,
                    facing == 0 ? depth-.000002f : depth+.000002f,StackDrawType.Hide,Color.White,false);
            }
            if (hat is not null)
            {
                // Hat.draw uses a 20px canvas, origin (3,3), offset (10,10) and internal zoom 3.
                float zoom = Game1.pixelZoom;
                var crown = headScreen + new Vector2(facing == 1 ? -zoom : facing == 3 ? zoom : 0,(trim-24)*zoom);
                var hatPosition = crown - new Vector2(7*zoom+10,7*zoom+10);
                hat.draw(e.SpriteBatch,hatPosition,zoom/3f,1f,depth+0.000001f,facing,false);
            }
        }
    }

    private bool BlocksPlayer(GameLocation map, Rectangle next)
    {
        if (map != activeMap || !Ready || !Context.IsPlayerFree || NativeSceneActive) return false;
        var current = Game1.player.GetBoundingBox();
        bool blocked = false;
        foreach (var bot in localFleet)
        {
            var at = Position(bot);
            var feet = new Rectangle((int)Math.Round(at.X * 64) + 10, (int)Math.Round(at.Y * 64) + 36, 44, 24);
            if (!next.Intersects(feet) || current.Intersects(feet)) continue;
            blocked |= pressure.Blocks(bot, Environment.TickCount64, Game1.ticks);
        }
        return blocked;
    }

#if ROBOTICS_MOBILE_DEBUG
    private bool ShowMobileSpawn => config.EnableDebugTools && config.ShowMobileSpawnButton && Ready && Context.IsMainPlayer && Context.IsPlayerFree && !Game1.eventUp;
    private Rectangle MobileSpawnBounds => new(Game1.uiViewport.Width / 2 - 40, 8, 80, 48);
#endif
#if ROBOTICS_ANDROID
    private void TraceInput(string phase, SButton button)
    {
        if (!Context.IsWorldReady) return;
        Monitor.Log($"Mobile input {phase} {button}: slot={Game1.player.CurrentToolIndex}, menu={Game1.activeClickableMenu?.GetType().Name}, entry={Game1.textEntry?.GetType().Name}, focus={Game1.keyboardDispatcher?.Subscriber?.GetType().Name}", LogLevel.Debug);
    }
#endif

    private void Interact(object? sender, ButtonPressedEventArgs e)
    {
#if ROBOTICS_MOBILE_DEBUG
        if (e.Button == SButton.MouseLeft && ShowMobileSpawn && MobileSpawnBounds.Contains(Game1.getMouseX(), Game1.getMouseY()))
        {
            Helper.Input.Suppress(e.Button);
            Spawn("mobile-debug", Array.Empty<string>());
            return;
        }
#endif
        if (config.EnableDebugTools && e.Button == config.DebugSpawnKey && Context.IsWorldReady)
        {
            Helper.Input.Suppress(e.Button);
            Spawn("debug-key", Array.Empty<string>());
            return;
        }
        bool pad = e.Button.TryGetController(out _);
        if (pad && Game1.activeClickableMenu is RobotMenu menu && Game1.textEntry is null && menu.HandlePad(e.Button))
        {
            Helper.Input.Suppress(e.Button);
            return;
        }
        bool pointer = e.Button == SButton.MouseRight;
#if ROBOTICS_ANDROID
        pointer |= e.Button == SButton.MouseLeft;
#endif
        if (!Ready || !Context.IsPlayerFree || NativeSceneActive || !(pointer || e.Button.IsActionButton()))
            return;
        var playerTile = Game1.player.TilePoint;
        var tile = pointer
            ? new Tile((int)e.Cursor.Tile.X, (int)e.Cursor.Tile.Y)
            : RobotControls.Ahead(new Tile(playerTile.X, playerTile.Y), Game1.player.FacingDirection);
        if (Math.Abs(tile.X - Game1.player.Tile.X) > 1 || Math.Abs(tile.Y - Game1.player.Tile.Y) > 1)
            return;
        if (OfferRepair(tile)) { Helper.Input.Suppress(e.Button); return; }
        var bot = session!.Robots!.FirstOrDefault(b =>
        {
            if (!Visible(b)) return false;
            var at = Position(b);
            return Math.Floor(at.X + .5) == tile.X && Math.Floor(at.Y + .5) == tile.Y;
        });
        if (bot is null)
            return;
        if (Game1.player.CursorSlotItem is not null) return;
#if ROBOTICS_ANDROID
        if (config.TraceMobileInput) TraceInput("robot intercept", e.Button);
#endif
        Helper.Input.Suppress(e.Button);
        Game1.activeClickableMenu = new RobotMenu(bot, sprite, RobotCargo.Open(bot), () =>
        {
            var at = Position(bot);
            var visibleTile = new Tile((int)Math.Floor(at.X + .5), (int)Math.Floor(at.Y + .5));
            followers.Remove(bot);
            if (!bot.Waiting && CanWalk(Game1.currentLocation, visibleTile))
            {
                bot.X = visibleTile.X;
                bot.Y = visibleTile.Y;
            }
            bot.Waiting = !bot.Waiting;
            dirty = true;
        }, () => dirty = true, selection => Dispatch(bot,selection), (npc,slot,sig) => DispatchGift(bot,npc,slot,sig), () => Remove("ui",new[] { bot.Id.ToString() }), () => { bot.AutoCollect = !bot.AutoCollect; dirty = true; RenewCollectionFuel(); }, () =>
        {
            bot.PlayerCollision = !bot.PlayerCollision;
            pressure.Forget(bot.Id);
            dirty = true;
        }, session!.Chests, order => { if (bot.Mission is null && MissionTravel.Supported(activeMap)) { bot.Mission = new RobotMission { Robot = bot.Id, Logistics = order }; StartTravel(bot); } }, purchase => { if (bot.Mission is null && MissionTravel.Supported(activeMap)) { bot.Mission = new RobotMission { Robot = bot.Id, Shopping = purchase }; StartTravel(bot); } }, (order,selection) =>
        {
            if (bot.Mission != null || !MissionTravel.Supported(activeMap) || CommunityDonations.Center() == null) return;
            bot.Mission = RobotCargo.ReserveCommunity(bot.Id,order,RobotCargo.Open(bot),selection);
            StartTravel(bot);
        }, key => T(key), ex => Monitor.Log(ex.ToString(), LogLevel.Error));
    }

    private static void CloseRobotMenu()
    {
        if (Game1.activeClickableMenu is RobotMenu menu) menu.exitThisMenu(false);
    }
}
