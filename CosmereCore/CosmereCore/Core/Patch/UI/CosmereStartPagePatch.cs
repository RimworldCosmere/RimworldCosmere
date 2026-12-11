using Concord;
using Cosmere.Core.UI;
using Cosmere.Core.Util;
using InterstellarFramework.SystemView;
using RimWorld;

namespace Cosmere.Core.Patch;

/// <summary>
///     Puts the Cosmere start page directly before the page that builds the world, for a scenario
///     that lets the player change its Shards.
/// </summary>
[Patch]
public abstract class CosmereStartPagePatch : Scenario {
    [Inject(At.Return, nameof(GetFirstConfigPage))]
    private void SpliceStartPage(ControlHandle<Page> ch) {
        if (ReferenceEquals(this, ScenarioDefOf.Tutorial?.scenario)) return;
        if (!ScenarioDefUtility.AllowsChange) return;

        Page? world = ch.ReturnValue;
        while (world != null && world is not (PageCreateSystem or Page_CreateWorldParams)) {
            world = world.next;
        }

        if (world == null) return;

        Page_CosmereStart start = new Page_CosmereStart { prev = world.prev, next = world };
        if (world.prev == null) {
            ch.ReturnValue = start;
        } else {
            world.prev.next = start;
        }

        world.prev = start;
    }
}
