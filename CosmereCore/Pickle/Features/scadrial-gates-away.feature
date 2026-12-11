@quickstart:TrueDesolationQuickstart
Feature: Scadrial's mists and bead stay on Scadrial

  The mists and the bead of Preservation belong to Scadrial. On a Roshar colony neither one comes,
  even when Preservation holds its Shard in this cosmere.

  Background:
    Given game speed is paused

  Scenario: Preservation on Roshar brings no mists and no bead
    Given I enable the shard "Preservation"
    Then the colony map is on the world "Roshar"
    And the mists cannot start on the colony map
    And a bead of Preservation cannot fall on the colony map
    And no errors were logged
