Feature: a start moved off a Cosmere world offers no faction that can settle

  Background:
    Given the main menu is open

  Scenario: a Roshar scenario on its own start offers the Rosharan factions
    When a new game's faction list is built for the scenario "Cosmere_Roshar_Scenario_TrueDesolation" on its own start
    Then that new game's faction list offers a faction from the world "Roshar"
    Then no errors were logged

  Scenario: a Roshar scenario with its start on Braize offers no faction that can settle
    When a new game's faction list is built for the scenario "Cosmere_Roshar_Scenario_TrueDesolation" with the start moved to "Cosmere_Roshar_Body_Braize"
    Then that new game's faction list offers no faction that can settle
    Then no errors were logged

  Scenario: a Scadrial scenario on its own start offers the Scadrian factions
    When a new game's faction list is built for the scenario "Cosmere_Scadrial_Scenario_PreCatacendre" on its own start
    Then that new game's faction list offers a faction from the world "Scadrial"
    Then no errors were logged

  Scenario: a Scadrial scenario with its start on a dwarf planet offers no faction that can settle
    When a new game's faction list is built for the scenario "Cosmere_Scadrial_Scenario_PreCatacendre" with the start moved to "Cosmere_Scadrial_Body_Dwarf1"
    Then that new game's faction list offers no faction that can settle
    Then no errors were logged
