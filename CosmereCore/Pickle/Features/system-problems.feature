Feature: the Cosmere body defs pass the star system check

  Background:
    Given the main menu is open

  Scenario: the body check finds no star system problem on a Cosmere body def
    Then no Cosmere body def has a star system problem
    Then no errors were logged
