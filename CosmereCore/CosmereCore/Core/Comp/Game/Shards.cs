using Cosmere.Core.Def;
using Cosmere.Core.Entity;
using Cosmere.Core.Util;
using Verse;

namespace Cosmere.Core.Comp.Game;

public class Shards : GameComponent {
    public Dictionary<string, Shard> enabledShards = [];

    private bool defaultShardsSettled;

    private List<ShardDef> savedShardDefs = [];

    public Shards(Verse.Game game) { }

    /// <summary>Marks the default Shards as settled, so they are never applied in this game.</summary>
    public void SettleDefaultShards() {
        defaultShardsSettled = true;
    }

    /// <summary>
    ///     Enables the default Shards of <paramref name="world" /> for <paramref name="era" />, once per game and
    ///     only for a non-null world. Settles them without enabling any when a Shard is already on.
    /// </summary>
    public void EnableDefaultShards(CosmereWorldDef? world, EraDef? era) {
        if (defaultShardsSettled || world == null) return;

        SettleDefaultShards();
        if (enabledShards.Count > 0) return;

        List<ShardDef> starting = WorldUtility.StartingShards(world, era);
        for (int i = 0; i < starting.Count; i++) {
            EnableShard(starting[i]);
        }

        Log.Info($"Enabled the default Shards of {world.defName}: {string.Join(", ", starting)}.");
    }

    public override void ExposeData() {
        if (Scribe.mode == LoadSaveMode.Saving) {
            savedShardDefs = [.. enabledShards.Values.Select(s => s.def)];
        }

        Scribe_Collections.Look(ref savedShardDefs, "enabledShardDefs", LookMode.Def);
        savedShardDefs ??= [];
        Scribe_Values.Look(ref defaultShardsSettled, "defaultShardsSettled");

        if (Scribe.mode == LoadSaveMode.PostLoadInit) {
            enabledShards = [];
            for (int i = 0; i < savedShardDefs.Count; i++) {
                if (savedShardDefs[i] != null) {
                    enabledShards[savedShardDefs[i].defName] = new Shard(savedShardDefs[i]);
                }
            }
        }
    }

    public void EnableShard(string defName, bool allowConflicts = false) {
        ShardDef? shard = DefDatabase<ShardDef>.GetNamedSilentFail(defName);
        if (shard == null) return;

        EnableShard(shard, allowConflicts);
    }

    public void EnableShard(ShardDef shard, bool allowConflicts = false) {
        if (!allowConflicts) {
            foreach (ShardDef conflict in shard.mutuallyExclusiveWith) {
                DisableShard(conflict);
            }
        }

        enabledShards[shard.defName] = new Shard(shard);
    }

    public void DisableShard(string defName) {
        ShardDef? shard = DefDatabase<ShardDef>.GetNamedSilentFail(defName);
        if (shard == null) return;
        DisableShard(shard);
    }

    public void DisableShard(ShardDef shard) {
        enabledShards.Remove(shard.defName);
    }

    public bool IsEnabled(string defName) {
        return enabledShards.ContainsKey(defName);
    }

    public bool IsEnabled(ShardDef shard) {
        return enabledShards.ContainsKey(shard.defName);
    }
}
