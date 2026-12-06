# OPERATION: SHADOW STRIKE — Android Playtest Prototype

An original Unity FPS greybox prototype built from generated primitive geometry. It does not contain Modern Combat 5 assets or code.

## Unity project
- Unity Editor: 6000.0.23f1 (Unity 6.0)
- Render pipeline: Built-in (no external render-pipeline package required)
- Android target: ARM64, landscape, min Android 6.0 (API 23)
- Package identifier: `com.markkelly.operationshadowstrike`
- Build scene: `Assets/Scenes/UrbanTest.unity`

## Repository layout
- `Assets/Scripts`: player, enemy, HUD, demo bootstrap, and environment menu scripts
- `Assets/Scenes/UrbanTest.unity`: first playable greybox arena
- `Packages/manifest.json`: Unity package manifest
- `ProjectSettings/`: editor version, Android player settings, and build scene list

## Build with Unity Build Automation
1. In Unity Dashboard, open Development → Build Automation → Configurations.
2. Confirm Source control is GitHub and the repository is `Markkelly256/operation-shadow-`.
3. Create or edit an Android target using branch `unity-project-setup` for the first verification build.
4. Set Unity version to the closest available Unity 6000.0 version (the project version is recorded in `ProjectSettings/ProjectVersion.txt`).
5. Select an Android-capable builder OS. The free-tier notice may restrict available builder machines; if the target cannot be built on the free tier, Unity will require an eligible paid builder plan.
6. Use Android SDK 35 and keep “Build app bundles (.aab) instead of an APK” disabled for a sideloadable APK.
7. Use the auto-generated debug keystore for testing only. Do not publish a debug-signed APK.
8. Save the configuration and trigger a build. Download the APK only after the build reports success.

## First playtest
The scene creates a simple arena, player controller, enemy capsules, and temporary IMGUI HUD at runtime.
- Touch: left side to move, swipe right side to look, FIRE and RELOAD buttons.
- Editor: WASD, mouse, left click to shoot, R to reload, Left Shift to sprint.

## Known prototype limitations
This is an early greybox test, not a finished game. It has no production character/weapon art, animation, campaign progression, save system, cinematic audio, advanced bot pathfinding, or polished touch joystick. Enemy movement is basic transform movement. The mobile movement control is rudimentary and needs device testing/refinement. Lighting/shader appearance may need adjustment on target devices.

## APK status
No APK is included in this repository. Unity Build Automation must compile the project before an installable APK exists. A successful build is not yet verified.
