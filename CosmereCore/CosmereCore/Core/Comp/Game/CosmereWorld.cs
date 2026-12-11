using System.Collections.Generic;
using Verse;

namespace Cosmere.Core.Comp.Game;

public class CosmereWorld : GameComponent {
    /// <summary>
    ///     The player's feature choices on the cross-world planet, keyed by feature defName. A
    ///     feature with no entry uses its def's default.
    /// </summary>
    public Dictionary<string, bool> featureOverrides = [];

    internal readonly HashSet<int> mapsReportedUnseeded = [];

    public CosmereWorld(Verse.Game game) { }

    public override void ExposeData() {
        Scribe_Collections.Look(ref featureOverrides, "featureOverrides", LookMode.Value, LookMode.Value);
        featureOverrides ??= [];
    }
}
