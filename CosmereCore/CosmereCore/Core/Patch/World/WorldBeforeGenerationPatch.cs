using Concord;
using Cosmere.Core.Comp.Game;
using Cosmere.Core.Def;
using Cosmere.Core.Util;
using RimWorld.Planet;

namespace Cosmere.Core.Patch;

/// <summary>
///     Enables the default Shards of the start planet's world before the world generates, so a
///     scenario that declares no Shards still starts with its world's set.
/// </summary>
[Patch(typeof(WorldGenerator))]
public static class WorldBeforeGenerationPatch {
    [Inject(At.Head, nameof(WorldGenerator.GenerateWorld))]
    private static void BeforeGenerateWorld() {
        EnableDefaultShards(WorldUtility.ForStartPlanet());
    }

    /// <summary>Enables the default Shards of <paramref name="world" /> for the scenario's era. Does nothing when a Shard is already enabled.</summary>
    public static void EnableDefaultShards(CosmereWorldDef? world) {
        Shards? shards = ShardUtility.Shards;
        if (world == null || shards == null || shards.enabledShards.Count > 0) return;

        List<ShardDef> starting = WorldUtility.StartingShards(world, ScenarioDefUtility.CurrentEra);
        for (int i = 0; i < starting.Count; i++) {
            shards.EnableShard(starting[i]);
        }

        Log.Info($"Enabled the default Shards of {world.defName}: {string.Join(", ", starting)}.");
    }
}
