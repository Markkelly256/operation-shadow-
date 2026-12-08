# FRONTLINE: ZERO HOUR

A clean-start, single-player military campaign shooter for Android. The game will support switchable first-person and third-person camera perspectives.

## Project targets
- Unity Editor: 6000.0.23f1 (Unity 6.0)
- Platform: Android
- Architecture: ARM64
- Orientation: Landscape
- Game mode: Offline single-player campaign
- Camera: First-person / third-person toggle
- Visual direction: Realistic military atmosphere with mobile-optimized rendering
- Initial device target: Redmi-class Android 12 phone; performance and graphics quality must be verified on-device.

## Project principles
1. Build a stable playable vertical slice before expanding the campaign.
2. Keep player, camera, weapons, enemy AI, mission logic, UI, and save systems modular.
3. Use original or properly licensed assets only.
4. Provide scalable graphics settings and sensible mobile defaults.
5. Preserve the previous OPERATION: SHADOW STRIKE project on the main branch. This branch is the new development line.

## Campaign roadmap
- Operation 01: Urban Warfare
- Operation 02: Desert Storm
- Operation 03: Jungle Strike

## First playable milestone
- Main menu and training scene
- Touch movement, look, fire, reload, sprint, crouch, and jump
- Working first-person / third-person camera switch
- One test weapon
- One basic enemy type
- Health, ammunition, and mission objective HUD
- Android ARM64 development APK

## Unity setup
Open this folder as the Unity project root. Use Unity 6000.0.23f1 where available. Install Android Build Support, Android SDK & NDK Tools, and OpenJDK through Unity Hub/Unity installation management before attempting an Android build.

The initial scaffold is not yet a playable game and does not contain a completed scene, production assets, or a verified APK. Those will be added and tested in subsequent milestones.
