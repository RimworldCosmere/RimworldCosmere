@quickstart:PreCatacendreQuickstart
@timeout:600
Feature: a wild mistwraith comes in with the mists

  On Scadrial a mistwraith sometimes follows the mists onto a colony's map. The map holds one wild
  mistwraith at most, and no mistwraith comes where the mists do not.

  Background:
    Given game speed is paused

  Scenario: the incident brings one wild mistwraith
    Given a colonist "Tindwyl" exists
    Then 0 wild "Cosmere_Scadrial_Mistwraith" are on the map
    When incident "Cosmere_Scadrial_Incident_MistwraithWanders" fires
    Then 1 wild "Cosmere_Scadrial_Mistwraith" are on the map
    When I name the wild "Cosmere_Scadrial_Mistwraith" as "Drift"
    Then "Drift" is drawn with texture "Things/Pawn/Animal/Mistwraith/Mistwraith"
    And "Drift" is drawn at size 3
    And no errors were logged

  Scenario: a map at the cap turns the next mistwraith away
    Given a colonist "Tindwyl" exists
    When incident "Cosmere_Scadrial_Incident_MistwraithWanders" fires
    Then 1 wild "Cosmere_Scadrial_Mistwraith" are on the map
    Then the mists turn away incident "Cosmere_Scadrial_Incident_MistwraithWanders"
    And 1 wild "Cosmere_Scadrial_Mistwraith" are on the map
    And no errors were logged

  Scenario: no mistwraith comes where there are no mists
    Given a colonist "Tindwyl" exists
    And the mists are gone from this world
    Then the mists turn away incident "Cosmere_Scadrial_Incident_MistwraithWanders"
    And 0 wild "Cosmere_Scadrial_Mistwraith" are on the map
    And no errors were logged

  Scenario: no mistwraith comes with the mists turned off in the mod settings
    Given a colonist "Tindwyl" exists
    And the mists are turned off in the mod settings
    Then the mists turn away incident "Cosmere_Scadrial_Incident_MistwraithWanders"
    And 0 wild "Cosmere_Scadrial_Mistwraith" are on the map
    And no errors were logged

  Scenario: a mistwraith comes when the mists begin and the roll is certain
    Given a colonist "Tindwyl" exists
    When the mists begin with a mistwraith chance of 1
    Then 1 wild "Cosmere_Scadrial_Mistwraith" are on the map
    And no errors were logged

  Scenario: no mistwraith comes when the mists begin and the roll cannot hit
    Given a colonist "Tindwyl" exists
    When the mists begin with a mistwraith chance of 0
    Then 0 wild "Cosmere_Scadrial_Mistwraith" are on the map
    And no errors were logged

  Scenario: a wild mistwraith stands beside a colonist
    Given a colonist "Tindwyl" exists
    When a wild mistwraith named "Shroud" comes out of the mists beside "Tindwyl"
    And I move the camera to "Tindwyl"
    And I zoom the camera to 4 cells
    When "Tindwyl" faces south
    And "Shroud" faces south
    And I take a screenshot "mistwraith-wild-south"
    When "Tindwyl" faces east
    And "Shroud" faces east
    And I take a screenshot "mistwraith-wild-east"
    When "Tindwyl" faces north
    And "Shroud" faces north
    And I take a screenshot "mistwraith-wild-north"
    When "Tindwyl" faces west
    And "Shroud" faces west
    And I take a screenshot "mistwraith-wild-west"
    Then "Shroud" is drawn with texture "Things/Pawn/Animal/Mistwraith/Mistwraith"
    And no errors were logged
