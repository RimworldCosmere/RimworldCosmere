@quickstart:PreCatacendreQuickstart
Feature: a Scadrial colony meets only the factions of Scadrial

  Scenario: the world has Scadrian factions and none from Roshar
    Then the world has a faction from the world "Scadrial"
    And the world has no faction from the world "Roshar"
    Then no errors were logged
