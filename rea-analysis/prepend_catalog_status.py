"""Prepend the 10 December catalogue milestone, preserving legacy byte encodings."""
from pathlib import Path

root = Path(__file__).resolve().parent
lead = "REA CATALOGUE AND HUD PASS - 10 December 2026\r\n"
plans = {
    "BUILD_PLAN.md": (
        "The refreshed web demo is live at http://127.0.0.1:8765/. Catalogue cards\r\n"
        "follow the supplied APK's TicketData order. The first catalogue begins Two\r\n"
        "Win, Mini Scratch, Apple Tree; unrevealed tickets display anonymous locked\r\n"
        "cards. The desk now shows the current earnings goal beneath the wallet.\r\n"
        "Unity recovered-rule validation passed; WebGL exported with zero errors.\r\n"
        "Edge verified purchase, partial-save reload pixels, cleaning, one-time\r\n"
        "payout, and saved wallet/completion. Evidence: rules-recovery/\r\n"
        "catalog-hud-evidence.md, Logs/catalog-hud-web-build.log, and web-check-\r\n"
        "catalog-hud/verification.json. The right upgrade panel, trash can, exact\r\n"
        "locked-card art and several gameplay systems still need parity work.\r\n"
    ),
    "CURRENT_STATUS.txt": (
        "The refreshed web demo is live at http://127.0.0.1:8765/. Ticket cards\r\n"
        "now follow the supplied APK's catalogue order and hide unrevealed names.\r\n"
        "The desk earnings goal updates after payout. Unity rule validation and\r\n"
        "WebGL export passed with zero build errors. Edge passed purchase, partial\r\n"
        "save/reload pixels, cleaning, one-time payout, and wallet persistence.\r\n"
        "See rules-recovery/catalog-hud-evidence.md, Logs/catalog-hud-web-build.log,\r\n"
        "and web-check-catalog-hud/verification.json. Right-side upgrades, trash\r\n"
        "can, exact locked art and full APK behavior parity remain open.\r\n"
    ),
}
for name, body in plans.items():
    path = root / name
    old = path.read_bytes()
    if lead.encode("ascii") in old[:100]:
        continue
    path.write_bytes((lead + "\r\n" + body + "\r\n").encode("ascii") + old)
    print("UPDATED", path)
