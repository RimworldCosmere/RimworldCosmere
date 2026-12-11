using System.Collections.Generic;
using Cosmere.Pickle.Lookup;
using InterstellarFramework.SystemView;
using RimWorks.Pickle;
using RimWorld;
using Verse;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class StartPageSteps {
    private const string StartPageTypeName = "Cosmere.Core.UI.Page_CosmereStart";

    [Then("the start page is offered for the scenario {string}")]
    public static void AssertOffered(PickleContext ctx, string scenario) {
        List<Page> chain = ChainOf(CosmereLookup.RequireDef<ScenarioDef>(scenario));
        int at = chain.FindIndex(page => page.GetType().FullName == StartPageTypeName);
        Page? following = at >= 0 && at + 1 < chain.Count ? chain[at + 1] : null;

        CosmereLookup.AssertThat(
            ctx,
            following is PageCreateSystem or Page_CreateWorldParams,
            $"the start page should come directly before the Create System page for '{scenario}'",
            () => $"the chain is {Describe(chain)}");
    }

    [Then("the start page is not offered for the scenario {string}")]
    public static void AssertNotOffered(PickleContext ctx, string scenario) {
        List<Page> chain = ChainOf(CosmereLookup.RequireDef<ScenarioDef>(scenario));

        CosmereLookup.AssertThat(
            ctx,
            !chain.Exists(page => page.GetType().FullName == StartPageTypeName),
            $"the start page should not be offered for '{scenario}'",
            () => $"the chain is {Describe(chain)}");
    }

    private static List<Page> ChainOf(ScenarioDef scenario) {
        Game? before = Current.Game;
        try {
            Current.Game = new Game { InitData = new GameInitData(), Scenario = scenario.scenario };

            List<Page> chain = [];
            for (Page? page = scenario.scenario.GetFirstConfigPage(); page != null; page = page.next) {
                chain.Add(page);
            }

            return chain;
        } finally {
            Current.Game = before;
        }
    }

    private static string Describe(List<Page> chain) {
        List<string> names = [];
        for (int i = 0; i < chain.Count; i++) {
            names.Add(chain[i].GetType().Name);
        }

        return string.Join(" > ", names);
    }
}
