@quickstart:CosmereQuickstart
Feature: the unnamed planet's star system

  Scenario: the unnamed planet is a settled world in its own system
    Then the star system "Cosmere_UnnamedPlanet_System" has the body "Cosmere_UnnamedPlanet_Star"
    And the star system "Cosmere_UnnamedPlanet_System" has the body "Cosmere_UnnamedPlanet_Planet"
    And the body "Cosmere_UnnamedPlanet_Planet" can be settled
    And the world "UnnamedPlanet" is on the planet "Cosmere_UnnamedPlanet_Planet"
    Then no errors were logged
