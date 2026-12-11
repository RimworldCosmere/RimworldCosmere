using Concord;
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
        ShardUtility.Shards?.EnableDefaultShards(WorldUtility.ForStartPlanet(), ScenarioDefUtility.CurrentEra);
    }
}
