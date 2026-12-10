# Day Job native evidence handoff

Recorded 10 December 2026 from the preceding read-only inspection. This note
supports the bounded Day Job UI/cleaning reconstruction; it does not establish
whole-game or runtime parity. No gameplay files were changed for this handoff.

## Identity and evidence status

- Supplied APK: `Scritchy-Scratchy-v1.2.98-unlocked-apkvision.apk`, SHA-256
  `b4faa79f03c3b856aa736a430dd19f53608c768e2e862d6b8cde1e830c73cdb8`.
- Read-only `aapt dump badging` observed package
  `com.fundaygames.scritchyscratchy`, versionName `1.2.98`, versionCode `1161`.
- Inspected binary: `rea-analysis/libil2cpp.so`, SHA-256
  `15c4b1f873eb5263d27a0653a32aadf6a6fc400918f5ab8971021279fa96e1fd`.
- Metadata: `rea-analysis/global-metadata.dat`, SHA-256
  `ec165f57f405fd3242e80ad161bce2813d1403dc77bfbac99233487bc3ccbadd`.
- Native method linkage is analyst-derived from retained metadata tokens and
  ELF relocation ownership. Function bounds use the next candidate address;
  they are not proven complete control-flow graphs. These are static
  observations, not original-game runtime traces.

Existing retained evidence under `rea-analysis/rules-recovery/`:

- `source-snapshot.json`: APK/binary/metadata identity.
- `native-game-method-candidates.json`: method/address candidates.
- `native-link-validation.json` and `native-ticket-probe.json`: linkage context.
- `native-selected-literals.json`: slot `0x4b5ad30` resolves to `Day Job`.
- `SymbolSlot__CalculateScratchAmount.asm.txt`: retained raw disassembly.
- `Ticket__Scratch.asm.txt`, `Ticket__OnSlotScratched.asm.txt`,
  `Ticket__OnScratchPercentageChanged.asm.txt`: retained raw disassembly.
- `all-ticket-prefabs.json`: header-verified serialized prefab data.
- `SLOT_LAYOUT_RECOVERY.md`: previous layout provenance and limitations.

The additional methods below were narrowly disassembled from the retained
binary and printed in tool results during the prior inspection. Separate full
raw disassembly files for those methods were not written by that inspection;
this note preserves the concrete observations and exact addresses. It does not
represent a complete raw-evidence bundle for those additional methods.

## Local brushing and completion

1. `SymbolSlot::HandleScratching`, `0x224dce8..0x224de78`, derives local coating
   UV from current scratch world position and coating bounds, then calls
   `DrawInterpolatedBrushStrokes` (`0x224e2f8`) or `ScratchAtUV`
   (`0x224e56c`). `ScratchAtUV`, `0x224e56c..0x224e6dc`, writes the brush at the
   local UV into the render texture and calls `ComputeNewlyScratchedPixels`.
   No global whole-coating fade was found in these inspected paths.
2. `SymbolSlot::Update`, `0x224d9bc..0x224db14`, calls the scratch handler while
   scratch input is active. Repeated active frames can apply the brush at the
   same position; a one-time boolean stamp cannot reproduce gradual repeated
   wiping. This does not independently establish frame-rate normalization.
3. `SymbolSlot::ComputeNewlyScratchedPixels`, `0x224eb9c..0x224ee7c`, reads
   brush pixel alpha at `0x224ed74`, adds it to the target pixel's stored float
   at `0x224eda4`, increments the cleared-pixel count only when **old <= 0.5
   and new > 0.5** at `0x224eda8..0x224edc4`, and stores the accumulated float
   at `0x224ee34`. Completion progress is a count of threshold-crossed pixels,
   not mean opacity removal. The visual shader blend was not recovered here.
4. `SymbolSlot::InitializeMaskFromCoating`, `0x224ce38..0x224d2b0`, ordinary
   initialization path `0x224d1f4..0x224d270`, marks source-alpha-zero pixels
   as accumulated 1 and counts them already cleared. Nontransparent source
   pixels start at 0. The initial cleared count is retained at `0x224d270`.
5. `SymbolSlot::CalculateScratchAmount`, `0x224de78..0x224dfa0`, computes
   cleared count / total mask pixels at `0x224dea4..0x224ded8`. An optional
   visible-ratio branch subtracts an initial count when enabled. Day Job has
   `useVisibleScratchRatio = 0`, so that subtraction is disabled. It takes
   the parent ticket's scratch ratio when available (`0x224df50..0x224df70`)
   and reveals at ratio >= threshold (`0x224df74..0x224df98`).
6. `SymbolSlot::get_CoatingSize`, `0x224cbb4..0x224cc30`, obtains coating
   texture width/height. `CreateRenderTexture`, `0x224cd3c..0x224ce38`, uses
   those dimensions. Day Job's source coating texture is **266 x 266**, not
   the reconstruction's earlier 64 x 48 approximation.

Read-only PIL counts of `rea-analysis/exported-assets/10962_Texture2D_10962.png`:

