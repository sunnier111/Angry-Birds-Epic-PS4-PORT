# Epic console controls

The Orbis-Win profile starts the game with `-epic-console`. The game selects objects and shows
highlighting instead of requiring the cursor to be moved.

| Button | Action |
|---|---|
| Left stick / D-pad | Selection of a bird, target, level or menu button |
| X | Confirm; in a fight first the bird, then the target, and X again |
| Circle / Options | Close information, cancel the selected target or go back |
| Triangle | Chili on the selected bird, when the game allows the ability to be used |
| L2 | Open or close the original details of the highlighted character |
| X in a comic | Next part; after the last part, continue onward |
| R1 in a comic / cutscene | Skip |
| R1 during a story scene | Toggle the existing scene fast-forward |

The selected level uses the alternative Hotspots_01 atlas supplied by the user.
The character has a light silhouette outline, prepared for the bird action — turquoise;
nest buttons and objects have a blue outline. Selecting the same bird as a target uses its support ability.
Circle first closes the character details; only the next press cancels the target.
Selecting a level with the stick moves the camera, but does not by itself start the level.
In the nest the stick/D-pad also selects birds and the available camp objects;
X opens their original screen. Hidden, inactive and obscured objects are skipped.

Confirmation windows take control away from the cutscene, comic and map. Initially
the cancel answer is highlighted. The X button performs a single action;
holding it should not activate the menu repeatedly. Losing focus or loading
clears the pending action and closes the character details.

Stats, combat rules, level unlocking and tutorial restrictions were not changed.
The details and abilities come from the existing game.

## Scope of verification

The `ConsoleControlsTests` check the real selection algorithm.
`ConsoleControlFlowTests` run the real control handling class
with controlled Unity and game service boundaries. They do not replace the PS4 gamepad or display.
The full build uses the pinned Unity 2021.3.6f1.

The PC player test on 24 November confirmed opening the details of a bird and an enemy,
blocking X while the details are open, closing with Circle, and a later attack
with the bird–target–X sequence. The test used the keyboard equivalents of the Orbis-Win profile,
not a physical PS4 gamepad. Confirmation windows were checked in the control class tests;
an attempt to go back during the initial tutorial did not open the window in the player.
Separate PS4 hardware confirmation remains undone. The current result is
in `docs/HANDOFF.md` and `Reports/`.

selection-blue version: the character outline after the projection fix was confirmed by
the user in the PC player. The agent observed matching blue outlines on the round map
buttons and on the shop object in the nest, and entry into the nest with the X button.
The new nest navigation has four regression cases in ConsoleControlFlowTests.
This does not mean this version was checked on PS4 hardware.

Character outlines are visible during action selection. During attack animations,
pig turns and automatic combat they are hidden. The turquoise outline appears right
after a bird is selected for an action, also before the selection is moved to the target.
The hints use the original AngryBirds-Regular font, without a background panel.
The new PlayStation Edition screen with a native bar appears only at game
start-up; the other loading screens keep their original look.
