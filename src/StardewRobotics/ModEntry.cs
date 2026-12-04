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
    private bool dirty;
    private readonly MapArrival arrivals = new();
    private readonly List<FarmBot> localFleet = new();
    private GameLocation? activeMap;
    private string? activeId;
    private bool placeImmediately;
    private Guid? removalPreview;
    private readonly FarmFollowers followers = new();
    private readonly Dictionary<Tile, bool> walkability = new();
    private readonly SpawnQueue pendingSpawn = new();
    private readonly PushContact pressure = new();
    private ModConfig config = null!;

    public override void Entry(IModHelper helper)
    {
        RobotCollision.Install(ModManifest.UniqueID, BlocksPlayer);
        config = helper.ReadConfig<ModConfig>();
        sprite = helper.ModContent.Load<Texture2D>("assets/farmbot-walk.png");
        helper.ConsoleCommands.Add("robot_spawn", T("help.spawn"), Spawn);
        helper.ConsoleCommands.Add("robot_spawn_cancel", T("help.cancel"), (_, _) =>
        {
            ExpirePending();
            Monitor.Log(T(pendingSpawn.Cancel() ? "spawn.cancel.user" : "spawn.empty"), LogLevel.Info);
        });
        helper.ConsoleCommands.Add("robot_list", T("help.list"), ListRobots);
        helper.ConsoleCommands.Add("robot_remove_nearest", T("help.nearest"), RemoveNearest);
        helper.ConsoleCommands.Add("robot_remove", T("help.remove"), Remove);
        helper.Events.GameLoop.SaveLoaded += Load;
        helper.Events.GameLoop.Saving += Save;
        helper.Events.GameLoop.UpdateTicked += OnTick;
        helper.Events.GameLoop.UpdateTicked += FollowPlayer;
        helper.Events.GameLoop.DayEnding += (_, _) => CancelPending();
        helper.Events.Player.Warped += (_, e) =>
        {
            if (e.IsLocalPlayer)
            {
                CancelPending();
                BeginMap(e.NewLocation);
            }
        };
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => Reset();
        helper.Events.Display.RenderingStep += Draw;
        helper.Events.Input.ButtonPressed += Interact;
        Monitor.Log(T("mod.loaded"), LogLevel.Info);
    }

    private string T(string key, object? tokens = null) => Helper.Translation.Get(key, tokens);

    private void Reset()
    {
        CloseRobotMenu();
        pressure.Clear();
        ClearMissions();
        CancelPending();
        followers.Clear();
        arrivals.Reset();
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
    private static string MapId(GameLocation map) => map is StardewValley.Locations.MineShaft mine
        ? $"{map.NameOrUniqueName}#mine-{mine.mineLevel}" : map.NameOrUniqueName;

    private void BeginMap(GameLocation? map, bool loading = false)
    {
        CloseRobotMenu();
        pressure.Clear();
        refreshTravel = true;
        if (activeId is not null) remoteWalkers.Remove(activeId);
        if (map is not null) remoteWalkers.Remove(MapId(map));
        goals.Clear();
        activeMap = map;
        activeId = map is null ? null : MapId(map);
        removalPreview = null;
        localFleet.Clear();
        followers.Clear();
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
        if (!map.isTileOnMap(tile.X,tile.Y) || map.isWaterTile(tile.X,tile.Y)) return false;
        var point = new Vector2(tile.X,tile.Y);
        return !map.IsTileBlockedBy(point, CollisionMask.All, CollisionMask.All, false)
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

    private void FollowPlayer(object? sender, UpdateTickedEventArgs e)
    {
        if (!Ready || Game1.currentLocation?.Map is null || !Context.IsPlayerFree || Game1.paused || Game1.eventUp || !Game1.game1.IsActive
            || session!.Robots!.Count == 0) return;
        var map = Game1.currentLocation;
        var id = MapId(map);
        if (!ReferenceEquals(map, activeMap) || activeId != id) BeginMap(map);
        if (string.IsNullOrWhiteSpace(id)) return;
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
        double tilesPerSecond = Math.Clamp(player.getMovementSpeed() * 60d / Game1.tileSize, 2, 12);
        if (session.Robots.Any(b => b.Mission is not null))
        {
            RunMissions(map, center, tilesPerSecond, e);
            return;
        }
        dirty |= followers.Update(localFleet, center,
            Game1.currentGameTime.ElapsedGameTime.TotalSeconds, tilesPerSecond, Walkable);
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
        var farm = (Farm)Game1.currentLocation;
        bool CanPlace(int x, int y)
        {
            var tile = new Vector2(x, y);
            return !followers.Reserved(new Tile(x, y)) && farm.isTileOnMap(tile) && !farm.isWaterTile(x, y)
                && farm.CanItemBePlacedHere(tile, false, CollisionMask.All, CollisionMask.None, ignorePassablesExactly: true)
                && !farm.warps.Any(warp => warp.X == x && warp.Y == y);
        }
        var bot = session!.Spawn(name, Game1.player.TilePoint.X, Game1.player.TilePoint.Y,
            Game1.player.FacingDirection, CanPlace);
        if (bot is not null)
            dirty = true;
        Monitor.Log(bot is null ? T("error.full") : T("spawned", new { bot.Name, bot.Id, bot.X, bot.Y }), LogLevel.Info);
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
        if (e.Step != RenderSteps.World_Sorted || !Ready || Game1.eventUp)
            return;
        foreach (var bot in session!.Robots!)
        {
            if (!Visible(bot)) continue;
            var position = Position(bot);
            var state = followers.Get(bot.Id);
            int frame = state?.Next is null ? 0 : 1 + ((int)(state.Gait * 2) % 2);
            var source = new Rectangle(frame * 16, (state?.Facing ?? 2) * 24, 16, 24);
            Vector2 foot = new(((float)position.X + .5f) * Game1.tileSize, ((float)position.Y + 1) * Game1.tileSize);
            if (!Utility.isOnScreen(foot, Game1.tileSize * 2))
                continue;
            var screen = Game1.GlobalToLocal(Game1.viewport,foot);
            float depth = foot.Y / 10000f;
            var hat = RobotHat.Get(Game1.player.team,bot.Id);
            int facing = state?.Facing ?? 2;
            int trim = hat is null ? 0 : facing is 1 or 3 ? (frame == 1 ? 3 : 4) : 5;
            source.Y += trim;
            source.Height -= trim;
            e.SpriteBatch.Draw(sprite,screen,source,Color.White,0f,new Vector2(8,24-trim),
                Game1.pixelZoom,SpriteEffects.None,depth);
            if (hat is not null)
            {
                // Hat.draw uses a 20px canvas, origin (3,3), offset (10,10) and internal zoom 3.
                float zoom = Game1.pixelZoom;
                var crown = screen + new Vector2(facing == 1 ? -zoom : facing == 3 ? zoom : 0,(trim-24)*zoom);
                var hatPosition = crown - new Vector2(7*zoom+10,7*zoom+10);
                hat.draw(e.SpriteBatch,hatPosition,zoom/3f,1f,depth+0.000001f,facing,false);
            }
        }
    }

    private bool BlocksPlayer(GameLocation map, Rectangle next)
    {
        if (map != activeMap || !Ready || !Context.IsPlayerFree || Game1.eventUp) return false;
        var current = Game1.player.GetBoundingBox();
        bool blocked = false;
        foreach (var bot in localFleet)
        {
            var at = Position(bot);
            var feet = new Rectangle((int)Math.Round(at.X * 64) + 10, (int)Math.Round(at.Y * 64) + 36, 44, 24);
            if (!next.Intersects(feet) || current.Intersects(feet)) continue;
            blocked |= pressure.Blocks(bot.Id, Environment.TickCount64, Game1.ticks);
        }
        return blocked;
    }

    private void Interact(object? sender, ButtonPressedEventArgs e)
    {
        if (e.Button == config.DebugSpawnKey && Context.IsWorldReady)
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
        if (!Ready || !Context.IsPlayerFree || Game1.eventUp || !(e.Button == SButton.MouseRight || e.Button.IsActionButton()))
            return;
        var playerTile = Game1.player.TilePoint;
        var tile = e.Button == SButton.MouseRight
            ? new Tile((int)e.Cursor.Tile.X, (int)e.Cursor.Tile.Y)
            : RobotControls.Ahead(new Tile(playerTile.X, playerTile.Y), Game1.player.FacingDirection);
        if (Math.Abs(tile.X - Game1.player.Tile.X) > 1 || Math.Abs(tile.Y - Game1.player.Tile.Y) > 1)
            return;
        var bot = session!.Robots!.FirstOrDefault(b =>
        {
            if (!Visible(b)) return false;
            var at = Position(b);
            return Math.Floor(at.X + .5) == tile.X && Math.Floor(at.Y + .5) == tile.Y;
        });
        if (bot is null)
            return;
        Helper.Input.Suppress(e.Button);
        if (Game1.player.CursorSlotItem is not null) return;
        Game1.activeClickableMenu = new RobotMenu(bot, RobotCargo.Open(bot), () =>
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
        }, () => dirty = true, selection => Dispatch(bot,selection), (npc,slot,sig) => DispatchGift(bot,npc,slot,sig), () => Remove("ui",new[] { bot.Id.ToString() }), key => T(key), ex => Monitor.Log(ex.ToString(), LogLevel.Error));
    }

    private static void CloseRobotMenu()
    {
        if (Game1.activeClickableMenu is RobotMenu menu) menu.exitThisMenu(false);
    }
}
