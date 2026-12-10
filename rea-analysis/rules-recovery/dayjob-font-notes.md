# Day Job font investigation — focused handoff

10 December 2026. Read-only source/asset inspection; no gameplay or exported
web files changed. Exact original English information-panel font assignment
is **not yet established**. Do not change the font based only on these candidates.

## Confirmed retained facts

The selected raw inventory records and recovered TTF metadata/hashes are saved
in `dayjob-font-evidence.json`. Its source is
`rea-analysis/recovered-data/objects-deduplicated.json`.

| Source serialized file | Object path ID | Type | Observed name |
| --- | ---: | --- | --- |
| `sharedassets0.assets.split0` | 28 | Texture2D | `Pixellari SDF Atlas` |
| `sharedassets0.assets.split0` | 29 | Texture2D | `C&C Red Alert [INET] SDF Atlas` |
| `74a5091d8707f334b9a5c31ef71a64ba` | 3 | Font | `PerfectDOSVGA437` |
| `globalgamemanagers.assets.split0` | 1792 | MonoScript | `TMP_FontAsset`, namespace `TMPro`, assembly `Unity.TextMeshPro` |
| `globalgamemanagers.assets.split0` | 1539 | MonoScript | `LocalizedFont`, assembly `Assembly-CSharp` |

The inventory also names Noto and Liberation Sans SDF atlases for additional
scripts/locales. An atlas's presence does not prove a particular UI uses it.
The existence of `LocalizedFont` similarly does not establish its runtime
selection for the recorded language.

Recovered font files currently available:

- `rea-analysis/recovered-data/3.ttf`: PIL reports `Perfect DOS VGA 437`,
  `Regular`; 81,192 bytes; SHA-256
  `ab5f7798ce9d05aa09380fce2142b11690ba3216a73208954f87c6c63a035102`.
- `rea-analysis/recovered-data/81.ttf` and `LiberationSans.ttf`: PIL reports
  `Liberation Sans`, `Regular`; each 350,200 bytes; SHA-256
  `e5b0af421ea2bfbc1ac8d251d647268087ae82786234c57f757d1f0b90fa8b49`.
- `rea-analysis/prepare_game_assets.py` copies `3.ttf` to
  `ScritchyScratchyRebuild2/Assets/Resources/GameArt/pixel-font.ttf`.
  `MainMenuBootstrap.Awake` loads that resource; this is a reconstruction
  choice, not a recovered original TMP assignment.

No Pixellari or C&C Red Alert TTF is present in this small recovered-font set.
That does **not** prove those source fonts are absent from the APK.

## Focused path examined and limitation

Opened only the existing Day Job prefab source
`rea-analysis/unity-data/a29660f4cac078844b120a5c458b3991` using UnityPy,
and inspected its MonoBehaviour fallback type trees. Those returned no
top-level font fields. The retained `all-ticket-prefabs.json` records cover
Ticket/SymbolSlot plus selected scene objects, not a decoded TMP_Text schema
with `m_fontAsset` assignments. Consequently this inspection cannot link a
particular text GameObject to either atlas, identify the TMP font-asset path
ID, or establish the source font file/atlas fallback chain.

No broad scan, schema recovery, external font acquisition, or new REA setup
was attempted. Existing recovered inventory and TTF files were sufficient to
identify candidate names, not the exact assignment.

## Bounded next investigation

Decode the specific information-panel TMP text component's serialized
`m_fontAsset` PPtr; resolve its external file and path ID. Then inspect that
TMP_FontAsset's source-font reference, atlas texture references, glyph table,
character table and fallback-font list. If a matching embedded source Font
exists, recover that TTF. If it is absent, the original atlas plus glyph
metrics can support atlas rendering, subject to shader/material recovery.
Current evidence does not yet decide between those routes or prove that the
Pixellari/C&C candidates are the recorded panel's font.
