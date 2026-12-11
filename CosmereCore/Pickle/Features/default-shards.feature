Feature: a new world starts with the default Shards of its planet's world

  @quickstart:SettingsWindowQuickstart
  Scenario: a start with no Shard enabled gets the default Shards of the unnamed planet
    Then the shard "Ruin" is enabled
    And the shard "Preservation" is enabled
    And the shard "Honor" is enabled
    And the shard "Cultivation" is enabled
    Then no errors were logged

  @quickstart:PreCatacendreQuickstart
  Scenario: a world with no Shard enabled gets the default Shards of Scadrial
    Given game speed is paused
    And no Shard is enabled before the default Shards are chosen
    When a new world enables the default Shards of the world "Scadrial"
    Then the shard "Ruin" is enabled
    And the shard "Preservation" is enabled
    And the shard "Honor" is disabled
    Then no errors were logged

  @quickstart:PreCatacendreQuickstart
  Scenario: a world with a Shard already enabled keeps it and gets no default Shards
    Given game speed is paused
    And no Shard is enabled before the default Shards are chosen
    And I enable the shard "Honor"
    When a new world enables the default Shards of the world "Scadrial"
    Then the shard "Honor" is enabled
    And the shard "Ruin" is disabled
    And the shard "Preservation" is disabled
    Then no errors were logged
