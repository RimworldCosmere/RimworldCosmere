Feature: a scenario without a star system of its own starts in the unnamed planet's system

  Background:
    Given the main menu is open

  Scenario: vanilla Crashlanded starts in the unnamed planet's system
    When the first config pages are built for the scenario "Crashlanded"
    Then the first config pages seeded the star system "Cosmere_UnnamedPlanet_System"
    And the first config pages start on the planet "Cosmere_UnnamedPlanet_Planet"
    Then no errors were logged

  Scenario: an editor copy of a Roshar scenario under the same name keeps the Rosharan system
    When the first config pages are built for an editor copy of the scenario "Cosmere_Roshar_Scenario_TrueDesolation"
    Then the first config pages seeded the star system "Cosmere_Roshar_System"
    And the first config pages start on the planet "Cosmere_Roshar_Planet"
    Then no errors were logged

  Scenario: a renamed editor copy of a Roshar scenario starts in the unnamed planet's system
    When the first config pages are built for a renamed editor copy of the scenario "Cosmere_Roshar_Scenario_TrueDesolation"
    Then the first config pages seeded the star system "Cosmere_UnnamedPlanet_System"
    And the first config pages start on the planet "Cosmere_UnnamedPlanet_Planet"
    Then no errors were logged

  Scenario: a Roshar scenario keeps its own star system
    When the first config pages are built for the scenario "Cosmere_Roshar_Scenario_TrueDesolation"
    Then the first config pages seeded the star system "Cosmere_Roshar_System"
    And the first config pages start on the planet "Cosmere_Roshar_Planet"
    Then no errors were logged
