# Historical pause checkpoint — 7 December 2026

Resumed at the user's request on 8 December 2026. Read BUILD_PLAN.md and
CURRENT_STATUS.txt (when present) for the latest verified state. The notes below
describe the earlier pause and are retained as history.

User asked to continue tomorrow. Do not continue builds or extraction overnight.

## Actual implementation state

Unity project: `../ScritchyScratchyRebuild2` (Unity 6000.3.28f1).

New work this session:

- `Assets/Scripts/GameState.cs`: ticket purchase, wallet, pending tickets,
  cashout protection, unlocks, ticket experience, four upgrades, prestige,
  JSON save model and corrupt-save recovery. Twelve ticket definitions have
  provisional balance values, not recovered original payout tables.
- `Assets/Scripts/MainMenuBootstrap.cs`: replaced placeholder with menu,
  desk scene, ticket/gadget shops, scratch masks, mouse/touch scratching,
  reward collection, automatic scratching, settings, save/load and progress UI.
  Audio currently falls back to synthesized UI tones until tracks are imported.
- `Assets/Editor/ReconstructionBuild.cs`: scene generation, state invariant
  checks, Windows/Android/WebGL entry points. Android uses Mono ARMv7 for the
  development build to avoid the lengthy original IL2CPP compilation.
- `Assets/Resources/GameArt`: 23 mapped original assets copied from recovered
  PNGs (logo, desk, phone, gear, coin, plate, ticket art, etc.).
- `rea-analysis/game-art-map.json` maps those resources back to export indices.
- `rea-analysis/catalog/sheet-0.jpg` through `sheet-6.jpg` index recovered sprites.
- `catalog_assets.py`, `prepare_game_assets.py`, `recover_game_data.py` are
  repeatable analysis/preparation helpers.

## Verification and limits

NO successful validation or new playable build has been established for these
changes. Do not describe this as the full original game or a verified APK.
The old localhost HTML preview is still separate and contains placeholders;
it does not show this new Unity implementation.

First Unity setup attempt failed because Package Manager did not connect within
30 seconds. Second attempt used `-noUpm`; inspect
`Logs/reconstruction-setup-2.log` for its final progress before retrying.
The older prototype APK build was still compiling C++ from an earlier turn;
it was stopped intentionally. Do not restart that old BuildFirstApk entry point.

The user has a separate Unity tutorial project open: leave that process alone.
Only reconstruction batch jobs and this session's data extraction are stopped.

## REA evidence

REA re-read stable metadata copied to
`C:/Users/shind/AppData/Local/Temp/scratch-metadata.dat`.
SHA256: ec165f57f405fd3242e80ad161bce2813d1403dc77bfbac99233487bc3ccbadd
Parent evidence: ev_dbefc27b2dff9868ead21edadfe6872aa5c905356ef937a3c2ca1468fee41e13
`game-types-evidence.json` retains the second game type page (7702–8106).
It confirms considerably more original systems than implemented so far,
including challenges, loans, endings, perks, night market, cosmetics, spells,
printer, furnace, subscription bot and machine. These remain incomplete.
Native method bodies and actual balance rules have not been recovered.

## Data extraction issue to fix next

The new UnityPy pass recovers real names (earlier exports used generic names).
Some MonoBehaviour typetrees also decode. See `recovered-data/objects.json`.
The first running script accidentally revisited each `.splitN` file, causing
duplicate records; the script is now fixed to process only `.split0`.
It also now writes JSON atomically. Rerun to finish/deduplicate the inventory.
Fonts and audio exports, if successful, are in `recovered-data/`; inspect them
before importing. Do not claim the soundtrack or original font is integrated.

## Next steps

1. Inspect setup logs, resolve compile/runtime errors, run ReconstructionBuild.Validate.
2. Finish named data extraction; recover TicketData/UpgradeData and original font/audio.
3. Generate a valid scene via ReconstructionBuild.Setup (overwrite old manual YAML).
4. Build and run Windows player; test buying, scratching, payout, duplicate payout,
   settings, save/reload, pending ticket restoration, upgrades and unlocks.
5. Build Android via ReconstructionBuild.Android, install side by side under
   `local.reconstruction.scritchy`, test in BlueStacks.
6. Build WebGL for localhost if requested; retire misleading screenshot HTML.
7. Continue original-system recovery and comparison. Full fidelity remains unproven.
