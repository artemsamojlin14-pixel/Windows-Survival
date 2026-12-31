# Windows Survival

A first-person 3D survival prototype for Windows, built with Unity 2022.3 LTS.

## Current prototype

The first runtime prototype creates a small procedural pine forest when the scene starts:
- First-person movement and mouse look.
- Procedurally placed pine trees, stones, and branches.
- Resource pickup by looking at an item and pressing **E**.
- Basic outdoor lighting and distance fog.

The prototype currently uses Unity primitive meshes and generated materials. It is an early foundation, not a finished game.

## Controls

| Key | Action |
| --- | --- |
| W / A / S / D | Move |
| Mouse | Look |
| E | Collect a resource in front of you |
| Esc | Release the mouse |
| Left click | Capture the mouse again |

Collected resources are currently reported in the Unity Console. Inventory UI, crafting, saving, sound, and proper art assets are planned for later iterations.

## Open in Unity

1. Install Unity Hub and a Unity **2022.3 LTS** editor.
2. In Unity Hub choose **Add > Add project from disk**.
3. Select the cloned `Windows-Survival` folder.
4. Open the project and create/open an empty scene if needed.
5. Press Play. The prototype world is generated automatically at runtime.

## Build for Windows

In Unity open **File > Build Settings**, select **PC, Mac & Linux Standalone**, choose **Windows**, then use **Build**.

## Repository layout

- `Assets/Scripts/SurvivalBootstrap.cs` — procedural world and first-person prototype.
- `Packages/manifest.json` — Unity package dependencies.
- `ProjectSettings/ProjectVersion.txt` — editor version.
