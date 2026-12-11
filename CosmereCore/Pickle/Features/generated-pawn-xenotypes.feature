@timeout:600
Feature: pawns made while the home planet generates belong to its world

  @quickstart:PreCatacendreQuickstart
  Scenario: leaders made during world generation on Scadrial are Scadrian
    Then the colony map is on the world "Scadrial"
    Then every generated pawn leading a faction of the world "Scadrial" is of that world
    Then no errors were logged

  @quickstart:TrueDesolationQuickstart
  Scenario: a quest bound to Roshar is off for a colony on no world
    Then a generated pawn may be offered the quest "Cosmere_Roshar_Quest_BondStormfather"
    Given the colony's planet becomes "Cosmere_Roshar_Body_Braize"
    Then a generated pawn may not be offered the quest "Cosmere_Roshar_Quest_BondStormfather"
    Then no errors were logged

  @quickstart:TrueDesolationQuickstart
  Scenario: a pawn born on Roshar takes no Scadrian birth roll
    Given I enable the shard "Preservation"
    Then the colony map is on the world "Roshar"
    Then the birth roll is off for a pawn generated on the colony's tile
    Then no errors were logged

  @quickstart:PreCatacendreQuickstart
  Scenario: a pawn born on Scadrial takes the birth roll
    Given I enable the shard "Preservation"
    Then the colony map is on the world "Scadrial"
    Then the birth roll is on for a pawn generated on the colony's tile
    Then no errors were logged

  @quickstart:CosmereQuickstart
  Scenario: a pawn born on the unnamed planet takes the birth roll
    Given I enable the shard "Preservation"
    Then the colony map is on the world "UnnamedPlanet"
    Then the birth roll is on for a pawn generated on the colony's tile
    Then no errors were logged

  @quickstart:TrueDesolationQuickstart
  Scenario: a factionless pawn takes the xenotype of the planet it is generated on
    Given I enable the shard "Preservation"
    Then a pawn generated on the colony's tile with no faction has a xenotype of the world "Roshar"
    Given the colony's planet becomes "Cosmere_Roshar_Body_Braize"
    Then the birth roll is off for a pawn generated on the colony's tile
    Then a pawn generated on the colony's tile with no faction has a xenotype of no world
    Then no errors were logged
