Feature: cosmere pickle smoke

  # No save is loaded. Def and mod steps run at the main menu, so this stays fast.
  Scenario: the suite and its steps are discovered
    Given mod "Cosmere.Core" is loaded
    Then def "Atium" of type "MetalDef" exists
    And the Cosmere metal "Atium" is loaded

  Scenario: the Interstellar Framework loads with Cosmere Core
    Given mod "CryptikLemur.InterstellarFramework" is loaded
    Then no errors were logged
