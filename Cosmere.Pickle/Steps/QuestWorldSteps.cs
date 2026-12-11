using Cosmere.Core.Def;
using Cosmere.Core.Quest;
using Cosmere.Core.Util;
using Cosmere.Pickle.Lookup;
using Cosmere.System.Roshar.Comp.Game;
using InterstellarFramework.Planets;
using RimWorks.Pickle;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class QuestWorldSteps {
    private const string EmptyBodyError = "no faction able to settle it, so it would be empty";

    private static Map? secondColony;

    private static Planet? tradedPlanet;

    private static PlanetDef? tradedDefBefore;

    [Given("a second colony on the planet {string}")]
    public static void FoundSecondColony(PickleContext ctx, string planetDefName) {
        Planet? planet = Interstellar.All.FirstOrDefault(p => p.def?.defName == planetDefName);
        ctx.Require(
            planet != null,
            $"no planet has the def '{planetDefName}'; this system holds " +
            string.Join(", ", Interstellar.All.Select(p => p.def?.defName ?? "a planet with no def")));

        PlanetTile tile = FreeTileOn(planet!);
        ctx.Require(tile.Valid, $"no free settleable tile on '{planetDefName}' in 200 draws per layer");

        SettleUtility.AddNewHome(tile, Faction.OfPlayer);
        secondColony = GetOrGenerateMapUtility.GetOrGenerateMap(tile, Find.World.info.initialMapSize, null);
        ctx.Require(secondColony != null, $"no map was generated for the second colony on '{planetDefName}'");
        ctx.Require(secondColony!.IsPlayerHome, "the second colony's map is not a player home");
    }

    [Given("the colony and the second colony trade planets")]
    public static void TradePlanets(PickleContext ctx) {
        Map map = RequireSecondColony(ctx);
        Planet? colonyPlanet = PlanetContext.For(ColonyMap(ctx));
        Planet? secondPlanet = PlanetContext.For(map);
        ctx.Require(colonyPlanet != null && secondPlanet != null, "a colony map is on no planet, so there is no def to trade");
        ctx.Require(colonyPlanet != secondPlanet, "both colonies are on one planet, so trading defs changes nothing");

        PlanetDef? colonyDef = colonyPlanet!.def;
        PlanetDef? secondDef = secondPlanet!.def;
        ctx.Require(colonyDef != null && secondDef != null, "a colony's planet has no def to trade");

        WorldSteps.SwapColonyPlanet(ctx, secondDef!);
        tradedPlanet = secondPlanet;
        tradedDefBefore = secondDef;
        secondPlanet.def = colonyDef;
    }

    [Then("the quest pool of the colony map holds {string}")]
    public static void AssertColonyPoolHolds(PickleContext ctx, string quest) {
        AssertPool(ctx, ColonyMap(ctx), "the colony map", quest, true);
    }

    [Then("the quest pool of the second colony does not hold {string}")]
    public static void AssertSecondColonyPoolLacks(PickleContext ctx, string quest) {
        AssertPool(ctx, RequireSecondColony(ctx), "the second colony", quest, false);
    }

    [When("the Nightwatcher valley is placed again with a second colony in the game")]
    public static void PlaceValleyAgain(PickleContext ctx) {
        RequireSecondColony(ctx);
        NightwatcherValleyPlacer? placer = Current.Game.GetComponent<NightwatcherValleyPlacer>();
        ctx.Require(placer != null, "the game has no NightwatcherValleyPlacer");

        List<WorldObject> valleys = Valleys(ctx);
        for (int i = 0; i < valleys.Count; i++) {
            valleys[i].Destroy();
        }

        placer!.LoadedGame();
    }

    [Then("with a second colony in the game there is one Nightwatcher valley, on the world {string}")]
    public static void AssertOneValleyOn(PickleContext ctx, string world) {
        RequireSecondColony(ctx);
        List<WorldObject> valleys = Valleys(ctx);
        CosmereWorldDef? here = valleys.Count == 1 ? WorldUtility.For(valleys[0].Tile) : null;

        CosmereLookup.AssertThat(
            ctx,
            valleys.Count == 1 && here?.defName == world,
            $"there should be one Nightwatcher valley, on the world '{world}'",
            () => valleys.Count == 1
                ? $"it is on '{here?.defName ?? "no world"}'"
                : $"there are {valleys.Count} valleys");
    }

    [Then("the only errors logged with a second colony in the game are the ISF empty body errors")]
    public static void AssertOnlyEmptyBodyErrors(PickleContext ctx) {
        List<string> others = [];
        IReadOnlyList<string> errors = LogWatch.ErrorsSinceArmed;
        for (int i = 0; i < errors.Count; i++) {
            if (!errors[i].Contains(EmptyBodyError)) others.Add(errors[i]);
        }

        CosmereLookup.AssertThat(
            ctx,
            others.Count == 0,
            "the only errors logged should be the ISF empty body error",
            () => $"{others.Count} other error(s) were logged: " + string.Join(" | ", others));
    }

    /// <summary>Removes the second colony and puts back the def its planet had before a trade.</summary>
    [AfterScenario]
    public static void RemoveSecondColony() {
        if (tradedPlanet != null) {
            tradedPlanet.def = tradedDefBefore;
            tradedPlanet = null;
            tradedDefBefore = null;
        }

        if (secondColony == null) return;

        Map map = secondColony;
        secondColony = null;
        MapParent parent = map.Parent;
        if (Find.Maps.Contains(map)) Current.Game.DeinitAndRemoveMap(map, false);
        if (parent is { Destroyed: false, Spawned: true }) parent.Destroy();
    }

    private static void AssertPool(PickleContext ctx, Map map, string where, string quest, bool expected) {
        CosmereQuestDef def = CosmereLookup.RequireDef<CosmereQuestDef>(quest);
        CosmereQuestManager? manager = Current.Game?.GetComponent<CosmereQuestManager>();
        ctx.Require(manager != null, "no game is loaded, so there is no CosmereQuestManager to ask");

        QuestWorldState state = manager!.BuildWorldState(map);
        bool eligible = CosmereQuestEligibility.IsEligible(def.ToCandidate(), state);

        CosmereLookup.AssertThat(
            ctx,
            eligible == expected,
            $"the quest pool of {where} should {(expected ? string.Empty : "not ")}hold '{quest}'",
            () => $"it {(eligible ? "does" : "does not")}; the snapshot reads the world '{state.world ?? "none"}' " +
                  $"and {where} is on '{WorldUtility.For(map)?.defName ?? "no world"}'");
    }

    private static List<WorldObject> Valleys(PickleContext ctx) {
        WorldObjectDef? def = DefDatabase<WorldObjectDef>.GetNamedSilentFail("Cosmere_Roshar_NightwatcherValley");
        ctx.Require(def != null, "no WorldObjectDef named 'Cosmere_Roshar_NightwatcherValley'");

        List<WorldObject> found = [];
        List<WorldObject> all = Find.WorldObjects.AllWorldObjects;
        for (int i = 0; i < all.Count; i++) {
            if (all[i].def == def) found.Add(all[i]);
        }

        return found;
    }

    private static PlanetTile FreeTileOn(Planet planet) {
        foreach (int layerId in planet.layerIds) {
            if (!Find.WorldGrid.PlanetLayers.TryGetValue(layerId, out PlanetLayer? layer)) continue;

            for (int i = 0; i < 200; i++) {
                PlanetTile tile = new PlanetTile(Rand.Range(0, layer.TilesCount), layer);
                if (TileFinder.IsValidTileForNewSettlement(tile) && Find.WorldObjects.MapParentAt(tile) == null) return tile;
            }
        }

        return PlanetTile.Invalid;
    }

    private static Map RequireSecondColony(PickleContext ctx) {
        ctx.Require(secondColony != null, "there is no second colony; start with 'a second colony on the planet'");
        return secondColony!;
    }

    private static Map ColonyMap(PickleContext ctx) {
        Map? map = Find.Maps.FirstOrDefault(m => m.IsPlayerHome);
        ctx.Require(map != null, "the save has no colony map; tag the feature with @quickstart:");
        return map!;
    }
}
