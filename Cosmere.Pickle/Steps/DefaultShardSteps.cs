using System.Reflection;
using Cosmere.Core.Comp.Game;
using Cosmere.Core.Def;
using Cosmere.Core.Util;
using Cosmere.Pickle.Lookup;
using RimWorks.Pickle;

namespace Cosmere.Pickle.Steps;

/// <summary>The Shards a new world starts with when its scenario and its player chose none.</summary>
[PickleSteps]
public static class DefaultShardSteps {
    private static readonly FieldInfo DefaultShardsSettled =
        typeof(Shards).GetField("defaultShardsSettled", BindingFlags.NonPublic | BindingFlags.Instance)!;

    /// <summary>Turns every Shard off and forgets that the default Shards were settled, the state a new world is in when nothing chose one.</summary>
    /// <param name="ctx">The scenario's context.</param>
    [Given("no Shard is enabled before the default Shards are chosen")]
    public static void DisableEveryShard(PickleContext ctx) {
        Shards shards = CosmereLookup.RequireShards(ctx);
        shards.enabledShards.Clear();
        DefaultShardsSettled.SetValue(shards, false);
    }

    /// <summary>Turns each Shard off, the way a player clears every row of the Shard picker on the start page.</summary>
    /// <param name="ctx">The scenario's context.</param>
    [When("the player turns each Shard off on the start page")]
    public static void TurnEveryShardOff(PickleContext ctx) {
        CosmereLookup.RequireShards(ctx).enabledShards.Clear();
    }

    /// <summary>Runs what world generation runs first: the default Shards of a world, when no Shard is on.</summary>
    /// <param name="ctx">The scenario's context.</param>
    /// <param name="worldName">The CosmereWorldDef the new world starts on.</param>
    [When("a new world enables the default Shards of the world {string}")]
    public static void EnableDefaultShards(PickleContext ctx, string worldName) {
        CosmereLookup.RequireShards(ctx)
            .EnableDefaultShards(CosmereLookup.RequireDef<CosmereWorldDef>(worldName), ScenarioDefUtility.CurrentEra);
    }
}
