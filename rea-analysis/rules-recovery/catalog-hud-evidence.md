# Catalogue and desk HUD evidence (10 December 2026)

The supplied APK's serialized `TicketData` has Catalogue #1 in this order: Two Win, Mini Scratch, Apple Tree, Quick Cash, Lucky Cat, Final Chance. `TicketData` keeps the same ordering within each later catalogue. The prior web shop alphabetized ticket names, which disagreed with that source order.

The supplied gameplay recording's captured frame `rea-analysis/video-reference-2026-12-09/frame-0006-000.jpg` shows the ticket column's blue "Scritchy Scratchy Catalogue #1" header, then Two Win, Mini Scratch, and anonymous locked entries. It also shows a progress strip below the wallet reading `691 / 1000`. `ProgressionGoalData` associates ticket unlocks with earnings goals: Two Win follows the $10 goal, Mini Scratch the $100 goal, and Apple Tree the $2,000 goal.

The reconstruction now lists purchasable tickets in recovered catalogue order, draws unrevealed entries as anonymous locked cards, and displays the current earnings goal in the desk HUD. The observed video is from a progressed save, so its exact unlocked list, levels, and coin count are evidence for that save only. The lock icon and card rendering are approximations pending a matching UI sprite/prefab extraction. The right-side upgrade panel, trash can, reward claim timing, and other game systems still require separate parity work.
