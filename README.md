# Dynamic Parkour System — Unity 6 Classroom Edition

**Status: preview for teacher testing.** This fork targets Unity 6.0 LTS (6000.0.x) with Cinemachine 2.10 and the Unity Input System. It has received a source-level review, not a Unity Editor compile/play/build test or district security approval. Later Unity versions are not guaranteed. Do not install on school computers until your teacher/IT approves the exact revision. The original project was made in Unity 2019.4; do not open or copy its legacy project settings into your own game.

## What can I build?
Create a third-person parkour game with running, vaulting, sliding, ledge climbing, hanging and jumping between obstacles. The player uses raycasts to sense nearby surfaces, animation to show the action and a Rigidbody to move. You can build a level without rewriting the controller.

## Part 1 — Set up a project (about 10 minutes)
1. Open Unity Hub. Use the teacher-approved Unity 6.0 LTS editor version. Create a **3D (Built-In Render Pipeline)** project or back up an existing compatible project. Universal 3D (URP) is possible but may need material conversion.
2. Open **Window > Package Management > Package Manager** (or **Window > Package Manager**, depending on your Unity version).
3. Use the Unity Registry to install **Input System** and **Cinemachine 2.10.7** (or a teacher-approved 2.10.x version available for your editor). Do NOT install Cinemachine 3 for this preview. If your project already uses Cinemachine 3, stop and ask your teacher; downgrading may break existing cameras. Use the Package Manager + > Install package by name if needed: `com.unity.cinemachine`, version `2.10.7`; `com.unity.inputsystem`, using the supported released version for your editor (reference: 1.20.1 for Unity 6.0).
4. Open **Edit > Project Settings > Player > Other Settings > Active Input Handling**. Select **Both** and restart Unity if prompted. The controller uses Input System actions, and some camera settings use legacy Mouse X/Y axes. Keep the default mouse axes.
5. Save your scene. Check the Console for errors before importing.

## Part 2 — Download and import
Use only the teacher-approved copy of this fork, not the upstream release executable or old .unitypackage.

