using Concord;
using Cosmere.Core.Util;
using InterstellarFramework.SystemView;
using RimWorld;

namespace Cosmere.Core.Patch;

/// <summary>
///     Seeds the star system draft of a new game from the def its scenario is named after, or from
///     the unnamed planet's system when that def states none.
/// </summary>
[Patch]
public abstract class ScenarioSystemFallbackPatch : Scenario {
    [Inject(At.Return, nameof(GetFirstConfigPage))]
    private void SeedFallbackSystem() {
        SystemDraftComponent.SeedFrom(ScenarioDefUtility.SystemScenarioFor(ScenarioDefUtility.For(this)));
    }
}