- Total: 70,756 pixels (266 x 266).
- Alpha zero: 38,669, initially cleared (fraction 0.5465119565831873).
- Nonzero alpha: 32,087; all these pixels have alpha 255 in this source image.
- Day Job threshold is 0.98. At the source resolution, at least 69,341 total
  pixels must count cleared, requiring 30,672 newly cleared food pixels,
  approximately 95.59% of food support. Requiring 98% of food pixels instead
  would use a different denominator.
- Trimmed `10963_Sprite_10963.png` contains the same 32,087 opaque pixels and
  24,332 transparent pixels in its 223 x 253 exported image.

## Sponge and hardness

Day Job's serialized hardness is 99,999. It must remain sponge-cleanable:

- `PlayerScratching::GetBrushTexture`, `0x221b478..0x221b8dc`, compares the
  ticket identifier using the Day Job literal at `0x221b610..0x221b650`.
- For Day Job it substitutes `PlayerScratchTool::get_SpongeID` at
  `0x221b658..0x221b668` before the dedicated brush lookup.
- Successful lookup calls `SetCanScratch(true)` and selects brush index 0 at
  `0x221b68c..0x221b6ac`, before the ordinary hardness checks beginning
  `0x221b6b0`.
- The generic fallback checks tool strength against hardness; its blocking
  comparison at `0x221b6f0..0x221b704` is strength - hardness <= -3, otherwise
  it selects a mapped brush. Do not apply that generic block to Day Job's
  successful dedicated sponge branch.
- Exact sponge brush index-0 texture identity/dimensions/intensity were not
  recovered in this inspection. Do not label an estimated brush as exact.

## Food sprite placement and prefab fields

Header-verified prefab: `all-ticket-prefabs.json`, file
`a29660f4cac078844b120a5c458b3991`, Ticket path ID 408, SymbolSlot path ID 593.

- Coating SpriteRenderer path 137 (GameObject `Coating`) references external
  file 5 / path ID 2. Read-only UnityPy resolves external 5 to
  `7869075e6c82d184c99090eed676b79d`.
- That sprite is `Day Job_Coating`, original rect (0,0,266,266), pivot
  (0.5,0.5), pixels-per-unit 100, offset (0,0), no renderer flips.
- Render-data textureRect is (28.0267505646,13.0267505646,
  222.9465026855,252.9732513428); textureRectOffset is
  (28.0267505646,13.0267505646). The original texture is 266 x 266.
- Manifest mapping: `rea-analysis/exported-assets/asset-manifest.csv`,
  sprite index 10963 -> `10963_Sprite_10963.png`; texture index 10962 ->
  `10962_Texture2D_10962.png`.
- Plate BG SpriteRenderer path 136 references external 4 / path ID 2,
  resolving to `8d43acfdce9c3f34b8052a832be42596`; sprite index 13738 ->
  `13738_Sprite_13738.png`. It has full 266 x 266 rect, same pivot and PPU.
- Symbol Slot Transform 123 position (-0.01,+0.045) and Coating Transform
  128 position (+0.01,-0.045) cancel. Transform 129 and the Symbols parent
  131 are identity. BG Transform 126 is centered. Plate/coating centers
  therefore coincide before any runtime animation.

For a trimmed-food image drawn into a plate rectangle of width W and height H:

    left = plate.left + (28.0267505646 / 266) * W
    top = plate.top + ((266 - 13.0267505646 - 252.9732513428) / 266) * H
    width = (222.9465026855 / 266) * W
    height = (252.9732513428 / 266) * H

Top is effectively zero, within floating-point error. Do not stretch the
trimmed 223 x 253 image over the entire plate.

Confirmed SymbolSlot fields: `particleSkipCount=2`,
`interpolatedBrushSteps=30`, `stampSpacing=0`, `useCustomBrush=0`,
`clickAndHoldModeRadiusMult=0.6999999881`, horizontal and vertical speed
multipliers `0.6000000238`, `highlightDuration=0.6000000238`,
`showHighlightFlash=1`, `customScratchRatio=0.6000000238`,
`clearPixelsOutsideScreen=0`, `useVisibleScratchRatio=0`.
The custom scratch ratio is a fallback; the parent Day Job data ratio is 0.98.

## Limits and unchanged numeric rules

Unknown: exact sponge brush texture/intensity/size, GPU blending, frame-rate
normalization, input interpolation timing, particle reproduction, and runtime
mask persistence. A reconstructed per-pixel fade with recovered progress
thresholds still needs calibration against the video/runtime.

Existing baseline numeric rules agree with the video and do not require a
payout change: Clean +2 / Broken -2, multiplier 1.5^level; level 4 gives
+/-10.125 before formatting/integer-wallet rounding, displayed/settled as
+/-10 in the observed baseline. Ring absent gives Clean 90% / Broken 10%.
See `RULES_RECOVERY_STATUS.txt`, `Ticket__GetMult.asm.txt`,
`Helper__GetPredictedValueFloat.asm.txt`, `Helper__Round.asm.txt`, and imported
`Assets/Resources/OriginalRules/TicketData.json` / `SymbolData.json`.
