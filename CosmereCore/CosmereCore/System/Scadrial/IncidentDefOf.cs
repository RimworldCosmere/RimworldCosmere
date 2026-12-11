#nullable disable
using System.Diagnostics.CodeAnalysis;
using RimWorld;
using Verse;

namespace Cosmere.System.Scadrial;

[DefOf]
[SuppressMessage("ReSharper", "InconsistentNaming")]
[SuppressMessage("ReSharper", "UnusedMember.Global")]
[SuppressMessage("ReSharper", "UnassignedField.Global")]
[SuppressMessage("ReSharper", "UnusedType.Global")]
public static class IncidentDefOf {
    [MayRequire("Cosmere.Scadrial")]
    public static IncidentDef Cosmere_Scadrial_Incident_MistwraithWanders;

    static IncidentDefOf() {
        DefOfHelper.EnsureInitializedInCtor(typeof(IncidentDefOf));
    }
}
