# Food Tower Defense

A Unity 2D tower defense game for portrait Android and iOS. Enemies cross a 10-column by 8-row board from left to right on rows 2 and 5, counting from zero at the top. Place Pizza, Burger, or Taco on empty green tiles and defend the base through five waves.

## Open and play

1. In Unity Hub, install Unity **6000.0.62f1** and add this repository root as an existing project. Let Unity import the project and resolve Input System 1.14.2. If Unity prompts for an Editor restart after changing the input backend, restart before entering Play mode.
2. Open `Assets/Scenes/Defense.unity` from the Project window. Set the Game view to **9:16 Portrait** and enter Play mode. The board is generated when Play mode starts.
3. Select a tower and click or tap a green tile. Pizza is selected initially. Press **Start wave 1** when ready. Towers fire automatically at the nearest enemy in range.
4. Defeated enemies earn coins. Enemies that leave either lane damage the base. Start each subsequent wave after the previous one clears. **Play again** resets the board after victory or defeat.

The three towers and the Chomper enemy each have a prefab in `Assets/Prefabs` and a stats asset in `Assets/Data`. Edit those assets to tune damage, range, costs, and enemy stats. The wave schedule lives in `Assets/Scripts/Game/WaveDirector.cs`. The prototype uses generated sprites and has no external art dependencies.

## Build for mobile

- **Android** — Install Android Build Support, SDK & NDK Tools, and OpenJDK from Unity Hub. Open **File → Build Profiles**, activate Android, confirm **Portrait** under **Player Settings → Resolution and Presentation**, and use **Build And Run** on a connected test device.
- **iOS** — Install iOS Build Support from Unity Hub. Activate iOS in **Build Profiles**, confirm **Portrait** in Player Settings, and build the Xcode project. On macOS, open that project in Xcode, configure signing for your team, and run it on a device.

The Defense scene is enabled in the project build scene list. Set the bundle identifier and signing credentials for your own builds as needed.

## Editor and device smoke test

- Enter Play mode and confirm a 10×8 grid and unobstructed HUD. Verify placement spends the displayed coin cost, and clicks on a lane, an occupied tile, outside the board, or on a tile with insufficient coins spend nothing.
- Start a wave and confirm enemies traverse both lanes left to right. Buy all three tower types across waves and confirm each fires only when a target reaches range. Check that kills award coins and leaks remove base health.
- With towers, clear five waves and verify victory and reset. Skip placing towers in a separate run to verify defeat and reset.
- On Android and iOS devices, check a tap on a tower or wave button never places a tower, the board and HUD fit the safe area, and rotating the device keeps portrait orientation.
