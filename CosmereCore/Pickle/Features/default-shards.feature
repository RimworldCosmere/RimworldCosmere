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

  @quickstart:SettingsWindowQuickstart
  Scenario: a start with each Shard turned off on the start page has none after its world is built
    Given game speed is paused
    And no Shard is enabled before the default Shards are chosen
    When the start page opens
    And the player turns each Shard off on the start page
    And a new world enables the default Shards of the world "UnnamedPlanet"
    Then the shard "Ruin" is disabled
    And the shard "Preservation" is disabled
    And the shard "Honor" is disabled
    And the shard "Cultivation" is disabled
    Then no errors were logged

  @quickstart:CosmereQuickstart
  Scenario: a quickstart with its own Shards gets them and no default Shards
    Then the shard "Preservation" is enabled
    And the shard "Ruin" is enabled
    And the shard "Honor" is enabled
    And the shard "Cultivation" is enabled
    And the shard "Odium" is enabled
    And the shard "Harmony" is disabled
    And the shard "Retribution" is disabled
    And the shard "Autonomy" is disabled
    Then no errors were logged
