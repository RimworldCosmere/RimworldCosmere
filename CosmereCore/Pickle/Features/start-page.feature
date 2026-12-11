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

  Scenario: the start page of Cosmere's Crashlanded lists the default Shards when it opens
    When the start page opens for the scenario "Cosmere_Scenario_Crashlanded"
    Then the start page lists the shard "Ruin"
    And the start page lists the shard "Preservation"
    And the start page lists the shard "Honor"
    And the start page lists the shard "Cultivation"
    And the start page does not list the shard "Harmony"
    Then no errors were logged
