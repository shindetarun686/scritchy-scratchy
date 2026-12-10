REA CATALOGUE AND HUD PASS - 10 December 2026

The refreshed web demo is live at http://127.0.0.1:8765/. Catalogue cards
follow the supplied APK's TicketData order. The first catalogue begins Two
Win, Mini Scratch, Apple Tree; unrevealed tickets display anonymous locked
cards. The desk now shows the current earnings goal beneath the wallet.
Unity recovered-rule validation passed; WebGL exported with zero errors.
Edge verified purchase, partial-save reload pixels, cleaning, one-time
payout, and saved wallet/completion. Evidence: rules-recovery/
catalog-hud-evidence.md, Logs/catalog-hud-web-build.log, and web-check-
catalog-hud/verification.json. The right upgrade panel, trash can, exact
locked-card art and several gameplay systems still need parity work.

REA DAY JOB WEB BUILD - 10 December 2026

Updated web demo: http://127.0.0.1:8765/ (refresh an already-open page).
Play -> buy Day Job -> select the small plate -> hold/drag the sponge ->
collect the yellow amount button. Esc returns an unfinished plate to the desk.

Implemented the recovered food sprite with its original trim placement,
266x266 local accumulated cleaning, transparent-pixel support and threshold
counting. Added plate focus/zoom, sponge cursor, description/chance/value panel,
yellow payout and desk return. Partial opacity saves in a compressed additive
field; legacy boolean masks and pending outcomes remain readable.

Verified the exported WebGL game in Edge: partial cleaning cannot pay; the
partially cleaned plate is pixel-identical after reload; full cleaning pays
$2 once; collection returns to the desk; wallet/completion survive reload.
No uncaught JS errors or failed asset requests. Unity validation and export
passed with 0 errors, including 25 layouts/1200 generation runs, payout/save
fixtures, local fade, stationary wiping, legacy migration and level-4 payout.

Evidence: rules-recovery/dayjob-verification.json, dayjob-native-notes.md,
dayjob-implementation.md, and web-check-dayjob/verification.json/screenshots.
The first failed browser attempt is retained under web-check-dayjob/first-attempt/.

Not full parity: exact brush/shader, fonts, timing, remaining desk UI and game
systems still need work. Original Pixellari and C&C Red Alert atlases are
identified; exact information-panel TMP font binding is unresolved. Next:
resolve that binding/glyph metrics, then continue the remaining video gaps.
See rules-recovery/dayjob-font-notes.md and video-reference-2026-12-09/COMPARISON.md.
Android APK and public/Vercel deployment were not refreshed in this web pass.

REA ORIGINAL VIDEO COMPARISON - 9 December 2026

Reviewed the user-supplied 44.137-second v1.2.98 recording using 45 overview and
45 event frames. Source video, hashes, frames and comparison images are retained
in video-reference-2026-12-09/; see COMPARISON.md and comparison.json there.

The 12 recorded gaps prioritize Day Job zoom/focus, original food coating and
sponge, ticket info, yellow cashout/return flow, desk HUD and upgrades, catalogue
lock presentation, separate Gadgets inventory, cosmetics, pause menu, scene
wipes, and original UI font assignments. The exact food sprite is recovered:
exported-assets/10963_Sprite_10963.png (prefab Coating renderer137, external5).

The demonstrated level-4 payout matches recovered rules: wallet61 -> purchase60
-> collect70; goal691 -> 701. Do not change the level-0 tutorial payout to $10.
Later tickets/systems, exact scrub hardness, font bindings and audio alignment
remain unresolved. No gameplay source or exported build changed in this pass.

REA SLOT LAYOUT PASS - 9 December 2026

Fixed the 17 slot-count differences using recovered prefab hierarchy order.
Generation and rendering share TicketLayouts.json (27 templates, 138 slots;
25 definitions mapped). Berry Picking now separates nine ordinary-symbol slots
from its multiplier slot. Symbol count caps remain enforced. Circular scratch
footprints and blocked coating are consistent across drawing and brush hits.
Existing pending outcomes, scratch bits and payouts remain saved.

Unity checks PASSED: 17 counts, 25 layouts, 1,200 generated outcomes, slot type
restrictions, maxCount, accessible mask cells, payouts and legacy saves.
Web export: PASSED (zero errors). Browser verification: PASSED.
Play locally: http://127.0.0.1:8765/
Checks: buy, partial scratch, reload, full scratch, $2 payout, wallet reload;
no uncaught JavaScript errors or failed game asset responses.
Verification and hashes: rules-recovery/slot-layout-verification.json.

