using System.Reflection;
using Concord;
using Cosmere.Core.Def;
using Cosmere.Core.Settings;
using Cosmere.Core.Util;
using InterstellarFramework.Planets;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace Cosmere.Core.Patch;

public static class FactionGeneratorPatch {
    private static readonly FieldInfo? PlayerFactionFactionDef = typeof(ScenPart_PlayerFaction).GetField(
        "factionDef",
        BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public
    );

    private static string? GetPlayerFactionDefName(Scenario scenario) {
        foreach (ScenPart part in scenario.AllParts) {
            if (part is ScenPart_PlayerFaction playerPart) {
                FactionDef? def = PlayerFactionFactionDef?.GetValue(playerPart) as FactionDef;
                return def?.defName;
            }
        }

        return null;
    }

    /// <summary>
    ///     Whether a faction may exist on a planet: a Cosmere faction on its own world or the cross-world planet, any other faction only outside a Cosmere system.
    /// </summary>
    /// <param name="faction">The faction def being created or listed.</param>
    /// <param name="world">The world of the planet, or null for a planet that is no Cosmere world.</param>
    /// <param name="planet">The def of the planet, or null for a planet with none.</param>
    /// <returns>True when the faction may be created there.</returns>
    public static bool IsFactionAllowedOn(FactionDef faction, CosmereWorldDef? world, PlanetDef? planet) {
        string defName = faction.defName ?? string.Empty;
        CoreModSettings settings = Mod.GetModSettings<CoreModSettings>();
        bool cosmere = ScenarioDefUtility.IsCosmere;

        if (cosmere && settings.disableEmpireInCosmereScenarios && defName == "Empire") {
            return false;
        }

        if (cosmere && settings.disableOdysseyFactionsInCosmereScenarios &&
            (defName == "Mechanoid" || defName == "Insect")) {
            return false;
        }

        Scenario scenario = Find.Scenario;
        if (scenario != null &&
            defName == "Cosmere_Scadrial_Faction_FinalEmpireNPC" &&
            GetPlayerFactionDefName(scenario) == "Cosmere_Scadrial_Faction_FinalEmpire") {
            return false;
        }

        // hidden factions skip the faction list, but vanilla assumes they exist; a null OfAncients NREs.
        if (faction.hidden) {
            return true;
        }

        CosmereWorldDef? home = WorldUtility.WorldForFaction(faction);
        if (world != null) return world.crossWorld ? home != null : home == world;

        return home == null && !IsBesideCosmereWorld(planet);
    }

    /// <summary>Whether a planet shares a star system with a Cosmere world without being one, as Braize, Ashyn and the moons do.</summary>
    /// <param name="def">The def of the planet to check. Null is never beside a world.</param>
    /// <returns>True for a planet with no Cosmere world in a system that holds one.</returns>
    public static bool IsBesideCosmereWorld(PlanetDef? def) {
        if (def == null || string.IsNullOrEmpty(def.system) || WorldUtility.ForPlanetDef(def) != null) return false;

        List<CosmereWorldDef> worlds = DefDatabase<CosmereWorldDef>.AllDefsListForReading;
        for (int i = 0; i < worlds.Count; i++) {
            if (worlds[i].planet?.system == def.system) return true;
        }

        return false;
    }

    internal static (CosmereWorldDef? world, PlanetDef? planet) StartPlanet() {
        PlanetDef? def = PlanetDefOf(null);
        return (WorldUtility.ForPlanetDef(def), def);
    }

    internal static (CosmereWorldDef? world, PlanetDef? planet) PlanetOf(PlanetLayer layer) {
        PlanetDef? def = PlanetDefOf(layer);
        return (WorldUtility.ForPlanetDef(def), def);
    }

    internal static PlanetDef? PlanetDefOf(PlanetLayer? layer) {
        Planet? planet = layer == null ? PlanetContext.Home : PlanetContext.For(new PlanetTile(0, layer));
        if (planet != null) return planet.def;

        return PlanetContext.Home == null ? WorldUtility.StartPlanetDef() : null;
    }

    /// <summary>
    ///     The three factions Page_CreateWorldParams prints a yellow warning about when they are
    ///     missing - broken Royalty quests, no mech clusters, no infestations. Sound advice in a
    ///     vanilla game and noise in a Cosmere one, where their absence is the premise.
    /// </summary>
    /// <returns>True for Empire, Mechanoid and Insect, the three factions vanilla warns about.</returns>
    public static bool IsWarnedAboutWhenMissing(FactionDef faction) {
        string defName = faction.defName ?? string.Empty;
        return defName == "Empire" || defName == "Mechanoid" || defName == "Insect";
    }

