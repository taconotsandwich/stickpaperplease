Stick Monster Fight (Game Jam Project)
====================================

A small Unity game made for a game jam. This repository contains the Unity project and source code for "Stick Monster Fight" — the itch.io page for the original jam build is:

https://taconotsandwich.itch.io/stick-monster-fight

Quick overview
--------------
- Project type: Unity (2D)
- Unity Editor version: 6000.0.59f2 (see ProjectSettings/ProjectVersion.txt)
- Main scene: Assets/Scenes/SampleScene.unity

How to open
-----------
1. Install Unity Hub and add a Unity Editor matching the project version above (or a compatible 2024+ version). The project was created with the editor string: `m_EditorVersion: 6000.0.59f2`.
2. Open Unity Hub -> "Add" -> select this repository folder: `stickypaperplease`.
3. Open the project in the Unity Editor.
4. In the Project window open `Assets/Scenes/SampleScene.unity` and press Play to run.

Controls
--------
Controls are implemented in `Assets/Scripts/Player/JetFighter.cs`. Default controls (using Unity's Input Manager axes):

- Move: Arrow keys or WASD (Horizontal / Vertical axes)
- Dash: Left Shift (configurable via the `dashKey` field on the `JetFighter` component)
- Shoot: auto-fire (the player fires repeatedly automatically)

Gameplay
--------
Fight the boss and survive. The project contains a `BossMonster` with different movement and firing patterns. Enemy and projectile behaviors are in `Assets/Scripts/Boss/BossMonster.cs` and `Assets/Scripts/Projectiles/`.

Build / Run notes
-----------------
- Make sure the correct Unity version or a compatible newer editor is used. If you open the project in a different major editor version you may be prompted to upgrade project files.
- The project uses 2D physics (Rigidbody2D). Play mode should work in the Editor without further setup.
- If assets or prefabs are missing when opening the scene, check `Assets/Prefabs` and `Assets/Sprites` (not all art may be included in this repo copy).

Troubleshooting
---------------
- Game objects missing behavior: Check that scripts compile (Console window). If assembly or namespace issues appear, reimport all assets via: Assets -> Reimport All.
- Input not working: The project uses the legacy Input Manager (Input.GetAxis). Confirm Input Axes are present in Project Settings -> Input Manager. Alternatively migrate to the new Input System.
- Errors referring to `GameManager.Instance` or `CameraManager.Instance`: Ensure the related manager GameObjects are present in the opened scene and not disabled.

Credits
-------
- Original jam page: https://taconotsandwich.itch.io/stick-monster-fight
- This repository: created from the game jam project by the author (see itch.io for details)

License
-------
No license is provided in the repository. If you want others to reuse the project, consider adding an appropriate LICENSE (MIT, Apache-2.0, etc.).

Contact / Contribution
----------------------
If you'd like help improving this repo (README updates, adding build scripts, or fixing Editor warnings), open an issue or create a PR.

