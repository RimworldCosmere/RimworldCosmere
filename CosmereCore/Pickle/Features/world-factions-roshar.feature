@quickstart:TrueDesolationQuickstart
Feature: a Roshar colony meets only the factions of Roshar

  Scenario: a new game's faction list adds the Rosharan factions and refuses a Scadrian one
    When a new game's faction list with one faction of the world "Scadrial" is generated on the colony's layer
    Then that faction list added a faction from the world "Roshar"
    And that faction list added no faction from the world "Scadrial"
    Then no errors were logged

  Scenario: no faction builds a settlement on Braize
    Then the faction "Cosmere_Roshar_Faction_Alethkar" may build a settlement on the colony's layer
    Given the colony's planet becomes "Cosmere_Roshar_Body_Braize"
    Then the faction "Cosmere_Roshar_Faction_Alethkar" may not build a settlement on the colony's layer
    And the faction "OutlanderCivil" may not build a settlement on the colony's layer
    Then no errors were logged
