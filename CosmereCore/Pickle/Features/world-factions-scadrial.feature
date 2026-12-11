@quickstart:PreCatacendreQuickstart
Feature: a Scadrial colony meets only the factions of Scadrial

  Scenario: a new game's faction list adds the Scadrian factions and refuses a Rosharan one
    When a new game's faction list with one faction of the world "Roshar" is generated on the colony's layer
    Then that faction list added a faction from the world "Scadrial"
    And that faction list added no faction from the world "Roshar"
    Then no errors were logged
