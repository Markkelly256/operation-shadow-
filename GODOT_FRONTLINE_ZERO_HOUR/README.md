# FRONTLINE: ZERO HOUR — Godot Vulkan project

This is the Godot game project folder in this repository. It is separate from the older Unity prototype.

## Import on Android
1. Download the repository ZIP from the godot-vulkan-game branch and extract it.
2. Open Godot 4.x Project Manager and choose Import.
3. Select GODOT_FRONTLINE_ZERO_HOUR/project.godot.
4. Import & Edit, then press Play.

## Current gameplay
- Procedurally generated training compound with walls, cover and command building.
- Player movement, jump and shooting.
- Five enemy bots that pursue and damage the player.
- First-person / third-person camera toggle.
- On-screen fire, camera and directional buttons.
- Vulkan Mobile renderer selected in project.godot.

## Controls
Desktop: WASD, Space to jump, right mouse button to capture mouse, left mouse button to fire.
Touch: directional buttons, FIRE and CAMERA.

## Vulkan note
The project selects Godot's Mobile renderer and Vulkan driver. VK_ERROR_SURFACE_LOST_KHR can still be caused by a device or driver surface loss; it cannot be guaranteed fixed by project settings alone. If the editor/device cannot initialize Vulkan, use Compatibility temporarily only to diagnose the device issue.

This is a playable gameplay prototype, not a finished commercial game. Character art, animation, audio, mission progression, save system and Android export signing still need production work.
