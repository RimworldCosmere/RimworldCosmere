@quickstart:SettingsWindowQuickstart
Feature: a quickstart on a vanilla scenario still starts in Cosmere's system

  Scenario: the colony map resolves to the unnamed planet
    Then the colony map is on the planet "Cosmere_UnnamedPlanet_Planet"
    Then no errors were logged
