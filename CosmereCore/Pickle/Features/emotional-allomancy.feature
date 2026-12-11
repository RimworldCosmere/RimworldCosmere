@quickstart:CosmereQuickstart
@timeout:900
Feature: emotional allomancy

  Background:
    Given game speed is paused

  Scenario: riot target breaks an ordinary human and spends zinc
    Given I enable the shard "Preservation"
    And a colonist "Straff" exists
    And a colonist "Dockson" exists
    And I give "Straff" the gene "Cosmere_Scadrial_Gene_MistingZinc"
    When "Straff" gene "Cosmere_Scadrial_Gene_MistingZinc" is set to 0.5
    And "Straff" casts "Cosmere_Scadrial_Ability_ZincTarget" on "Dockson"
    And I wait 30 ticks
    Then "Dockson" is in mental state "Berserk"
    And "Straff" gene "Cosmere_Scadrial_Gene_MistingZinc" is below 0.5

  @same-world
  Scenario: soothe target calms a breaking human and spends brass
    Given a colonist "Breeze" exists
    And I give "Breeze" the gene "Cosmere_Scadrial_Gene_MistingBrass"
    When "Breeze" gene "Cosmere_Scadrial_Gene_MistingBrass" is set to 0.5
    And "Breeze" casts "Cosmere_Scadrial_Ability_BrassTarget" on "Dockson"
    And I wait 30 ticks
    Then "Dockson" is not in a mental state
    And "Breeze" gene "Cosmere_Scadrial_Gene_MistingBrass" is below 0.5
