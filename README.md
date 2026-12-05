# OPERATION: SHADOW STRIKE — Android Playtest Prototype

An original Unity FPS greybox prototype. It uses generated primitive geometry and does not contain Modern Combat 5 assets or code.

## Requirements
- Unity 2022.3 LTS (3D URP project recommended)
- Android Build Support, Android SDK & NDK Tools, and OpenJDK
- A computer running Unity Editor is currently required to import and build this project.

## Import and run
1. Create a new Unity 3D (URP) project.
2. Copy this repository's `Assets` folder into the project.
3. Create a scene named `UrbanTest`.
4. Add an empty GameObject named `DemoBootstrap` and attach `ShadowStrikeDemo`.
5. Set Environment to Urban and enemyCount to 8. Save, then press Play.
6. Duplicate the scene for DesertTest and JungleTest; change the Environment field in each.
7. Add scenes to Build Profiles / Build Settings, select Android, Landscape, and ARM64, then build.

## Controls
- Touch: left side to move, swipe right side to look, FIRE and RELOAD buttons.
- Editor: WASD, mouse, left click to shoot, R to reload, Left Shift to sprint.

## Prototype limitations
This is an early greybox test, not a finished game. It has no production character/weapon art, animation, campaign progression, save system, cinematic audio, advanced bot pathfinding, or polished touch joystick. The HUD is temporary IMGUI. Lighting and shader settings may need adjustment for the chosen render pipeline.

## APK status
This repository contains Unity source code, not an APK. An Android APK must be compiled using Unity Editor and Android build tools. Those tools are not available in this execution environment.

## First test feedback
Check movement, look, shooting, reload, enemy behavior, and frame rate. Share Unity Console errors or a screen recording when testing.
