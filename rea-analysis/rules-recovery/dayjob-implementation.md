# Day Job web reconstruction pass, 10 December 2026

Implements the bounded Day Job interaction shown in the user-supplied recording:
buy on desk, select plate, zoom, wipe food, show amount, collect, return to desk.
This pass does not establish full-game or pixel-perfect parity.

## Evidence used

- Original recording: `../video-reference-2026-12-09/source-recording.mp4`;
  comparison and timestamped frame manifests are in that directory.
- Exact coating sprite: `../exported-assets/10963_Sprite_10963.png` (223x253),
  referenced by prefab `a29660f4cac078844b120a5c458b3991`, renderer 137,
  external file 5 / sprite path 2. Its untrimmed size is 266x266.
- Trimmed source placement in the 266px plate: x=28.0267506,
  y-from-bottom=13.0267506, width=222.946503, height=252.973251.
  Parent and child transform offsets cancel; centers coincide.
- Native scratch path reported by the REA investigation:
  `HandleScratching` 0x224dce8, `ScratchAtUV` 0x224e56c,
  `ComputeNewlyScratchedPixels` 0x224eb9c,
  `CalculateScratchAmount` 0x224de78, `get_CoatingSize` 0x224cbb4.
  Progress counts accumulated brush-alpha crossings above 0.5; transparent
  coating pixels start cleared. Day Job disables visible-only normalization.
- `PlayerScratching.GetBrushTexture` 0x221b478 selects the dedicated SpongeID
  branch for Day Job, bypassing the ordinary hardness check. Hardness 99999
  therefore does not make this plate uncleanable.

## Implementation and limits

`DayJobCoating.cs` uses a 266x266 accumulated erase plane and original food
alpha support. The displayed food fades locally. A compressed byte plane is
saved in an additive pending-ticket field; older 64x48 boolean masks migrate
without resetting progress. Existing outcomes, wallets and payout rules stay
in the existing GameState system. Native accumulation uses floating point;
the recreation quantizes opacity to bytes.

The radial soft brush, radius, fade strength, cursor rotation, zoom easing and
0.35s transition are reconstruction choices. The original brush index-zero
texture, render shader, precise resistance and timing are not yet verified.
The info panel uses recovered baseline weights (ring weight transferred to
Clean) and level-adjusted values. The tutorial still forces Clean. Its exact
original tutorial information-panel behavior remains unverified.

The font and panel/button drawing remain the existing Unity IMGUI stack.
The export still uses a 16:9 viewport; the reference recording is 5:3.
Other desk HUD, shop order, gadgets, cosmetics, pause hierarchy, scene wipes,
music timing and later ticket/system parity are outside this pass.

## Validation

`ReconstructionBuild.Validate` includes native-derived mask/threshold fixtures,
local fade, stationary wiping, fractional save roundtrip, malformed save
recovery, old mask migration, trim geometry, tutorial and level-four payout.
Existing catalog, layout, payout modifier and save invariants remain enabled.

`../verify_dayjob_web.py` exercises the actual exported WebGL game: partial
cleaning cannot pay, Esc returns to the desk, reload retains identical partial
coating pixels, full cleaning exposes payout, $2 is credited once and survives
reload. See the separate verification artifacts for actual execution results;
the presence of a test script alone does not indicate a pass.

The first browser run caught visible overview-panel backgrounds during focus
and an accidental focus exit on the first near-edge stroke. The shared box
drawing now respects inherited opacity; Esc is the explicit return control.
The failed run is retained under `../web-check-dayjob/first-attempt/`.
