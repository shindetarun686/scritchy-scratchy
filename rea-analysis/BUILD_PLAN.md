# Scritchy Scratchy recreation build plan

## Target

Build a separate Android recreation that matches the observed Scritchy Scratchy
visuals and behavior as closely as the recovered evidence allows. The reference
APK remains the comparison target; its runtime is not modified.

## Milestones

1. Recreate the 16:9 main menu: logo, pixel font treatment, wood panel,
   Play/Settings/Quit buttons, Discord and Credits buttons, shadows and layout.
2. Recreate the first gameplay scene: desk, ticket/gadget tabs, coin counter,
   Day Job ticket, telephone, settings button, music and transition timing.
3. Implement the scratch loop: ticket selection, scratch mask, revealed symbols,
   reward calculation, wallet update and 0/3 ticket counter.
4. Add tickets, gadgets, upgrades, progression, save/load, settings and audio.
5. Compare screenshots and interaction traces against BlueStacks after every
   milestone, then package and install a debug APK for side-by-side testing.

## Evidence and assets

- UnityPy exported 2,211 images and 114 audio entries under
  `exported-assets/`.
- `asset-manifest.csv` maps exported images to Unity object indices and source
  files; `sprites-preview.jpg` is the visual index.
- REA recovered the IL2CPP game type and method inventory, including Ticket,
  PlayerScratching, PlayerWallet, UpgradeShop and SaveManager.
- BlueStacks supplied the runtime reference screenshots and startup logs.

## Current implementation state

- REA recovered metadata and a visual/audio asset inventory. Native gameplay
  functions and the original balance tables are still unresolved.
- Unity 6000.3.28f1 is installed and licensed; the project is
  `../ScritchyScratchyRebuild2`.
- The complete recovered images remain under `exported-assets/`. The current
  Unity scene imports 25 selected art resources; its earlier unused full asset
  copy was moved to `unreferenced-unity-assets/` to speed platform switching.
- A Windows Unity player was built successfully on 8 December 2026 and exercised
  through its real UI. This is a reconstruction milestone, not the full game.
- The selected original art, Perfect DOS VGA 437 font, Day Job intro/loop and
  selected sound resources have been integrated. The runtime currently
  plays click, scratching and cashout effects.
- Verified: buy a Day Job, scratch it, collect rewards, unlock Quick Cash after
  three completions, block purchases when the desk is full without charging,
  save partial scratches, restart and restore wallet/pending tickets, then
  complete a restored ticket and collect its reward.
- Evidence: `player-check/progress-verification.json`, screenshots under
  `player-check/`, and Unity logs under the project's `Logs/` directory.
- Settings volume persistence and unaffordable-upgrade protection also passed
  through the real UI; see `player-check/settings-verification.json`.
- The localhost root now runs the actual Unity WebGL game, with loading
  progress and fullscreen support. Footer links retain Windows/APK downloads;
  the previous download landing page is preserved as `preview/downloads.html`.
- Browser buy/scratch/collect and save restoration after reload passed in Edge,
  with no browser errors or failed asset responses. Evidence is under
  `web-check/`, including `verification.json` and actual canvas screenshots.
- To play: run `../START_WEB_DEMO.bat` and open `http://127.0.0.1:8765/`.
  The exported demo runs without a Unity installation; rebuilding needs Unity
  WebGL Build Support. Export files are under `../preview/unity/`.
- Android SDK/JDK/CMake dependencies are installed under `toolchain/android`.
- Android compilation, package/signature verification, and BlueStacks touch
  buy/scratch/collect testing passed. The APK is `Builds/ScritchyRecreation.apk`
  inside the Unity project; evidence is `android-check/verification.json`.
  It installs separately as `local.reconstruction.scritchy`. Emulator startup
  was slow; broader gameplay and performance remain unverified on Android.

The new Unity code implements a playable ticket loop with 12 provisional card
definitions and four generic upgrades. Do not equate these with complete
original ticket mechanics or every shipped gadget. Challenges, loans, endings,
cosmetics, perks, night market and several original gadgets remain incomplete.
Prices beyond the observed Day Job, payouts and unlock thresholds need evidence.

Next: recover original TicketData/UpgradeData, compare behavior with the
original in BlueStacks, and implement missing systems. Windows, APK and WebGL
exports are now available; these remain a partial recreation of the original.

## Fidelity boundary

The APK provides shipped assets, metadata and observed behavior, but not the
original editable Unity project or source. Exact source-level recovery is not
guaranteed. Any public distribution of recovered third-party artwork, music,
fonts or branding requires the appropriate rights; local comparison and
authorized development remain separate from publication.
