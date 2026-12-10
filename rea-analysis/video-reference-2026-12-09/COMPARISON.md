# Original gameplay recording compared with the current web build

The recording confirms several substantial presentation and interaction gaps.
The first implementation pass should reproduce the Day Job desk-to-zoom-to-collect
flow, the food coating, the sponge cursor and the information panel. Rebuilding
those together will make the demonstrated gameplay much closer to the original.

## Evidence and coverage

- User-supplied recording: `Record_2026-12-09-15-46-46.mp4`, 29,529,450 bytes,
  approximately 44.137 seconds. SHA-256:
  `29f2a89f5f0f731d0c7bce48f5eb49b95fa2a91d17a3460ef465665e345c0646`.
- Stored pixels are 720 by 1200. Applying the recorded 270-degree clockwise
  rotation produces the correct 1200 by 720 display. Do not reconstruct the UI
  from the sideways decoded frames.
- The footer visibly reads **v1.2.98**. The supplied APK manifest independently
  identifies `com.fundaygames.scritchyscratchy`, versionName 1.2.98,
  versionCode 1161. Matching labels support comparison but do not prove that the
  recording came from the identical APK bytes or the same device configuration.
- Reviewed 45 one-second samples and 45 selected event samples, mostly spaced
  0.25 seconds apart. [manifest.json](manifest.json) and
  [events/manifest.json](events/manifest.json) retain actual decoded timestamps
  and individual image hashes. This is sampled visual review, not continuous
  frame or audio analysis. Event times below are approximate recording offsets.
- The original save is progressed: Day Job level 4, Two Win level 3, wallet $61
  and earnings goal 691/1000. Our comparison screenshots use a fresh tutorial
  save. Differences in levels, available upgrades and wallet amounts must not
  be mistaken for defects.
- Current build reference: [browser verification](../web-check-slot-layouts/verification.json)
  and [source/build hashes](../rules-recovery/slot-layout-verification.json).

## Changes supported by the recording

| ID / priority | Video evidence | Current reconstruction | Required change |
|---|---|---|---|
| V01 / high | 00:05–00:08: tickets at left, wallet and goal bar above them, three upgrades at right, phone on desk, trash can at lower right. | Goal progress is in a modal; right upgrades and the trash can are absent. Scene proportions differ. | Reproduce the desk/HUD anchors and separate upgrades panel. Match the same viewport before measuring pixel positions. |
| V02 / high | 00:08.5–00:10: buying creates a small plate; selecting it zooms the desk into a large plate and information panel. | A plate remains in one fixed small desk slot. | Add a selected-ticket state and an animated focus view with a return to the desk after collection. Do not infer unrestricted dragging from this clip. |
| V03 / high | 00:10–00:22: colored food leftovers fade during scrubbing; the yellow sponge follows the interaction point at changing angles. | Brown generated noise is erased with a binary 64×48 mask; the sponge is not rendered as the active tool. | Use the recovered food sprite and sponge. Recover the actual fade/scrub update and hardness behavior before choosing mask resolution or resistance. The video alone does not establish whether fading is spatial, global, or a combination. |
| V04 / high | 00:10–00:23: a dark panel shows Day Job's description, clean/broken sprites, 90%/10% chances and +$10/−$10 values. | No ticket information panel. | Render descriptions, sprite rows, effective chances and level-adjusted values from recovered data. Recover the original value formatter for other amounts. |
| V05 / high | 00:22.25–00:23.25: a yellow $10 button appears under the cleaned plate; collection returns to the desk by about 00:23.5. Wallet becomes $70 and the goal becomes 701/1000. | A generic green Collect/Finish button appears; there is no focused-view return transition. | Match the completion presentation, yellow amount button and desk-return sequence. Preserve manual collection: this recording does not show automatic payout. |
| V06 / high | 00:05–00:08 and 00:31–00:35: Day Job is separate above Catalogue #1; Two Win and Mini Scratch are shown, followed by anonymous Locked entries. | Named locked tickets are listed and sorted alphabetically within catalogue groups. | Recover catalogue order and the rules for anonymous locked placeholders, revealed unaffordable cards and catalogue headers. Keep this save-state dependence explicit. |
| V07 / medium | 00:05–00:08: Scratch Luck level 0 costs $200; Scratch Size level 1 costs $200; Tin Coin shows Strength 2 and costs $1000. | Four generic upgrades are under Gadgets; Tin Coin/tool strength progression is absent. | Separate upgrades from the Gadgets inventory and implement the tool progression. Existing recovered prices agree with these numbers. |
| V08 / medium | 00:25.5–00:30: the red ticket icon opens a scrollable decorative selection grid with phones, bins, tables/covers and characters; the counter reads 0. | The top-left auxiliary button opens a generic progress/prestige panel. | Recover the cosmetics window, item identity, currency, selection/ownership states and scrolling. Visible item appearance alone does not establish purchase prices or unlock rules. |
| V09 / medium | About 00:32: Gadgets shows Trash Can / Owned and anonymous locked entries; the physical trash can remains on the desk. | Gadgets shows brush/capacity/bot/luck upgrades. | Implement the gadget inventory separately from upgrades. This clip does not demonstrate trash-can disposal, its rewards or its restrictions. |
| V10 / medium | 00:37.25–00:39.5: the gear opens Return, Settings, Reset Progress / Deletes Save, and Main Menu on a small wooden panel. | The gear opens volume controls and reset directly; Save & Menu is always visible on the desk. | Reproduce the pause-menu hierarchy and entry/exit states. Settings and destructive-reset behavior are not exercised in this clip. |
| V11 / medium | Approximately 00:03.75–00:04.75 and 00:39.75–00:41: an animated diagonal circle/diamond wipe covers and reveals scenes. | Scene changes are immediate. | Reconstruct the wipe direction, pattern, easing and timing; bracket event bounds with the retained frames rather than assuming a fixed one-second transition. |
| V12 / medium | All UI views: text shape, spacing, outlines, button borders and panel treatments differ from our screenshot. | Runtime loads Perfect DOS VGA 437 as one font for all labels. | Trace the original element-specific TMP/font assignments and reproduce original styles. A recovered TTF's presence does not prove it was the visible gameplay font. |

