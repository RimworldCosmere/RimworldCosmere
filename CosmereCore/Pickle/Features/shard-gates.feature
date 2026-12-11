@quickstart:PreCatacendreQuickstart
@timeout:600
Feature: a Shard gate on a place asks the world of that place

  The godspren are Roshar's. Honor and Cultivation enabled on a Scadrial colony still call no
  Bondsmith there. Two Radiants stand in the colony so the calling has its other conditions met,
  and Lift has what the Nightwatcher asks for.

  Background:
    Given game speed is paused
    And I enable the shard "Honor"
    And I enable the shard "Cultivation"
    And a colonist "Teft" exists
    And I give "Teft" the gene "Cosmere_Roshar_Gene_RadiantWindrunner"
    And a colonist "Sigzil" exists
    And I give "Sigzil" the gene "Cosmere_Roshar_Gene_RadiantWindrunner"
    And a colonist "Lift" exists
    And "Lift" is ready for a Bondsmith calling at the Shard gate

  Scenario: no Bondsmith calling comes to a Scadrial colony
    Then the colony map is on the world "Scadrial"
    When the Bondsmith calling reaches the Shard gate
    Then the Shard gate holds back every Bondsmith calling
    And no errors were logged

  Scenario: the same colony on Roshar hears the calling
    Given the colony's planet becomes "Cosmere_Roshar_Planet"
    Then the colony map is on the world "Roshar"
    When the Bondsmith calling reaches the Shard gate
    Then the Shard gate lets a Bondsmith calling through
    And no errors were logged