**Option A — Source ZIP (preview, no Git installation needed)**
1. Go to the [classroom branch](https://github.com/SMalone16/Dynamic-Parkour-System/tree/unity6-classroom) and use the teacher-provided, approved revision. For teacher review only, [download the preview ZIP](https://github.com/SMalone16/Dynamic-Parkour-System/archive/refs/heads/unity6-classroom.zip).
2. Extract the ZIP in File Explorer. Do not run any programs or open the old Unity project.
3. Inside the extracted folder, navigate to `Dynamic Parkour System/Assets/`. Copy **only** the inner `Dynamic Parkour System` folder and its adjacent `Dynamic Parkour System.meta` file (if present) into your own project's `Assets` folder. Keep all files and .meta files together so Unity remembers references.
4. Return to Unity and allow import and script compilation. Do not copy the repository's Packages or ProjectSettings folders. Do not import a second copy of the system.

**Option B — Teacher-provided .unitypackage**
If your teacher has tested, approved and exported a classroom package, open your project and select **Assets > Import Package > Custom Package**, choose the supplied .unitypackage, review the file list, and click Import. Install the Unity Registry dependencies from Part 1 first. A .unitypackage is not currently published by this fork; do not use the old upstream binary release.

## Part 3 — Add tags and layers BEFORE opening the demo
Open **Edit > Project Settings > Tags and Layers**. Add the following custom tags exactly (capitalization and spaces matter): `Ledge`, `Vault`, `Deep Jump`, `Slide`, `Reach`, `Pole`. The built-in Player and MainCamera tags already exist.

The supplied prefabs store numeric layer indices. In a fresh project, set User Layer 8 = **Ledge**, 9 = **Wall**, 10 = **Player**. If your project already uses those indices, do not overwrite them. Ask your teacher to remap every parkour object, layer mask and camera collision mask before using the system.

## Part 4 — Play the practice course
1. In the Project window open `Assets/Dynamic Parkour System/Scenes/Testing.unity` (save your own scene first).
2. Make sure the scene has one active player with its included camera rig. Press Play. Click the Game view to focus it.
3. Walk, run, climb and slide through the course. If an action does not trigger, check the collider, tag, layer and enabled Vault Actions settings.
4. Stop Play mode before making permanent changes. Use **File > Save As** to save a new practice scene in your own Assets folder.

| Action | Keyboard / mouse | Gamepad |
| --- | --- | --- |
| Move | WASD | Left stick |
| Look | Mouse | Right stick (verify binding) |
| Sprint (hold) | Left Shift | Right trigger |
| Jump / climb | Space | South button (Xbox A / PS Cross) |
| Drop / slide | C | East button (Xbox B / PS Circle) |

## Part 5 — Put parkour in your own game
1. Open your own scene. Make a ground plane or cube with a collider.
2. Disable or remove the scene's original Main Camera if you are using the included player camera. Drag `Prefabs/Player.prefab` into the scene. Place it above the ground. Keep the rig and the PlayerModel child together.
3. Check that the player's camera is tagged MainCamera and that the Third Person Controller's main camera, free camera, camera controller and colliders are assigned. Keep the original Animator Controller and humanoid avatar for the first test.
4. From `Prefabs/Environment/Vault`, drag in **Obstacle**, **Box** and **Slide**. From **Climb**, use **Ledge** or **Small Ledge**, plus **Climbable Ledges Manager** when linking ledges. From **Jump**, try **Pole**, **Pilar** and **Jump Points**. Keep existing child points, colliders, tags and layers. Move and rotate these examples to design your own course rather than making new geometry from scratch.
5. Select the PlayerModel and inspect Movement Character Controller (walk/run speed, feet IK), Detection Character Controller (rays and masks), Vaulting Controller (enabled actions), and Climb Controller (hand/foot targets). Change one value at a time. Turn off debug rays and gizmos when not investigating. Use the original action configuration assets in `Resources/ActionsConfig` for tuning; preserve their names.
6. Playtest every change. For new ledges use the existing point helper on a duplicate, generate/update points intentionally in Edit mode, then update connections in the ledge manager. Do not run the generation controls on your only copy of a scene.
7. Save your scene and add it through **File > Build Profiles > Scene List**. Test a Windows development build with your teacher before submitting.

### Troubleshooting
- Red errors mentioning CinemachineFreeLook / CinemachineVirtualCamera: confirm Cinemachine **2.10.x**, not 3.x.
- Input errors or camera won't move: confirm Input System installed, Active Input Handling = Both, default Mouse X/Y axes, and restart.
- Missing scripts or references: check that you copied the entire folder with .meta files and installed both packages before import. Do not regenerate GUIDs.
- Pink materials: use a Built-In 3D project or the URP material converter on a backup; this preview does not include a validated URP migration.
- Can't climb/vault: verify exact tags, layer indices, colliders, ledge points and enabled Vault Actions. Inspect the Console.
- Camera is wrong: ensure only one active MainCamera / Audio Listener and the prefab references are assigned.
- Security warning: stop and show your teacher or IT. Do not disable or bypass protection.

## Teacher / IT validation
See [SECURITY.md](SECURITY.md) for the audit limits and [TESTING.md](TESTING.md) for the acceptance checklist. Before distributing, test the exact commit in a clean Unity 6 project, confirm model and animation redistribution rights, and obtain district approval. To export an approved .unitypackage, select only the inner Dynamic Parkour System asset folder in Unity, choose Assets > Export Package, inspect the dependency list (exclude unrelated assets, executables and DLLs), preserve .meta files, export, test re-import into a fresh project and record its SHA-256. Publish or share only the approved export. Do not bundle editor installation files or other students' work.

## Credits and license
Original Dynamic Parkour System by Èric Canela ([upstream](https://github.com/knela96/Dynamic-Parkour-System)), MIT license; see [LICENSE](LICENSE). Original character and animations are attributed to [Mixamo](https://www.mixamo.com/). The MIT license does not independently establish redistribution rights for third-party models/animations; verify those separately before distributing a package. [Original demo video](https://www.youtube.com/watch?v=mw6ozapAuYY).
