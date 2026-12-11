@quickstart:PreCatacendreQuickstart
Feature: Scadrial's mists, ash and bead run on Scadrial and nowhere else

  A Scadrial colony gets the mists, the ash of the Ashmounts and the bead of Preservation. A
  colony on another body of the Scadrian system gets none of them.

  Background:
    Given game speed is paused

  Scenario: a Scadrial colony has the mists, the ash and the bead
    Then the colony map is on the world "Scadrial"
    And Ashmounts that throw ash stand on the colony's planet
    And the mists can start on the colony map
    And ash falls on the colony map
    And a bead of Preservation can fall on the colony map
    And no errors were logged

  Scenario: a colony on a dwarf planet has no mists, no ash and no bead
    Given the colony's planet becomes "Cosmere_Scadrial_Body_Dwarf1"
    Then the colony map is on no Cosmere world
    And the mists cannot start on the colony map
    And no ash falls on the colony map
    And a bead of Preservation cannot fall on the colony map
    And no errors were logged
