@quickstart:CosmereQuickstart
@timeout:900
Feature: the Blessing surgery wakes a tamed mistwraith as a kandra

  The Blessing surgery is offered on a mistwraith the colony has tamed, and on a kandra that lost
  its spikes. On a tamed mistwraith it removes the animal and leaves a new kandra colonist with the
  animal's name in its place. That kandra is tenth generation and starts with nothing it learned.

  Background:
    Given game speed is paused
    And I enable the shard "Ruin"
    And research "Cosmere_Scadrial_Hemalurgy" is finished

  Scenario: a wild mistwraith is not offered a Blessing surgery
    Given a colonist "Tindwyl" exists
    When I spawn a wild "Cosmere_Scadrial_Mistwraith" named "Drift"
    Then the Blessing surgeries are not offered on "Drift"
    And no errors were logged

  @same-world
  Scenario: a downed wild mistwraith is not offered a Blessing surgery
    The game lets a colony operate on a downed wild animal.

    Given a colonist "Tindwyl" exists
    When I spawn a wild "Cosmere_Scadrial_Mistwraith" named "Haze"
    And I down the animal "Haze"
    Then the Blessing surgeries are not offered on "Haze"
    And no errors were logged

  @same-world
  Scenario: a tamed mistwraith is offered each Blessing surgery
    Given a colonist "Tindwyl" exists
    When I spawn a tame "Cosmere_Scadrial_Mistwraith" named "Fog"
    Then every Blessing surgery is offered on "Fog"
    And no errors were logged

  Scenario: a tamed mistwraith given the Blessing of Potency wakes as a kandra
    Given a colonist "Sazed" exists
    When I spawn a tame "Cosmere_Scadrial_Mistwraith" named "Wisp"
    And I move the camera to "Wisp" before it is woken
    And I zoom the camera to 4 cells
    And I take a screenshot "mistwraith-woken-before"
    And "Wisp" is woken with the Blessing "Cosmere_Scadrial_Hediff_BlessingOfPotency"
    Then the woken "Wisp" left no mistwraith behind
    And the woken "Wisp" is a kandra colonist
    And the woken "Wisp" carries only the Blessing "Cosmere_Scadrial_Hediff_BlessingOfPotency" on 2 spikes
    And the woken "Wisp" is generation 10
    And the woken "Wisp" is about 40 years old
    And every skill of the woken "Wisp" is 0
    And the woken "Wisp" has no Allomancy or Feruchemy gene
    And the woken "Wisp" carries no dormant gene
    And the player is not asked to name the woken kandra
    When I move the camera to "Wisp"
    And I zoom the camera to 4 cells
    And "Wisp" faces south
    And I take a screenshot "mistwraith-woken-after"
    Then no errors were logged

  Scenario: a tamed mistwraith nobody named is named by the player when it wakes
    Given a colonist "Tindwyl" exists
    When I spawn a "Cosmere_Scadrial_Mistwraith" pawn at (20, 20)
    And the nameless mistwraith is tamed and woken with the Blessing "Cosmere_Scadrial_Hediff_BlessingOfPresence"
    Then the woken kandra does not have the mistwraith's numbered name
    And the player is asked to name the woken kandra
    And no errors were logged

  @same-world
  Scenario: a kandra with its spikes pulled is still offered a Blessing surgery
    Given a colonist "TenSoon" exists
    When "TenSoon" is woken as a kandra with the Blessing "Cosmere_Scadrial_Hediff_BlessingOfPresence"
    And the Blessing spikes are pulled from "TenSoon"
    Then "TenSoon" has hediff "Cosmere_Scadrial_Hediff_Mistwraith"
    And every Blessing surgery is offered on "TenSoon"
    And no errors were logged
