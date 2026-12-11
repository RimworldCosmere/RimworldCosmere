@quickstart:PreCatacendreQuickstart
Feature: the Scadrian star system

  Scadrial shares its sun with two gas giants, two dwarf planets and a comet belt. Scadrial has no
  moon. Aagal Nod has six moons and Aagal Uch has five. A colony can settle the moons and the dwarf
  planets, and not the gas giants.

  Scenario: the system has each body
    Then the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Star"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Planet"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_AagalNod"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_AagalUch"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_Dwarf1"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_Dwarf2"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_CometBelt"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_AagalNodMoon1"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_AagalNodMoon2"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_AagalNodMoon3"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_AagalNodMoon4"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_AagalNodMoon5"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_AagalNodMoon6"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_AagalUchMoon1"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_AagalUchMoon2"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_AagalUchMoon3"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_AagalUchMoon4"
    And the star system "Cosmere_Scadrial_System" has the body "Cosmere_Scadrial_Body_AagalUchMoon5"
    Then no errors were logged

  Scenario: each planet orbits the sun and each moon orbits its gas giant
    Then the body "Cosmere_Scadrial_Planet" has the parent "Cosmere_Scadrial_Star"
    And the body "Cosmere_Scadrial_Body_AagalNod" has the parent "Cosmere_Scadrial_Star"
    And the body "Cosmere_Scadrial_Body_AagalUch" has the parent "Cosmere_Scadrial_Star"
    And the body "Cosmere_Scadrial_Body_Dwarf1" has the parent "Cosmere_Scadrial_Star"
    And the body "Cosmere_Scadrial_Body_Dwarf2" has the parent "Cosmere_Scadrial_Star"
    And the body "Cosmere_Scadrial_Body_AagalNodMoon1" has the parent "Cosmere_Scadrial_Body_AagalNod"
    And the body "Cosmere_Scadrial_Body_AagalNodMoon2" has the parent "Cosmere_Scadrial_Body_AagalNod"
    And the body "Cosmere_Scadrial_Body_AagalNodMoon3" has the parent "Cosmere_Scadrial_Body_AagalNod"
    And the body "Cosmere_Scadrial_Body_AagalNodMoon4" has the parent "Cosmere_Scadrial_Body_AagalNod"
    And the body "Cosmere_Scadrial_Body_AagalNodMoon5" has the parent "Cosmere_Scadrial_Body_AagalNod"
    And the body "Cosmere_Scadrial_Body_AagalNodMoon6" has the parent "Cosmere_Scadrial_Body_AagalNod"
    And the body "Cosmere_Scadrial_Body_AagalUchMoon1" has the parent "Cosmere_Scadrial_Body_AagalUch"
    And the body "Cosmere_Scadrial_Body_AagalUchMoon2" has the parent "Cosmere_Scadrial_Body_AagalUch"
    And the body "Cosmere_Scadrial_Body_AagalUchMoon3" has the parent "Cosmere_Scadrial_Body_AagalUch"
    And the body "Cosmere_Scadrial_Body_AagalUchMoon4" has the parent "Cosmere_Scadrial_Body_AagalUch"
    And the body "Cosmere_Scadrial_Body_AagalUchMoon5" has the parent "Cosmere_Scadrial_Body_AagalUch"
    Then no errors were logged

  Scenario: a colony can settle Scadrial, the moons and the dwarf planets, and not the gas giants
    Then the body "Cosmere_Scadrial_Planet" can be settled
    And the body "Cosmere_Scadrial_Body_Dwarf1" can be settled
    And the body "Cosmere_Scadrial_Body_Dwarf2" can be settled
    And the body "Cosmere_Scadrial_Body_AagalNodMoon1" can be settled
    And the body "Cosmere_Scadrial_Body_AagalNodMoon2" can be settled
    And the body "Cosmere_Scadrial_Body_AagalNodMoon3" can be settled
    And the body "Cosmere_Scadrial_Body_AagalNodMoon4" can be settled
    And the body "Cosmere_Scadrial_Body_AagalNodMoon5" can be settled
    And the body "Cosmere_Scadrial_Body_AagalNodMoon6" can be settled
    And the body "Cosmere_Scadrial_Body_AagalUchMoon1" can be settled
    And the body "Cosmere_Scadrial_Body_AagalUchMoon2" can be settled
    And the body "Cosmere_Scadrial_Body_AagalUchMoon3" can be settled
    And the body "Cosmere_Scadrial_Body_AagalUchMoon4" can be settled
    And the body "Cosmere_Scadrial_Body_AagalUchMoon5" can be settled
    And the body "Cosmere_Scadrial_Body_AagalNod" cannot be settled
    And the body "Cosmere_Scadrial_Body_AagalUch" cannot be settled
    Then no errors were logged

  Scenario: the world Scadrial is on the Scadrial planet
    Then the world "Scadrial" is on the planet "Cosmere_Scadrial_Planet"
    Then no errors were logged
