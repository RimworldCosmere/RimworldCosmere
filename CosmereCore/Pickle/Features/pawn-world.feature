@quickstart:TrueDesolationQuickstart
Feature: core readers follow the world a pawn or a map is on

  Scenario: residence builds toward Honor on Roshar and not on Braize
    Given a colonist "Teft" exists
    And "Teft" xenotype is "Cosmere_Roshar_Xenotype_Darkeyes"
    And "Teft" has lived on this world for 10 years
    Then "Teft" residence toward the shard "Honor" is above 0
    Given the colony's planet becomes "Cosmere_Roshar_Body_Braize"
    And "Teft" has lived on this world for 0 years
    Then "Teft" residence toward the shard "Honor" is 0
    Given "Teft" has lived on this world for 10 years
    Then "Teft" residence toward the shard "Honor" is 0
    Then no errors were logged

  Scenario: a scripted incident of Scadrial is skipped on Roshar and runs on Scadrial
    When a quest action fires the incident "Cosmere_Scadrial_Incident_PreservationBead"
    Then a warning matching "belongs to another world" was logged
    Given the colony's planet becomes "Cosmere_Scadrial_Planet"
    When a quest action fires the incident "Cosmere_Scadrial_Incident_PreservationBead"
    Then 1 warnings matching "belongs to another world" were logged
    Then no errors were logged
