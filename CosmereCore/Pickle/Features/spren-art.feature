@quickstart:CosmereQuickstart
@same-world
@timeout:600
Feature: bonded spren draw their commissioned art

  Each spren kind loads a numbered set of south, east and north sprites. A set name carries the
  spren's sex, except for the Cryptics, whose sets have none. A spren with no set at all falls back
  to its kind's single placeholder sprite.

  Background:
    Given a colonist "Kaladin" exists
    And game speed is paused

  Scenario Outline: a <sex> <kind> draws its one commissioned set
    When I spawn a <sex> "Cosmere_Roshar_Race_<kind>" spren named "<name>" beside "Kaladin"
    Then "<name>" is drawn with texture "Things/Pawn/Animal/Spren/<kind>1_<sex>"
    And "<name>" is not drawn with texture "Things/Pawn/Animal/Spren/<kind>"
    And "<name>" is drawn at size 0.7
    And no errors were logged

    Examples:
      | kind             | sex    | name     |
      | Ashspren         | female | Emberly  |
      | Ashspren         | male   | Cinder   |
      | Cultivationspren | female | Wyndle   |
      | Cultivationspren | male   | Bramble  |
      | Highspren        | female | Edictia  |
      | Highspren        | male   | Nale     |
      | Inkspren         | female | Ivory    |
      | Inkspren         | male   | Quill    |
      | Lightspren       | female | Glimmer  |
      | Lightspren       | male   | Gleam    |
      | Mistspren        | female | Vapor    |
      | Mistspren        | male   | Haze     |
      | Peakspren        | female | Granite  |
      | Peakspren        | male   | Basalt   |

  Scenario Outline: a <sex> <kind> draws one of its commissioned sets
    When I spawn a <sex> "Cosmere_Roshar_Race_<kind>" spren named "<name>" beside "Kaladin"
    Then "<name>" is drawn with a texture matching "<pattern>"
    And "<name>" is not drawn with texture "Things/Pawn/Animal/Spren/<kind>"
    And "<name>" is drawn at size 0.7
    And no errors were logged

    Examples:
      | kind       | sex    | name    | pattern                                         |
      | Honorspren | female | Syl     | Things/Pawn/Animal/Spren/Honorspren[123]_female |
      | Honorspren | male   | Stormy  | Things/Pawn/Animal/Spren/Honorspren[123]_male   |
      | Cryptic    | female | Pattern | Things/Pawn/Animal/Spren/Cryptic[12]            |
      | Cryptic    | male   | Mmmm    | Things/Pawn/Animal/Spren/Cryptic[12]            |

  Scenario Outline: every <kind> set stands beside a colonist
    When I set up a gallery of <sets> "Cosmere_Roshar_Race_<kind>" sets beside "Kaladin"
    And I move the camera to "<middle>"
    And I zoom the camera to 3 cells
    When "Kaladin" faces south
    And every spren in the gallery faces south
    And I take a screenshot "spren-<shot>-south"
    When "Kaladin" faces east
    And every spren in the gallery faces east
    And I take a screenshot "spren-<shot>-east"
    When "Kaladin" faces north
    And every spren in the gallery faces north
    And I take a screenshot "spren-<shot>-north"
    Then no errors were logged

    Examples:
      | kind             | sets | middle             | shot             |
      | Ashspren         | 2    | Ashspren 1         | ashspren         |
      | Cryptic          | 2    | Cryptic 1          | cryptic          |
      | Cultivationspren | 2    | Cultivationspren 1 | cultivationspren |
      | Highspren        | 2    | Highspren 1        | highspren        |
      | Honorspren       | 6    | Honorspren 3       | honorspren       |
      | Inkspren         | 2    | Inkspren 1         | inkspren         |
      | Lightspren       | 2    | Lightspren 1       | lightspren       |
      | Mistspren        | 2    | Mistspren 1        | mistspren        |
      | Peakspren        | 2    | Peakspren 1        | peakspren        |
