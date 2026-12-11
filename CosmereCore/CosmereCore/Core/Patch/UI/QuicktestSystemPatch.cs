using Concord;
using Cosmere.Core.Util;
using InterstellarFramework.SystemView;
using RimWorld;

namespace Cosmere.Core.Patch;

/// <summary>
///     Seeds the star system draft for a dev quicktest and settles its default Shards, since the
///     quicktest enables the Shards picked in its dialog instead.
/// </summary>
[Patch]
public abstract class QuicktestSystemPatch : Scenario {
    /// <summary>
    ///     Gets or sets the scenario whose star system the next quicktest starts in. The next
    ///     PreConfigure seeds from it and clears it.
    /// </summary>
    public static ScenarioDef? PendingScenario { get; set; }

    [Inject(At.Head, nameof(PreConfigure))]
    private void BeforePreConfigure() {
        ScenarioDef? scenario = PendingScenario;
        if (scenario == null) return;

        PendingScenario = null;
        SystemDraftComponent.SeedFrom(scenario);
        ShardUtility.Shards?.SettleDefaultShards();
    }
}