Evidence: rules-recovery/SLOT_LAYOUT_RECOVERY.md and slot-layout-count-audit.json.
The older generator-slot-count-audit.json remains the pre-change baseline.
Special-template mapping, exact mask extents, cashout reveal semantics and
original BlueStacks trace comparison remain unfinished. APK/public hosting
have not been updated by this pass.

REA PAYOUT MODIFIER PASS - 9 December 2026

The calculation layer now includes recovered payout perks, additive loan income
reductions, machine tiers, challenge income/symbol rules, and Loan Shark. Exact
shop/offer/feeding/challenge flows remain unfinished. Thirty-five perks, five
loan rules, twenty-six machine tiers and nine challenge declarations are imported
with hashes in Assets/Resources/OriginalRules/provenance.json.

Corrections from additional native evidence: type-2 HasJackpot differs from
Super_ ticket identity; super tickets use original-card XP; type-4 multipliers
use max(1, value * integer groups), rather than exponentiation. Loan payouts skip
ticket multipliers. Automatic scratch and per-slot scratch fractions persist.
All three Unity validation suites passed, process exit 0:
Logs/modifier-validation.log. Details, native addresses and limitations:
rules-recovery/PAYOUT_MODIFIERS.md and modifier-native-evidence.json.

WebGL export succeeded (zero errors, Unity exit 0). Browser checks passed for buy/scratch/collect and save restoration.
See web-check-payout-modifiers/verification.json. APK and public deployment are unchanged.

Remaining: exact generation/reveal/claim behavior, acquisitions and player UI for
these systems, challenge restrictions, other gadgets, prestige/endings/cosmetics,
effects and timing, original APK runtime comparison, and refreshed exports.
Whole-game completion has not been established; no reliable finish date yet.

# Scritchy Scratchy recreation build plan

## Recovered rules revision â€” 8 December

The supplied APK's JSON tables are now recovered: 50 ticket records including
special variants, 170 symbols, 43 upgrades and 33 progression goals. Unity imports
these tables with source hashes. See `rules-recovery/RULES_RECOVERY_STATUS.txt`
for native instruction addresses, provenance, applied changes and remaining gaps.

The source now applies recovered prices, XP growth, scratch thresholds and
earnings-goal counters to its existing ticket subset. Day Job uses the native
level-zero Clean override, baseline post-tutorial outcome weights, signed payouts
and level multiplier. The ring chance requires a perk; raw JSON chances alone
would give the wrong baseline. Reward claims and later card generators are still
incomplete. The new browser export built successfully and passed actual Edge
playthrough checks: premature collection blocked, partial scratches restored,
tutorial payout collected, and wallet/completion restored after reload. Evidence:
`web-check-recovered-rules/verification.json`; Unity's recovered-rule fixtures
passed in `../ScritchyScratchyRebuild2/Logs/recovered-rules-web-2.log`.
Windows/APK downloads below remain the earlier provisional-rules revision.

## REA prefab and payout pass - 9 December

REA/UnityPy recovered three shipped Ticket prefab layouts from the original
Unity data: Two Win has three horizontal slots at local x -0.285, -0.005 and
0.275; Mini Scratch has five staggered slots at the recovered two-row
coordinates; Day Job has one plate slot at local (-0.01, 0.045). All recovered
SymbolSlot prefabs use customScratchRatio=0.60, and the prefab records expose
the original scratch materials, coatings and highlight references. The raw
records are in rules-recovery/early-ticket-prefabs.json; the concise layout
table is rules-recovery/ticket-layout-summary.json.

The Unity interaction now uses those slot footprints for Two Win, Mini Scratch
and Day Job. Scratching outside a slot does not count, blocked slots are
non-interactive, and completion ignores blocked cells. Ticket purchases derive
blocked-slot counts from each recovered ticket's blockedSlotsMin/Max range.
The native Ticket::GetValue branch for type-4 multiplier symbols is also
implemented; negative symbol values remain penalties. The special-rule fixtures
and the full recovered catalog validation pass in
Logs/special-rules-validation.log. WebGL export was not refreshed in this
pass because Unity's generated Bee player cache hung during the player step;
the source validation is green and the previous export remains available.


Historical verification below describes the earlier export, including its old
Quick Cash unlock. It does not validate the new earnings-based progression.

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