## Exact assets identified for the next pass

The Day Job coating is linked by serialized prefab references, not selected by
filename resemblance:

1. Ticket prefab `a29660f4cac078844b120a5c458b3991`, source SHA-256
   `85407bbe61d1fb08887a1622ad7cf1241b070024701fe99d8db16e3fc99646b6`.
2. GameObject **Coating**, SpriteRenderer path ID **137** references external file
   **5**, Sprite path ID **2**.
3. That external file resolves to `7869075e6c82d184c99090eed676b79d`.
4. The export manifest maps it to
   [10963_Sprite_10963.png](../exported-assets/10963_Sprite_10963.png), 223×253.
   Its pink/beige food and yellow noodle pattern visually agree with the clip.
5. The original plate is
   [13738_Sprite_13738.png](../exported-assets/13738_Sprite_13738.png), 266×266,
   and the sponge is
   [08646_Sprite_8646.png](../exported-assets/08646_Sprite_8646.png), 54×58.
   Both are already in the runtime asset set. Preserve the coating's original
   pivot and placement; stretching its trimmed image across the plate would
   introduce another mismatch.

Prefab evidence: [all-ticket-prefabs.json](../rules-recovery/all-ticket-prefabs.json).
Export identity: [asset-manifest.csv](../exported-assets/asset-manifest.csv).

## Rules already consistent with this clip

Day Job's recovered base values are +2 and −2 with level growth 1.5. At level 4,
the unmodified values are ±10.125, consistent with the displayed ±$10 and the
observed integer wallet delta. Without the ring perk, its weight transfers to
Clean, consistent with 90% clean and 10% broken after the tutorial.

The visible transaction is **61 → 60 → 70**, and the earnings goal is
**691 → 701**. This is one successful Day Job observation. It corroborates the
baseline rounding/payout path, not every modifier, RNG distribution or failed
outcome. The existing $2 tutorial behavior should not be changed to $10.

Recovered upgrade data likewise explains the visible prices: Scratch Luck
starts at $200; base-coin Scratch Size costs 25×8^level, giving $200 at level 1;
Tin Coin costs $1000 and has strength increase 2. The mismatch here is mainly
the missing tool system and where these controls appear.

Day Job's data declares hardness **99999**. The recording nevertheless shows a
finite cleaning interaction. Trace its special handling before applying that
number as a generic resistance coefficient.

## Source locations and comparison images

- Fixed card/panel geometry: `MainMenuBootstrap.cs:68`, `TicketLayoutGeometry.cs:19`.
- Generated coating and binary progress: `MainMenuBootstrap.cs:78`, `:89`.
- Shop sorting: `MainMenuBootstrap.cs:163`, `:184`.
- Generic gadgets, abbreviated symbols and collection: `MainMenuBootstrap.cs:191`, `:202`, `:206`.
- Modal hierarchy: `MainMenuBootstrap.cs:218`.
- Font choice: `MainMenuBootstrap.cs:17`; copied from `3.ttf` by `prepare_game_assets.py:19`.
- Payout growth and rounding: `GameState.cs:196`, `:223`.
- [Desk comparison](desk-comparison.jpg), [Day Job comparison](dayjob-comparison.jpg).
  These images deliberately label the different save states and source sizes.

## Implementation order

1. Day Job focus/zoom, information panel, original food overlay and sponge,
   followed by yellow cashout and the return to the desk. Trace scrub semantics
   and font assignments as part of this pass.
2. Desk HUD, right-side upgrades, catalogue ordering/locked placeholders and
   the separate Gadgets inventory with its trash-can state.
3. Pause hierarchy, scene wipes and the visible cosmetics selection flow.
4. Repeat the same recorded interactions in the reconstruction at matching
   resolution and equivalent save state; compare frames and wallet transitions.

This clip does not demonstrate Two Win scratching, later ticket families,
blocked slots, special variants, perks, loans, challenges, machine feeding,
prestige, endings, cosmetic purchases or reward claims. They remain open.
Music and sound effects have not been listened to or aligned in this pass.
No gameplay source, APK, WebGL export or public deployment was changed by this
comparison pass.
