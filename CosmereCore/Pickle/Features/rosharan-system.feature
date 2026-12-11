@quickstart:TrueDesolationQuickstart
Feature: the Rosharan star system

  Scenario: the Rosharan system has its star, its planets and the moons of Roshar
    Then the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Star"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Body_Ashyn"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Planet"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Body_Braize"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Body_GasGiant1"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Body_GasGiant2"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Body_GasGiant3"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Body_GasGiant4"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Body_GasGiant5"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Body_GasGiant6"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Body_GasGiant7"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Body_GasGiant8"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Body_GasGiant9"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Body_GasGiant10"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Body_Salas"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Body_Nomon"
    And the star system "Cosmere_Roshar_System" has the body "Cosmere_Roshar_Body_Mishim"
    Then no errors were logged

  Scenario: the three moons orbit Roshar
    Then the body "Cosmere_Roshar_Body_Salas" has the parent "Cosmere_Roshar_Planet"
    And the body "Cosmere_Roshar_Body_Nomon" has the parent "Cosmere_Roshar_Planet"
    And the body "Cosmere_Roshar_Body_Mishim" has the parent "Cosmere_Roshar_Planet"
    Then no errors were logged

  Scenario: a colony can settle the rocky bodies and not the gas giants
    Then the body "Cosmere_Roshar_Planet" can be settled
    And the body "Cosmere_Roshar_Body_Ashyn" can be settled
    And the body "Cosmere_Roshar_Body_Braize" can be settled
    And the body "Cosmere_Roshar_Body_Salas" can be settled
    And the body "Cosmere_Roshar_Body_Nomon" can be settled
    And the body "Cosmere_Roshar_Body_Mishim" can be settled
    And the body "Cosmere_Roshar_Body_GasGiant1" cannot be settled
    And the body "Cosmere_Roshar_Body_GasGiant10" cannot be settled
    Then no errors were logged

  Scenario: the world Roshar is on the Rosharan planet
    Then the world "Roshar" is on the planet "Cosmere_Roshar_Planet"
    Then no errors were logged

  Scenario: Roshar has the vanilla orbit layer a start planet needs
    Then the planet "Cosmere_Roshar_Planet" has the layer "Orbit"
    Then no errors were logged
