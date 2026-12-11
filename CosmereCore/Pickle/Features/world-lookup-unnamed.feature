@quickstart:CosmereQuickstart
Feature: the cross-world colony is on the unnamed planet

  Scenario: the colony map resolves to the unnamed planet
    Then the colony map is on the planet "Cosmere_UnnamedPlanet_Planet"
    And the colony map is on the world "UnnamedPlanet"
    Then no errors were logged

  Scenario: a colony on Braize is on no Cosmere world
    Given the colony's planet becomes "Cosmere_Roshar_Body_Braize"
    Then the colony map is on no Cosmere world
    Then no errors were logged
