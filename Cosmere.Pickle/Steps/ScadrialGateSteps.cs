using System.Reflection;
using Cosmere.Core.Quest;
using Cosmere.Core.Util;
using Cosmere.Pickle.Lookup;
using Cosmere.System.Scadrial.Comp.Map;
using Cosmere.System.Scadrial.Util;
using Cosmere.System.Scadrial.World;
using RimWorks.Pickle;
using RimWorld;
using RimWorld.Planet;
using Verse;
using ScadrialMod = Cosmere.System.Scadrial.Mod;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class ScadrialGateSteps {
    private const string BeadIncident = "Cosmere_Scadrial_Incident_PreservationBead";

    private static readonly FieldInfo TickOfLastCanFireAnswer =
        typeof(IncidentWorker).GetField("lastCheckCanRunTick", BindingFlags.NonPublic | BindingFlags.Instance)!;

    [Then("the mists can start on the colony map")]
    public static void AssertMistsCanStart(PickleContext ctx) {
        AssertMists(ctx, true);
    }

    [Then("the mists cannot start on the colony map")]
    public static void AssertMistsCannotStart(PickleContext ctx) {
        AssertMists(ctx, false);
    }

    [Then("ash falls on the colony map")]
    public static void AssertAshFalls(PickleContext ctx) {
        AssertAsh(ctx, true);
    }

    [Then("no ash falls on the colony map")]
    public static void AssertNoAshFalls(PickleContext ctx) {
        AssertAsh(ctx, false);
    }

    [Then("a bead of Preservation can fall on the colony map")]
    public static void AssertBeadCanFall(PickleContext ctx) {
        AssertBead(ctx, true);
    }

    [Then("a bead of Preservation cannot fall on the colony map")]
    public static void AssertBeadCannotFall(PickleContext ctx) {
        AssertBead(ctx, false);
    }

    [Then("Ashmounts that throw ash stand on the colony's planet")]
    public static void AssertAshmountsStand(PickleContext ctx) {
        PlanetLayer layer = ColonyMap(ctx).Tile.Layer;
        List<WorldObject> objects = Find.WorldObjects.AllWorldObjects;
        int mounts = 0;
        for (int i = 0; i < objects.Count; i++) {
            if (objects[i].def == AshmountDefOf.Cosmere_Scadrial_WorldObject_Ashmount && objects[i].Tile.Layer == layer) {
                mounts++;
            }
        }

        CosmereLookup.AssertThat(
            ctx,
            mounts > 0,
            "Ashmounts should stand on the colony's planet",
            () => "world generation raised none on the colony's layer");
    }

    private static void AssertMists(PickleContext ctx, bool expected) {
        Map map = ColonyMap(ctx);
        bool enabled = MistsWatcher.Enabled(map);

        CosmereLookup.AssertThat(
            ctx,
            enabled == expected,
            expected ? "the mists should be able to start on the colony map" : "the mists should not be able to start on the colony map",
            () => $"they {(enabled ? "can" : "cannot")}; mists setting {ScadrialMod.EnableMists}, "
                + $"feature {FeatureUtility.IsActive(FeatureDefOf.Cosmere_Feature_Mists, map)}, world '{WorldUtility.For(map)?.defName ?? "none"}'");
    }

    private static void AssertAsh(PickleContext ctx, bool expected) {
        Map map = ColonyMap(ctx);
        bool falls = AshEra.CanAccumulate(map);

        CosmereLookup.AssertThat(
            ctx,
            falls == expected,
            expected ? "ash should fall on the colony map" : "no ash should fall on the colony map",
            () => $"ash {(falls ? "falls" : "does not fall")}; ashfall setting {ScadrialMod.EnableAshfall}, "
                + $"era '{CosmereQuestManager.FindActiveEra() ?? "none"}', "
                + $"feature {FeatureUtility.IsActive(FeatureDefOf.Cosmere_Feature_Ashfall, map)}, world '{WorldUtility.For(map)?.defName ?? "none"}'");
    }

    private static void AssertBead(PickleContext ctx, bool expected) {
        Map map = ColonyMap(ctx);
        IncidentDef def = CosmereLookup.RequireDef<IncidentDef>(BeadIncident);
        IncidentWorker worker = def.Worker;
        TickOfLastCanFireAnswer.SetValue(worker, -1);
        bool canFire = worker.CanFireNow(StorytellerUtility.DefaultParmsNow(def.category, map));

        CosmereLookup.AssertThat(
            ctx,
            canFire == expected,
            expected ? "a bead of Preservation should be able to fall on the colony map" : "no bead of Preservation should be able to fall on the colony map",
            () => $"the incident {(canFire ? "can" : "cannot")} fire; "
                + $"feature {FeatureUtility.IsActive(FeatureDefOf.Cosmere_Feature_PreservationBead, map)}, world '{WorldUtility.For(map)?.defName ?? "none"}'");
    }

    private static Map ColonyMap(PickleContext ctx) {
        Map? map = Find.AnyPlayerHomeMap;
        ctx.Require(map != null, "the save has no colony map; tag the feature with @quickstart:");
        return map!;
    }
}
