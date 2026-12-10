# Recovered ticket slots — 9 December 2026

Generation and rendering now use one imported layout table instead of counting
the available symbol types. This corrects the 17 differences recorded in
`generator-slot-count-audit.json` for newly generated tickets. The corrected
comparison is retained in [slot-layout-count-audit.json](slot-layout-count-audit.json).

`../import_ticket_layouts.py` imports 27 verified Ticket prefabs and 138
SymbolSlot components from `all-ticket-prefabs.json`. It traverses serialized
`m_Children` order under `Ticket.symbolsParent`; sorting numbered slot names
would change the original generation order. The imported resource and source
hashes are recorded in
`../../ScritchyScratchyRebuild2/Assets/Resources/OriginalRules/ticket-layout-provenance.json`.

Twenty-five layouts directly match ticket definitions. The two generic templates
(`Super Final Chance` and `Super Jackpot Chance`) have no established mapping to
the remaining special variants. Those variants retain their provisional counts.

Native `Ticket::GenerateSymbols` around `0x22526e0` filters eligible symbols by
`SymbolSlot.slotType`: 0 accepts all types, 1 accepts type-4 multipliers, and 2
excludes type 4. Berry Picking therefore has nine ordinary-symbol slots and a
separate final multiplier slot. The removal branch at `0x2252a10..0x2252a50`
enforces nonzero `maxCount`; an exhausted pool is no longer repopulated with
ineligible symbols. See [GenerateSymbols](Ticket__GenerateSymbols.asm.txt) and
the retained predicates [type != 4](__c___GenerateSymbols_b__121_0.asm.txt) and
[type == 4](__c___GenerateSymbols_b__121_1.asm.txt).

The renderer uses recovered relative centers and circular flags, with fitted
coating bounds. Rendering, brush hits and progress share the same footprint.
Blocked slots retain their coating when brushed. Slot progress uses the parent
ticket's scratch ratio, consistent with `SymbolSlot.CalculateScratchAmount`;
the slot's custom ratio is a fallback in the native code.

Existing pending saves keep their outcomes, symbol counts, scratch state and
rewards. Tickets whose saved count differs from the recovered layout use a
fallback grid so every saved symbol remains accessible.

Validation covers the 17 corrected counts, all 25 mapped layouts, 1,200 generated
outcomes across three luck settings, slot type restrictions, symbol count caps,
reachable coating cells, Berry Picking and blocked-symbol payouts, and legacy
saves. Unity validation and WebGL export passed. The browser baseline also passed
buying, partial scratch blocking, partial save/reload, full scratching, the $2
tutorial payout and wallet reload, with no JavaScript errors or failed game
asset responses. Other layouts were checked by Unity fixtures. Results and
export hashes are in [slot-layout-verification.json](slot-layout-verification.json).

This is static prefab/native evidence. Exact coating meshes, aggregate cashout
semantics, special-template mapping, blocked-slot probabilities and original
BlueStacks runtime traces remain unresolved. Fitted bounds are reconstruction
choices and are not evidence of pixel-exact parity.
