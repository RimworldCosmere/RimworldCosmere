@quickstart:PreCatacendreQuickstart
Feature: a Scadrial colony is on Scadrial

  Scenario: the colony map and its colonists resolve to Scadrial
    Given a colonist "Tindwyl" exists
    Then the colony map is on the planet "Cosmere_Scadrial_Planet"
    And the colony map is on the world "Scadrial"
    And "Tindwyl" is on the world "Scadrial"
    Then no errors were logged
