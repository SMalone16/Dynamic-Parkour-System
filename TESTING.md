# Teacher acceptance checklist (not yet run)

Target: Unity 6.0 LTS, Built-In 3D, Cinemachine 2.10.x and the Unity Registry Input System. Use an isolated test project. Record editor/package versions, OS, commit, test date and any failures.

- [ ] IT scans approved ZIP and all imported assets; review third-party license terms.
- [ ] Fresh project with correct dependencies and Both input handling imports without compiler errors.
- [ ] Tags and layers 8/9/10 configured; no missing scripts, broken prefab references or pink materials.
- [ ] Demo scene runs: walk, sprint, jump, climb, slide, drop, vault, ledge-to-ledge and pole jump.
- [ ] Camera follows, switches for slide, and responds to mouse and gamepad; one active Main Camera/AudioListener.
- [ ] Test enabled/disabled Reach independently from Slide; feet IK disabled while falling and restored on landing.
- [ ] Check input enable/disable and scene reload; no accidental game exit or unexpected exceptions.
- [ ] Duplicate ledges, regenerate indicators and connections; repeated rebuilds do not duplicate links.
- [ ] Drag Player and obstacles into a separate scene; repeat actions and confirm layer masks.
- [ ] Make a Windows standalone development build and run it. Check Console/Player log.
- [ ] Use Unity Profiler in a representative scene; record CPU frame time, GC allocations, physics and animation cost before/after. No performance improvement has been measured.
- [ ] If testing URP or later Unity 6 versions, record results separately.
- [ ] Export and re-import a .unitypackage in a second clean project; scan it and record SHA-256 before student distribution.

A passing checklist and teacher/IT approval are required before treating this preview as classroom-ready.
