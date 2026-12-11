Feature: the Cosmere start page comes before the Create System page

  Scenario: Cosmere's Crashlanded offers the start page
    Then the start page is offered for the scenario "Cosmere_Scenario_Crashlanded"
    Then no errors were logged

  Scenario: a scenario without the Shards extension offers the start page
    Then the start page is offered for the scenario "Crashlanded"
    Then no errors were logged

  Scenario: a scenario that allows no change does not offer the start page
    Then the start page is not offered for the scenario "Cosmere_Scadrial_Scenario_FinalEmpire"
    Then no errors were logged
