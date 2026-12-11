@quickstart:TrueDesolationQuickstart
@timeout:600
@allow-errors
Feature: quests and the Nightwatcher valley read the world of their own map

  Scenario: a quest bound to Roshar is offered on Roshar and not on Braize in the same game
    Given I survey planet "Braize"
    Given a second colony on the planet "Cosmere_Roshar_Body_Braize"
    Then the quest pool of the colony map holds "Cosmere_Roshar_Quest_BondStormfather"
    Then the quest pool of the second colony does not hold "Cosmere_Roshar_Quest_BondStormfather"
    Then the only errors logged with a second colony in the game are the ISF empty body errors

  Scenario: a Roshar colony with a second colony on Braize has one valley, on Roshar
    Given I survey planet "Braize"
    Given a second colony on the planet "Cosmere_Roshar_Body_Braize"
    When the Nightwatcher valley is placed again with a second colony in the game
    Then with a second colony in the game there is one Nightwatcher valley, on the world "Roshar"
    Then the only errors logged with a second colony in the game are the ISF empty body errors

  Scenario: the valley is placed for the second colony when it is the one on Roshar
    Given I survey planet "Braize"
    Given a second colony on the planet "Cosmere_Roshar_Body_Braize"
    Given the colony and the second colony trade planets
    Then the colony map is on no Cosmere world
    When the Nightwatcher valley is placed again with a second colony in the game
    Then with a second colony in the game there is one Nightwatcher valley, on the world "Roshar"
    Then the only errors logged with a second colony in the game are the ISF empty body errors
