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
