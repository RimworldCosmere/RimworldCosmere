using Cosmere.Core.Def;
using Cosmere.Core.Util;
using Cosmere.Pickle.Lookup;
using Cosmere.System.Scadrial.Comp.Map;
using Cosmere.System.Scadrial.Incident;
using RimWorks.Pickle;
using RimWorld;
using Verse;
using ScadrialIncidents = Cosmere.System.Scadrial.IncidentDefOf;
using ScadrialMod = Cosmere.System.Scadrial.Mod;
using ScadrialPawnKinds = Cosmere.System.Scadrial.PawnKindDefOf;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class MistwraithArrivalSteps {
    private const int SideOffset = 3;

    private static float? chanceBeforeScenario;

    private static bool? mistsSettingBeforeScenario;

    [Given("the mists are gone from this world")]
    public static void RemoveMists(PickleContext ctx) {
        CosmereLookup.RequireShards(ctx);
        List<ShardDef> shards = FeatureDefOf.Cosmere_Feature_Mists!.anyOfShards;
        for (int i = 0; i < shards.Count; i++) {
            ShardUtility.Disable(shards[i]);
        }

        ctx.Require(
            !FeatureUtility.IsActive(FeatureDefOf.Cosmere_Feature_Mists, RequireMap(ctx)),
            "the mists feature should be off once its Shards are gone");
    }

    [Given("the mists are turned off in the mod settings")]
    public static void TurnOffMistsSetting(PickleContext ctx) {
        mistsSettingBeforeScenario ??= ScadrialMod.Settings.enableMists;
        ScadrialMod.Settings.enableMists = false;

        ctx.Require(!ScadrialMod.EnableMists, "the mists setting should read off");
    }

    [Then("the mists turn away incident {string}")]
    public static void AssertTurnedAway(PickleContext ctx, string defName) {
        IncidentDef def = CosmereLookup.RequireDef<IncidentDef>(defName);
        Map map = RequireMap(ctx);

        bool fired = def.Worker.TryExecute(StorytellerUtility.DefaultParmsNow(def.category, map));

        ctx.Assert(!fired, fired ? $"incident '{defName}' should have been refused, but it fired" : null);
    }

    /// <summary>Starts the mists on the current map with a set arrival chance. The def's own
    /// chance comes back after the scenario.</summary>
    /// <param name="ctx">The scenario's context.</param>
    /// <param name="chance">The chance, from 0 to 1, that a mistwraith comes with them.</param>
    [When("the mists begin with a mistwraith chance of {float}")]
    public static void BeginMists(PickleContext ctx, float chance) {
        MistsWatcher? watcher = RequireMap(ctx).GetComponent<MistsWatcher>();
        ctx.Require(watcher != null, "the current map has no MistsWatcher");

        MistwraithArrivalConfig config = Config();
        chanceBeforeScenario ??= config.chancePerNight;
        config.chancePerNight = chance;

        watcher!.StartMists();
    }

    [When("a wild mistwraith named {string} comes out of the mists beside {string}")]
    public static void SpawnBeside(PickleContext ctx, string name, string nickname) {
        Pawn colonist = CosmereLookup.RequirePawn(ctx, nickname);
        ctx.Require(colonist.Spawned, $"'{nickname}' is not on a map, so there is nowhere to put a mistwraith");

        Pawn mistwraith = PawnGenerator.GeneratePawn(ScadrialPawnKinds.Cosmere_Scadrial_Mistwraith);
        mistwraith.Name = new NameSingle(name);
        IntVec3 cell = colonist.Position + new IntVec3(SideOffset, 0, 0);
        if (!cell.Standable(colonist.Map)) cell = colonist.Position - new IntVec3(SideOffset, 0, 0);
        ctx.Require(cell.Standable(colonist.Map), $"no standable cell {SideOffset} to either side of '{nickname}'");
        GenSpawn.Spawn(mistwraith, cell, colonist.Map);

        CosmereLookup.AssertThat(
            ctx,
            mistwraith.Faction == null,
            $"the mistwraith '{name}' should have no faction",
            () => $"it belongs to {mistwraith.Faction?.Name}");
    }

    /// <summary>Puts the def's arrival chance and the mists setting back to what they were before the scenario.</summary>
    [AfterScenario]
    public static void Restore() {
        if (chanceBeforeScenario is float chance) {
            Config().chancePerNight = chance;
            chanceBeforeScenario = null;
        }

        if (mistsSettingBeforeScenario is bool setting) {
            ScadrialMod.Settings.enableMists = setting;
            mistsSettingBeforeScenario = null;
        }
    }

    private static MistwraithArrivalConfig Config() {
        return ScadrialIncidents.Cosmere_Scadrial_Incident_MistwraithWanders.GetModExtension<MistwraithArrivalConfig>();
    }

    private static Map RequireMap(PickleContext ctx) {
        Map? map = Find.CurrentMap;
        ctx.Require(map != null, "no current map; tag the feature with @quickstart: or load a save first");
        return map!;
    }
}
