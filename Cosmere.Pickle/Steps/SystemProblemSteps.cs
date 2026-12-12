using System;
using System.Collections.Generic;
using InterstellarFramework.SystemView;
using InterstellarFramework.SystemView.Data;
using RimWorks.Pickle;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class SystemProblemSteps {
    [Then("no Cosmere body def has a star system problem")]
    public static void AssertNoCosmereProblem(PickleContext ctx) {
        IReadOnlyList<BodyProblem> problems = BodyValidation.Run();
        List<string> cosmere = [];
        for (int i = 0; i < problems.Count; i++) {
            BodyProblem problem = problems[i];
            if (!problem.Subject.StartsWith("Cosmere_", StringComparison.Ordinal)) continue;
            cosmere.Add($"{problem.Subject} {problem.Kind} {problem.Related}");
        }

        ctx.Assert(
            cosmere.Count == 0,
            $"the body check found {cosmere.Count} star system problems on Cosmere body defs: {string.Join(" | ", cosmere)}");
    }
}
