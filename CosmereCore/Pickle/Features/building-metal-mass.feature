@quickstart:CosmereQuickstart
Feature: the metal mass of a building scales its Mass

  Scenario: a wooden sculpture made by a recipe that can take metal has a Mass
    Given a "SculptureSmall" of "WoodLog" is built at (14, 10) for a metal mass reading
    Then the metal mass reading of the building at (14, 10) gives it a Mass
    Then no errors were logged

  Scenario: a steel wall and a wooden wall keep their Mass
    Given a "Wall" of "Steel" is built at (10, 10) for a metal mass reading
    And a "Wall" of "WoodLog" is built at (12, 10) for a metal mass reading
    Then the metal mass reading of the building at (10, 10) gives it a Mass of 502.5
    And the metal mass reading of the building at (12, 10) gives it a Mass of 0
    Then no errors were logged