    /// <summary>
    ///     Creates a faction a story beat asked for, bypassing the world gate.
    /// </summary>
    /// <remarks>
    ///     The gate exists to keep another world's factions out of world generation. A scripted
    ///     beat is the opposite case: the story has already decided this faction arrives, so
    ///     turning it away makes the beat fail with nothing logged. Every one of our own callers
    ///     goes through here rather than FactionGenerator directly - a flag set around world
    ///     generation instead would leave the gate off if it ever failed to attach, which is the
    ///     more expensive way to be wrong.
    /// </remarks>
    public static void CreateScripted(FactionDef def) {
        bool previous = scripted;
        scripted = true;
        try {
            FactionGenerator.CreateFactionAndAddToManager(def);
        } finally {
            scripted = previous;
        }
    }

    [global::System.ThreadStatic]
    private static bool scripted;

    internal static bool IsScriptedCreation => scripted;
}

[Patch(typeof(FactionGenerator))]
public static class FactionGeneratorConfigurableFactionsPatch {
    /// <summary>
    ///     Factions we cleared displayInFactionSelection on, so it can be put back. The field has
    ///     exactly one reader in the whole game - WorldFactionsUIUtility.DoWindowContents, which
    ///     uses it for the row loop and the Add menu - so writing it here reaches nothing else.
    /// </summary>
    private static readonly HashSet<FactionDef> concealed = [];

    /// <summary>
    ///     ConfigurableFactions is a yield-return iterator. PatchBody.Declared (the default) attaches to
    ///     the method as written, which hands back the IEnumerable this replaces.
    /// </summary>
    [Inject(At.Return, "get_" + nameof(FactionGenerator.ConfigurableFactions))]
    private static void AfterConfigurableFactions(ControlHandle<IEnumerable<FactionDef>> ch) {
        Scenario scenario = Find.Scenario;
        string scenarioName = scenario?.name ?? "(null)";
        Log.Debug($"FactionGeneratorPatch: Filtering factions for scenario '{scenarioName}'");
        ch.ReturnValue = FilterFactions(ch.ReturnValue);
    }

    private static IEnumerable<FactionDef> FilterFactions(IEnumerable<FactionDef> factions) {
        (CosmereWorldDef? world, PlanetDef? planet) = FactionGeneratorPatch.StartPlanet();
        foreach (FactionDef faction in factions) {
            bool allowed = FactionGeneratorPatch.IsFactionAllowedOn(faction, world, planet);

            // concealing (not dropping) avoids vanilla's wall of yellow warnings for expected factions.
            if (!allowed && FactionGeneratorPatch.IsWarnedAboutWhenMissing(faction)) {
                Conceal(faction);
                Log.Debug($"FactionGeneratorPatch: {faction.defName} -> concealed");
                yield return faction;
                continue;
            }

            Reveal(faction);
            Log.Debug($"FactionGeneratorPatch: {faction.defName} -> {(allowed ? "allowed" : "filtered")}");
            if (allowed) {
                yield return faction;
            }
        }
    }

    private static void Conceal(FactionDef faction) {
        if (!faction.displayInFactionSelection) return;
        faction.displayInFactionSelection = false;
        concealed.Add(faction);
    }

    private static void Reveal(FactionDef faction) {
        if (concealed.Remove(faction)) faction.displayInFactionSelection = true;
    }
}

[Patch(typeof(FactionGenerator))]
public static class FactionGeneratorCreateFactionPatch {
    [Inject(
        At.Head,
        nameof(FactionGenerator.CreateFactionAndAddToManager),
        parameterTypes: [typeof(PlanetLayer), typeof(FactionDef)]
    )]
    private static Control BeforeCreateFactionAndAddToManager(PlanetLayer layer, FactionDef facDef) {
        // a scripted story beat outranks the world gate; ordinary world generation does not bypass it.
        if (FactionGeneratorPatch.IsScriptedCreation) return Control.Continue;

        (CosmereWorldDef? world, PlanetDef? planet) = FactionGeneratorPatch.PlanetOf(layer);
        return FactionGeneratorPatch.IsFactionAllowedOn(facDef, world, planet) ? Control.Continue : Control.Cancel;
    }
}
