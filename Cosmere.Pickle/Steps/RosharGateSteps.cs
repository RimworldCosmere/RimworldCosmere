using Cosmere.Core.Def;
using Cosmere.Core.Util;
using Cosmere.Pickle.Lookup;
using RimWorks.Pickle;
using Verse;
using HighstormScheduler = Cosmere.System.Roshar.Comp.Map.HighstormScheduler;
using LesserSprenSpawner = Cosmere.System.Roshar.LesserSpren.MapComponent.LesserSprenSpawner;
using StormlightNetwork = Cosmere.System.Roshar.Comp.Map.StormlightNetwork;
using TrueSprenSpawner = Cosmere.System.Roshar.Comp.Map.TrueSprenSpawner;

namespace Cosmere.Pickle.Steps;

/// <summary>Whether the Roshar map components run on the colony map. Each reads the gate the
/// component itself checks, so a map on another world reads off.</summary>
[PickleSteps]
public static class RosharGateSteps {
    [Then("the highstorm schedule is {word}")]
    public static void AssertHighstormSchedule(PickleContext ctx, string state) {
        Map map = ColonyMap(ctx);
        HighstormScheduler? scheduler = map.GetComponent<HighstormScheduler>();
        ctx.Require(scheduler != null, "the colony map has no HighstormScheduler");

        bool on = scheduler!.IsScheduling;

        CosmereLookup.AssertThat(
            ctx,
            on == ExpectOn(ctx, state),
            $"the highstorm schedule should be {state}",
            () => $"it is {(on ? "on" : "off")}, next storm in {scheduler.TicksUntilNextStorm} ticks; {DescribePlace(ctx, map)}");
    }

    [Then("the Stormlight network that highstorms fill is {word}")]
    public static void AssertStormlightNetwork(PickleContext ctx, string state) {
        Map map = ColonyMap(ctx);
        StormlightNetwork? network = map.GetComponent<StormlightNetwork>();
        ctx.Require(network != null, "the colony map has no StormlightNetwork");

        bool on = network!.IsDistributing;

        CosmereLookup.AssertThat(
            ctx,
            on == ExpectOn(ctx, state),
            $"the Stormlight network should be {state}",
            () => $"it is {(on ? "on" : "off")} with {network.Networks.Count} grids; {DescribePlace(ctx, map)}");
    }

    [Then("the spren spawners are {word}")]
    public static void AssertSprenSpawners(PickleContext ctx, string state) {
        Map map = ColonyMap(ctx);
        TrueSprenSpawner? trueSpren = map.GetComponent<TrueSprenSpawner>();
        LesserSprenSpawner? lesserSpren = map.GetComponent<LesserSprenSpawner>();
        ctx.Require(trueSpren != null, "the colony map has no TrueSprenSpawner");
        ctx.Require(lesserSpren != null, "the colony map has no LesserSprenSpawner");

        bool trueOn = trueSpren!.IsSpawning;
        bool lesserOn = lesserSpren!.IsSpawning;
        bool expected = ExpectOn(ctx, state);

        CosmereLookup.AssertThat(
            ctx,
            trueOn == expected && lesserOn == expected,
            $"both spren spawners should be {state}",
            () => $"the true spren spawner is {(trueOn ? "on" : "off")} and the lesser spren spawner is {(lesserOn ? "on" : "off")}; {DescribePlace(ctx, map)}");
    }

    private static bool ExpectOn(PickleContext ctx, string state) {
        ctx.Require(state is "on" or "off", $"a state is 'on' or 'off'; got '{state}'");
        return state == "on";
    }

    private static string DescribePlace(PickleContext ctx, Map map) {
        CosmereWorldDef? world = WorldUtility.For(map);
        return $"the map is on '{world?.defName ?? "no world"}'; {CosmereLookup.DescribeShards(CosmereLookup.RequireShards(ctx))}";
    }

    private static Map ColonyMap(PickleContext ctx) {
        Map? map = Find.Maps.FirstOrDefault(m => m.IsPlayerHome);
        ctx.Require(map != null, "the save has no colony map; tag the feature with @quickstart:");
        return map!;
    }
}
