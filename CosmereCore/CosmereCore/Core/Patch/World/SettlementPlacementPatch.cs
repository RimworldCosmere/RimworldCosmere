using Concord;
using InterstellarFramework.Worldgen;
using RimWorld.Planet;

namespace Cosmere.Core.Patch;

[Patch]
public abstract class SettlementPlacementPatch : WorldGenStepPlanetSettlements {
    [Inject(At.Return, nameof(AllowedOn))]
    private static void AfterAllowedOn(PlanetLayer layer, ControlHandle<bool> ch) {
        if (!ch.ReturnValue) return;

        if (FactionGeneratorPatch.IsBesideCosmereWorld(FactionGeneratorPatch.PlanetDefOf(layer))) ch.ReturnValue = false;
    }
}
