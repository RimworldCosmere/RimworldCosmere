@quickstart:TrueDesolationQuickstart
Feature: a Roshar colony is on Roshar

  Scenario: the colony map and its colonists resolve to Roshar
    Given a colonist "Sholar" exists
    Then the colony map is on the planet "Cosmere_Roshar_Planet"
    And the colony map is on the world "Roshar"
    And "Sholar" is on the world "Roshar"
    Then no errors were logged
