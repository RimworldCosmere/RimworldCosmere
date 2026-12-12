Feature: a colony keeps a 24 hour day and a 60 day year on every Cosmere planet

  @quickstart:TrueDesolationQuickstart
  Scenario: a colony on Roshar runs a 24 hour day and a 60 day year
    Then the colony's calendar has a 24 hour day
    And the colony's calendar has a 60 day year
    And the calendar of the planet "Cosmere_Roshar_Planet" has a 24 hour day
    And the calendar of the planet "Cosmere_Roshar_Planet" has a 60 day year
    Then no errors were logged

  @quickstart:PreCatacendreQuickstart
  Scenario: a colony on Scadrial runs a 24 hour day and a 60 day year
    Then the colony's calendar has a 24 hour day
    And the colony's calendar has a 60 day year
    And the calendar of the planet "Cosmere_Scadrial_Planet" has a 24 hour day
    And the calendar of the planet "Cosmere_Scadrial_Planet" has a 60 day year
    Then no errors were logged

  @quickstart:CosmereQuickstart
  Scenario: a colony on the unnamed planet runs a 24 hour day and a 60 day year
    Then the colony's calendar has a 24 hour day
    And the colony's calendar has a 60 day year
    And the calendar of the planet "Cosmere_UnnamedPlanet_Planet" has a 24 hour day
    And the calendar of the planet "Cosmere_UnnamedPlanet_Planet" has a 60 day year
    Then no errors were logged

  @quickstart:TrueDesolationQuickstart
  Scenario: a gas giant of the Rosharan system runs a 10 hour day
    Then the calendar of the planet "Cosmere_Roshar_Body_GasGiant1" has a 10 hour day
    Then no errors were logged
