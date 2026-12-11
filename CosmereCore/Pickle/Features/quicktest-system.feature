Feature: the dev quicktest starts in the unnamed planet's system

  Scenario: a quicktest colony is on the unnamed planet
    When I start the dev quicktest
    Then the colony map is on the planet "Cosmere_UnnamedPlanet_Planet"
    Then no errors were logged
