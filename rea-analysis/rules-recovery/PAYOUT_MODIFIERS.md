# Payout modifier recovery

This pass implements the calculation layer. It does not complete perk purchases,
loan offers, machine feeding, challenge entry/exit, or reward claims. The tests
inject saved states to exercise arithmetic; original runtime comparisons remain
outstanding. Full game parity and a completion date are unestablished.

## Source identity and evidence

- APK SHA-256: `b4faa79f03c3b856aa736a430dd19f53608c768e2e862d6b8cde1e830c73cdb8`.
- Native SHA-256: `15c4b1f873eb5263d27a0653a32aadf6a6fc400918f5ab8971021279fa96e1fd`.
- Metadata SHA-256: `ec165f57f405fd3242e80ad161bce2813d1403dc77bfbac99233487bc3ccbadd`.
- REA metadata parent: `ev_4edff86b036be19bad31a5805f29c65f621d4105c63f6c97792753a2f117a7eb`.
- REA field view: `ev_be23f00943664a356c3a27593ce4c0b74cda4297e4cd9bdc461b5ca359bba08e`.
- `modifier-native-evidence.json` preserves enum defaults, literal slots, and
  instructions of the type-4 helper. `recover_modifier_evidence.py` reproduces
  these reads from local copies with both hashes checked.
- Native addresses use the previously retained analyst-derived IL2CPP candidate
  linkage. Disassembly extents are bounded by the next candidate address and are
  not proven complete control-flow graphs or runtime observations.

## Implemented findings

| Finding | Static source | Implementation scope |
| --- | --- | --- |
| Type-2 matching marks a jackpot; super-ticket identity independently tests `Super_` | `Ticket__HasJackpot.asm.txt`, `Ticket__IsSuperJackpotTicket.asm.txt`, literal `0x4b602a0` | Separate `HasJackpot` and `IsSuperJackpot` methods |
| Super tickets inherit the original ticket's progression rate and level | `Ticket__GetMult.asm.txt` at `0x2254014..0x22540b4` | Resolves the original definition index, rather than using the super ticket's XP |
| Type-4 multiplier is `max(1, value * integerMatchGroups)` for each symbol type | `Ticket__GetValue.asm.txt` at `0x2253abc..0x2253b04`, helper `0x3a95be0` | Corrects the earlier exponentiation assumption; repeated x3 groups yield 6, rather than 9 |
| Payout multiplier is progression * (perk multiplier - income reduction) * machine * challenge * Loan Shark | `Ticket__GetMult.asm.txt` at `0x22540b8..0x2254168` | Same ordering, single-precision multiplier arithmetic |
| Perk values multiply by count; descriptions containing `%` divide the configured value by 100 | `PerkData__GetValue.asm.txt` at `0x22110d0..0x2211110`, `%` literal | Imports all 35 available perk rows; applies available payout perks |
| Payout perks add before the loan subtraction | `PerkManager__GetTicketMult.asm.txt` | Clean Freak, Completionist, Smart Investment, Big Winner, Collector, Self Made Millionaire, Less is More, Ignorance is Bliss, Muscle Memory |
| Loan income reductions sum only matching income-reduction entries; severities 1/2/3 select low/medium/high | `LoanPanel__GetTicketMultReduction.asm.txt`, `LoanGroup__GetValue.asm.txt` | Imports five loan rules; other loan consequences remain separate |
| Machine tier zero returns 1; later tiers select previous tier's bonus, clamped to the last entry | `TheMachine__get_IncomeMult.asm.txt` | Imports all 26 tiers; no automatic feeding or tier advancement |
| Loan Shark uses at least 1, otherwise number of all active loans | `Ticket__GetLoanSharkMult.asm.txt` | Active-perk condition and all-loan count |
| Challenge income uses IncomeBoost, default 1; SpecialUpgrades adds Reset and Multiply | `ChallengeRules__get_IncomeMult.asm.txt`, `SpecialUpgrades__get_WinningsMult.asm.txt` | Imports nine challenge declarations; computes this income layer from saved challenge identity |
| Explicit challenge symbol overrides take precedence over type-2/type-3 jackpot modifiers | `ChallengeRules__GetSymbolValue.asm.txt` | Parses recovered SymbolValue, JackpotMult and SuperJackpotMult declarations |
| Loan ticket skips ticket multiplier | `Ticket__GetValue.asm.txt` at `0x2253b74..0x2253bb4`, resolved Loan literal | Loan value branch does not inherit winnings modifiers |

`PerkType` and `ChallengeRule` enum defaults are compressed signed integers in
metadata version 31. They are not safely inferred from field order. In
particular SelfMadeMillionaire is 7, Completionist 13, Collector 18, LoanShark 29,
and IncomeBoost 22.

The renderer now records automatic scratching and per-slot scratch fractions for
the available payout conditions. The renderer still uses fitted slot rectangles,
provisional coating shapes and a simplified global settlement threshold. These
fields do not establish exact per-slot reveal/claim behavior.

## Validation and remaining work

`Logs/modifier-validation.log` reports all three validation markers and Unity
exit code 0. Fixtures cover modifier ordering, manual/automatic outcomes,
jackpot/non-jackpot perks, distinct ticket counts, untouched-slot boundary,
negative income, super progression, repeated multiplier groups, challenge
overrides, tier limits, legacy saves and new modifier state persistence.

The updated WebGL export also succeeded with zero errors and Unity exit code 0
(`Logs/modifier-web-build.log`). Edge browser checks passed for buying Day Job,
blocking premature collection, restoring partial scratches, collecting the $2
tutorial payout, restoring wallet/completion after reload, and no JavaScript or
asset-request errors. Evidence: `../web-check-payout-modifiers/verification.json`.
`modifier-verification.json` records the source and exported artifact hashes.
The browser checks exercise the baseline loop; modifier-specific arithmetic is
covered by the Unity fixtures. APK and public deployment were not refreshed.

The following remain open:

- Player acquisition and claiming for perks, loans, machine and challenges.
- Challenge restrictions/forced perks, blocked perks, scratch-state overrides,
  slot value overrides and initialization of partially scratched slots.
- Perk enum entries absent from shipped PerkData (for example Stacker,
  BeginnersLuck and HandsOff) are not synthesized into purchasable perks.
- Collector's exclusion of tickets held by other desk gadgets needs runtime
  evidence; the current desk model has no equivalent held-ticket set.
- Exact custom ticket generation, all slot counts and reveal-aware payouts,
  super-jackpot spawning, endings and special claim flows.
- `generator-slot-count-audit.json` records 17 concrete count mismatches between
  the current generator and recovered prefabs. These include Apple Tree (7 vs 5),
  Quick Cash (6 vs 7), Slot Machine (7 vs 9), and Xmas Countdown (6 vs 24).
  Fixing these is required before whole-card payout parity can be claimed.
- Runtime comparison with the supplied APK, exact effects/UI/audio timing,
  latest Android export and public deployment.

The existence of all recovered catalog records does not mean all tickets or
systems are fully implemented. Historical validation reports apply to the exact
build and scope they describe.
