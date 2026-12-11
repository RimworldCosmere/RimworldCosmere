@quickstart:PreCatacendreQuickstart
Feature: Roshar's map components stay off on Scadrial

  Scenario: Honor and Cultivation on a Scadrial colony bring no storms, Stormlight or spren
    Given I enable the shard "Honor"
    And I enable the shard "Cultivation"
    Then the colony map is on the world "Scadrial"
    And the highstorm schedule is off
    And the Stormlight network that highstorms fill is off
    And the spren spawners are off
    Then no errors were logged
