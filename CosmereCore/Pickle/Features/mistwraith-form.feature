@quickstart:CosmereQuickstart
@timeout:900
Feature: a kandra with a broken Blessing is drawn as a mistwraith

  Pull a kandra's spikes and the person inside goes. What is left is drawn as the mistwraith it
  always was underneath. Only the picture changes, so it stays a colonist that can be operated on.

  Background:
    Given game speed is paused

  Scenario: a kandra with its spikes pulled is drawn as a mistwraith, and drawn as a person again once they are back
    Given a colonist "TenSoon" exists
    And a colonist "Vin" exists
    When "TenSoon" becomes a kandra with hair and its spikes in, beside "Vin"
    Then "TenSoon" is not drawn with texture "Things/Pawn/Animal/Mistwraith/Mistwraith"
    And "TenSoon" uses the pawn atlas
    When I move the camera to "Vin"
    And I zoom the camera to 6 cells
    And I take a screenshot "mistwraith-kandra-before"
    When all of "TenSoon"'s spikes are pulled
    Then "TenSoon" has hediff "Cosmere_Scadrial_Hediff_Mistwraith"
    And "TenSoon" is drawn with texture "Things/Pawn/Animal/Mistwraith/Mistwraith"
    And the shape drawn over "TenSoon"'s spikes is 3 cells wide
    And "TenSoon" draws only the texture "Things/Pawn/Animal/Mistwraith/Mistwraith"
    And "TenSoon" skips the pawn atlas
    And "TenSoon" can still be operated on, with its spikes pulled
    When I move the camera to "Vin"
    And I zoom the camera to 6 cells
    And I take a screenshot "mistwraith-kandra-close"
    When I zoom the camera to 24 cells
    And I take a screenshot "mistwraith-kandra-far"
    When "TenSoon"'s spikes are restored
    Then "TenSoon" has no hediff "Cosmere_Scadrial_Hediff_Mistwraith"
    And "TenSoon" is not drawn with texture "Things/Pawn/Animal/Mistwraith/Mistwraith"
    And "TenSoon" uses the pawn atlas
    When I move the camera to "Vin"
    And I zoom the camera to 6 cells
    And I take a screenshot "mistwraith-kandra-restored"
    And no errors were logged

  Scenario: a kandra with one spike of its pair pulled is drawn as a mistwraith
    Given a colonist "MeLaan" exists
    And a colonist "Sazed" exists
    When "MeLaan" becomes a kandra with hair and its spikes in, beside "Sazed"
    And one of "MeLaan"'s spikes is pulled
    Then "MeLaan" has hediff "Cosmere_Scadrial_Hediff_HalfBlessed"
    And "MeLaan" is drawn with texture "Things/Pawn/Animal/Mistwraith/Mistwraith"
    And the shape drawn over "MeLaan"'s spikes is 3 cells wide
    And "MeLaan" draws only the texture "Things/Pawn/Animal/Mistwraith/Mistwraith"
    And "MeLaan" skips the pawn atlas
    And no errors were logged
