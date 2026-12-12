@quickstart:CosmereQuickstart
@timeout:600
Feature: a humanlike pawn drawn larger than a person skips the pawn atlas

  Zoomed out past 18, the game draws a humanlike from a shared atlas with a fixed frame per pawn.
  A pawn drawn larger than that frame is cropped there, so it is drawn live instead.

  Background:
    Given game speed is paused

  Scenario: a grown koloss skips the pawn atlas
    A koloss's size is read at most once every 250 ticks.

    Given a colonist "Tarrek" exists
    When "Tarrek" is given hediff "Cosmere_Scadrial_Hediff_KolossGrowth"
    And I wait 300 ticks
    Then "Tarrek" skips the pawn atlas
    And no errors were logged

  Scenario: a koloss grows in a colony started after a longer game
    The size read in the game before must not outlive that game.

    Given a colonist "Tarrek" exists
    And the koloss size of "Tarrek" was last read 5000 ticks after the game's clock
    When "Tarrek" is given hediff "Cosmere_Scadrial_Hediff_KolossGrowth"
    And I wait 300 ticks
    Then "Tarrek" skips the pawn atlas
    And no errors were logged

  @same-world
  Scenario: a plain colonist uses the pawn atlas
    Given a colonist "Wellan" exists
    Then "Wellan" uses the pawn atlas
    And no errors were logged
