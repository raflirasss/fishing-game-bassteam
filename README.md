# Bass Team

A Unity 2D pixel art game, made as a farewell gift for Bass. Unity 6000.7.1f1, Windows x64.

Open the scene **`Assets/BassTeam/Scenes/Main.unity`** and press Play.

## Screenshots

| | |
|---|---|
| ![Bass faces the lake, with the text PRESS SPACE TO CAST REEL](docs/screenshots/1-cast.png) | ![The timing bar with a moving marker and a green zone](docs/screenshots/2-timing.png) |
| Press Space to cast | Press Space again when the marker is in the green |
| ![Bass holds up the item that was caught](docs/screenshots/3-catch.png) | ![The open book with 7 of 15 items](docs/screenshots/4-book.png) |
| Every catch belongs to someone on the team | The book collects all 15 items |
| ![A letter with a photo and a voice note](docs/screenshots/5-letter.png) | ![The closing screen with confetti](docs/screenshots/6-ending.png) |
| Each item opens a letter, with an optional photo and voice note | The ending, after the last item |

The items, letters and photos shown here are DUMMY placeholders.

## What to open for each change

Everything here is done in the Unity Editor, without touching code. **Make changes while Play Mode is off.** Scene changes made during Play Mode are lost as soon as you stop playing.

| To change | Open | Where |
|---|---|---|
| Marker speed, zone width, waiting time, cast height | `Data/GameTuning` | all the numbers are there, hover over one to see what it does |
| One person's item name, letter, photo, voice note | `Data/People/{Name}` | tick **Edited By Hand** afterwards |
| One person's voice note, without going through `Submissions/` | put the file in `Audio/Voice/` and assign it in `Data/People/{Name}` | tick **Edited By Hand**, then run Import Submissions once to create the waveform |
| Order of the people in the book | `Data/Roster` | drag the rows |
| Text on screen (PRESS SPACE..., It got away!, titles, buttons) | scene, click the object, then its child called `Text` | the Text box |
| The "Not caught yet" text | scene, `Book Panel` | Not Caught Text |
| Fullscreen button texts, window size | scene, `Settings Panel` | Fullscreen button |
| Sounds and how loud each one is | scene, `Game Audio` | Sounds |
| Music volume while reading a letter | scene, `Game Menus` | Volume of music and water |
| Amount, colours and speed of the confetti | scene, `Confetti` | |
| Bar shake, zone flash | scene, `Timing Bar` | Miss, Hit |
| Item bounce, bobber tug | scene, `Fishing Effects` | Small movements |
| Look of all text buttons at once (image, font, colour) | `Prefabs/Text Button` | position and size are still set per button in the scene |
| Look of all icon buttons, sliders or book slots at once | `Prefabs/Icon Button`, `Slider`, `Book Slot` | same as above |

`Data/`, `Audio/` and `Prefabs/` are in `Assets/BassTeam/`. To find an object in the scene, type its name in the search box of the Hierarchy panel.

## Moving things on screen

Just drag them in the Scene view. The game reads the positions from the scene and rounds them to whole pixels when it starts.

- **Bobber**: where the hook lands. The splash and ripples follow it. Move `Alert` as well, the "!" that appears on a hit.
- **Rod Tip** (child of `Rod`): the tip of the rod, where the line starts.
- **Caught Item**: where the item sits above Bass's head.
- **Lake Area**: the area where the water glints.
- **Text boxes** (`Cast Prompt`, `First Time Hint`, `Message`): their width adjusts to the text. To see the result without pressing Play, right-click the Text Panel component and choose **Fit to text**.

To keep everything sharp, only use font size **16 or 32**, and **always keep Scale at 1**. To make something bigger, change its Width and Height.

## Replacing pictures and sounds

Overwrite the file in `Assets/BassTeam/Art/` or `Assets/BassTeam/Audio/Sfx/` and keep the same name. That's it.

- Music: put `music.ogg` in `Assets/BassTeam/Audio/Resources/`. The game also runs without it.
- An animation is one image with its frames side by side, from left to right. The number of frames is worked out from the image width.
- The scripts in `tools/` only create placeholder art and sounds. They never overwrite a file you have replaced. To get a placeholder back, delete the file and run `python tools/make_all.py`.

## The Bass Team menu

- **Import Submissions**: brings in what the team has sent from the `Submissions/` folder. Safe to run again. People with **Edited By Hand** ticked are left alone, and the order in the Roster stays the same.
- **Check Setup**: looks for empty fields, scaled objects, people without a slot and similar problems. Click a line in the Console to jump to the object. Run this after making a lot of changes.
- **Build Windows**: creates `Build/Windows/BassTeam.exe`. It asks first if there is still DUMMY data. Afterwards, open `installer/BassTeam.iss` in Inno Setup and choose Compile to create `installer/Output/BassTeam-Setup.exe`.

## Adding a person

1. In `Data/People`, right-click and choose Create, Bass Team, Person. Fill in the name.
2. Add it to the list in `Data/Roster`.
3. For more than 15 people: duplicate one `Slot` in `Book Panel`, move it, then add it to the **Slots** list in `Book Panel`.
4. Run **Check Setup**.

To remove a person, just delete their row from the Roster. Unused slots disappear on their own.

## Changing the code

The code is in `Assets/BassTeam/Scripts/`, with one job per file. Start with `FishingGame.cs` (the fishing flow) or `GameMenus.cs` (book, letters, settings).

- Objects are linked to each other in the Inspector. There are no singletons, and nothing is looked up by name.
- Renaming a `[SerializeField]` field empties its value in the Inspector. Add `[FormerlySerializedAs("oldName")]` above it, or fill it in again.
- The form of an item name ("Jay's Kitchen Knife") is built in one place: `PersonData.FullItemName`.
- To add a sound, add it to `enum Sound` and add its field in `GameAudio.cs`.
- After a change, run the tests: Window, General, Test Runner, EditMode, Run All.

## If something breaks

- The game won't start: read the first red line in the Console, then run **Check Setup**.
- To undo all changes to one file since the last commit: `git checkout -- "path/to/file"`.
- The player's progress is saved in `%USERPROFILE%\AppData\LocalLow\Bass Team\Bass Team\save.json`. Delete it to start from zero, or use Reset progress in the settings.
