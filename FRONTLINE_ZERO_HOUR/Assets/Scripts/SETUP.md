# First player and camera setup

The first code foundation is committed, but these scripts are not yet connected to a scene.

## Create the player
1. Create a Capsule GameObject named Player.
2. Add a CharacterController component. Keep its center near (0, 1, 0), height about 2, and radius about 0.35.
3. Add PlayerMotor and PlayerLook to Player.
4. Create a child empty GameObject named CameraPivot at local position (0, 1.6, 0).
5. Add the Main Camera as a child of CameraPivot and set its local position to (0, 0, 0).
6. Assign CameraPivot to PlayerLook's Pitch Pivot.
7. Add CameraPerspectiveSwitcher to Player and assign Main Camera to Camera Transform.
8. Add a Canvas and UI controls later; connect their events to MobileInputBridge.

## Mobile UI event connections
- Virtual joystick drag: call MobileInputBridge.Move(Vector2).
- Right-side look drag: call MobileInputBridge.Look(Vector2).
- Sprint button press/release: call SprintDown() / SprintUp().
- Jump button: call Jump().
- Camera button: call SwitchCamera().

The UI controls themselves still need to be created. These public methods provide the connection points.

## Current limitations
- This is a code foundation, not a finished player prefab or playable scene.
- The camera switch changes camera position only. Third-person collision avoidance, aiming offsets, and animation integration remain to be implemented.
- The movement/look scripts support editor keyboard/mouse testing and expose methods for a mobile UI layer.
- Test camera parenting and CharacterController dimensions in Unity before building an APK.
