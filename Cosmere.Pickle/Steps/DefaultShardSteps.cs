using Cosmere.Core.Comp.Game;
using Cosmere.Core.Def;
using Cosmere.Core.Patch;
using Cosmere.Pickle.Lookup;
using RimWorks.Pickle;

namespace Cosmere.Pickle.Steps;

/// <summary>The Shards a new world starts with when its scenario and its player chose none.</summary>
[PickleSteps]
public static class DefaultShardSteps {
    /// <summary>Turns every Shard off, the state a new world is in when nothing chose one.</summary>
    /// <param name="ctx">The scenario's context.</param>
    [Given("no Shard is enabled before the default Shards are chosen")]
    public static void DisableEveryShard(PickleContext ctx) {
        Shards shards = CosmereLookup.RequireShards(ctx);
        shards.enabledShards.Clear();
    }

    /// <summary>Runs what world generation runs first: the default Shards of a world, when no Shard is on.</summary>
    /// <param name="ctx">The scenario's context.</param>
    /// <param name="worldName">The CosmereWorldDef the new world starts on.</param>
    [When("a new world enables the default Shards of the world {string}")]
    public static void EnableDefaultShards(PickleContext ctx, string worldName) {
        CosmereLookup.RequireShards(ctx);
        WorldBeforeGenerationPatch.EnableDefaultShards(CosmereLookup.RequireDef<CosmereWorldDef>(worldName));
    }
}