- REA recovered metadata and a visual/audio asset inventory. The new rules pass
  additionally recovered serialized balance tables and selected native baseline
  arithmetic; complete gameplay reconstruction remains unresolved.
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
The recovered tables establish original prices and thresholds; their runtime
use and each special ticket's mechanics still need complete implementation.

Next: finish later ticket generators and original claim flows, compare behavior
with the original in BlueStacks, and implement missing systems. Windows, APK and WebGL
exports are now available; these remain a partial recreation of the original.

## Fidelity boundary

The APK provides shipped assets, metadata and observed behavior, but not the
original editable Unity project or source. Exact source-level recovery is not
guaranteed. Any public distribution of recovered third-party artwork, music,
fonts or branding requires the appropriate rights; local comparison and
authorized development remain separate from publication.

## REA parity milestone — 9 December

REA reopened the supplied APK from a stable local copy and verified the shipped IL2CPP metadata (metadata version 31; 50 ticket records, 170 symbols, 43 upgrades and 33 progression goals). The native binary remains retained, but its IL2CPP registration has an ambiguous additional module record in the current provider environment, so native addresses remain analyst-derived until independently resolved.

The Unity catalog now appends every recovered ticket record while preserving the first twelve definition indices for existing saves. Shop filtering hides loan, challenge and super-ticket records that are not ordinary catalog purchases; ordinary cards use the recovered catalog, price and symbol tables. Unity validation, WebGL export, and Edge checks passed. Evidence is in `web-check-catalog-expansion/verification.json`.

Full parity is still open. The next REA-backed work is ticket prefab slot geometry and scratch strength/hardness, followed by runtime traces for special tickets, perks, gadgets, challenges, loans, machine/prestige, and reward claims. Each branch needs an original runtime trace and a matching Unity fixture before it is considered exact.

## REA full prefab extraction — 9 December

The candidate scan now covers all recovered ticket identifiers. REA/UnityPy parsed 269 candidate Unity data files and found 27 distinct Ticket prefabs (165 Ticket/SymbolSlot records, zero parser errors). Layout evidence is in `rules-recovery/all-ticket-prefabs.json` and the compact `rules-recovery/all-ticket-layouts.json`. Recovered cards include The Bomb, Hand of Death, Scratch My Back, Loan, Thrift Store, Trick or Treat, Super Final Chance, Two Win, Slot Machine, Challenge Complete, To the Moon, Super Jackpot Chance, Xmas Countdown, Snake Eyes, Bank Break, Final Chance, Berry Picking, Quick Cash, Booster Pack, Mini Scratch, Internal Documents, Day Job, Runestone, Final Chance_Win, Sand Dollars, Apple Tree and Lucky Cat. All recovered SymbolSlot components use `customScratchRatio=0.60`, `highlightDuration=0.60`, and the default brush/material flags.

`MainMenuBootstrap` now resolves slot geometry by ticket name and uses recovered center positions for all 27 layouts. Circular masks are driven by recovered prefab flags rather than legacy definition indices. Unity's recovered-rules validation marker passed after the change (`Logs/all-layout-validation.log`). The browser export was not refreshed because the Unity Bee player compilation cache stalled; the source and validation are current, while `preview/unity` remains the previous export.

## Special payout branch pass — 9 December

`GameState` now exposes the native type-2 `IsSuperJackpot` condition and routes settlement through a ticket multiplier helper. The recovered fixtures cover ordinary jackpot symbols (Two Win Money Bag), type-4 multiplier symbols (Slot Machine), Final Chance_Win type-3 settlement, and Super_Two Win type-3 payout. Unity validation passed in `Logs/special-payout-validation.log`. Perk, loan, machine and challenge multipliers remain separate layers because their managers still require runtime evidence.

## Android package and hosted download - 10 December 2026

Unity built `Builds/ScratchDeskDemo.apk` successfully (zero errors), with app label
`Scratch Desk Demo` and package `local.reconstruction.scratchdeskdemo`. The APK
has a valid v2 signature and zip alignment; it targets Android API 26+ and
contains only the `armeabi-v7a` native ABI. No device launch was available
for this build. The public download is
https://raw.githubusercontent.com/shindetarun686/scritchy-scratchy/refs/heads/main/preview/downloads/ScratchDeskDemo.apk (HTTP 200,
35,159,869 bytes). Full original gameplay parity remains unfinished.
