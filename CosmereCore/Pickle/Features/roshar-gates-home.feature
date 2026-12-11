@quickstart:TrueDesolationQuickstart
Feature: Roshar's map components run on Roshar and nowhere else

  Scenario: a Roshar colony has storms, Stormlight and spren
    Then the colony map is on the world "Roshar"
    And the highstorm schedule is on
    And the Stormlight network that highstorms fill is on
    And the spren spawners are on
    Then no errors were logged

  Scenario: the same colony moved onto Braize has none of them
    Given the colony's planet becomes "Cosmere_Roshar_Body_Braize"
    Then the colony map is on no Cosmere world
    And the highstorm schedule is off
    And the Stormlight network that highstorms fill is off
    And the spren spawners are off
    Then no errors were logged
