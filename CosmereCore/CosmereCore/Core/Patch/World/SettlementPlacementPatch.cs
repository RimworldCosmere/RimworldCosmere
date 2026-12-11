using Concord;
using InterstellarFramework.Planets;
using InterstellarFramework.Worldgen;
using RimWorld.Planet;

namespace Cosmere.Core.Patch;

[Patch]
public abstract class SettlementPlacementPatch : WorldGenStepPlanetSettlements {
    [Inject(At.Return, nameof(AllowedOn))]
    private static void AfterAllowedOn(PlanetLayer layer, ControlHandle<bool> ch) {
        if (!ch.ReturnValue) return;

        Planet? planet = PlanetContext.For(new PlanetTile(0, layer));
        if (FactionGeneratorPatch.IsBesideCosmereWorld(planet)) ch.ReturnValue = false;
    }
}
