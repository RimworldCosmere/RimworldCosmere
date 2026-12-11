@quickstart:CosmereQuickstart
@timeout:600
Feature: the mistwraith is an animal

  Background:
    Given game speed is paused

  Scenario: the mistwraith race and kind are loaded
    Then def "Cosmere_Scadrial_Race_Mistwraith" of type "ThingDef" exists
    And def "Cosmere_Scadrial_Mistwraith" of type "PawnKindDef" exists

  Scenario: a wild mistwraith belongs to no one until it is tamed
    Given a colonist "Tindwyl" exists
    Then 0 wild "Cosmere_Scadrial_Mistwraith" are on the map
    When I spawn a wild "Cosmere_Scadrial_Mistwraith" named "Hollow"
    Then 1 wild "Cosmere_Scadrial_Mistwraith" are on the map
    When I tame "Hollow"
    Then 0 wild "Cosmere_Scadrial_Mistwraith" are on the map
    And no errors were logged

  Scenario: a wild mistwraith with no name can be given one
    Given a colonist "Sazed" exists
    When I spawn a "Cosmere_Scadrial_Mistwraith" pawn at (20, 20)
    Then 1 wild "Cosmere_Scadrial_Mistwraith" are on the map
    When I name the wild "Cosmere_Scadrial_Mistwraith" as "Murk"
    And I tame "Murk"
    Then 0 wild "Cosmere_Scadrial_Mistwraith" are on the map
    And no errors were logged

  Scenario: a mistwraith can arrive already tamed
    Given a colonist "Vin" exists
    When I spawn a tame "Cosmere_Scadrial_Mistwraith" named "Ember"
    Then 0 wild "Cosmere_Scadrial_Mistwraith" are on the map
    And no errors were logged
