"""Record the verified Android build without rewriting older mixed-encoding notes."""
from pathlib import Path

root = Path(__file__).resolve().parents[1]
status = root / "rea-analysis" / "CURRENT_STATUS.txt"
plan = root / "rea-analysis" / "BUILD_PLAN.md"
old_link = b"https://preview-dun-rho.vercel.app/downloads/ScratchDeskDemo.apk"
download_link = b"https://raw.githubusercontent.com/shindetarun686/scritchy-scratchy/refs/heads/main/preview/downloads/ScratchDeskDemo.apk"
heading = b"ANDROID AND HOSTED DOWNLOAD - 10 December 2026\r\n"
note = (
    heading
    + b"Unity built Builds/ScratchDeskDemo.apk with zero errors. Android package:\r\n"
    + b"local.reconstruction.scratchdeskdemo; app label: Scratch Desk Demo;\r\n"
    + b"minimum Android API 26; native ABI: armeabi-v7a. APK signature and zip\r\n"
    + b"alignment verified. No device was attached for a launch test. The hosted APK\r\n"
    + b"returns HTTP 200 at " + download_link + b".\r\n"
    + b"This remains a partial reconstruction; exact original runtime parity is open.\r\n\r\n"
)
original = status.read_bytes()
if not original.startswith(heading):
    status.write_bytes(note + original)
elif old_link in original:
    status.write_bytes(original.replace(old_link, download_link))

plan_heading = b"## Android package and hosted download - 10 December 2026\r\n"
plan_note = (
    b"\r\n" + plan_heading + b"\r\n"
    + b"Unity built `Builds/ScratchDeskDemo.apk` successfully (zero errors), with app label\r\n"
    + b"`Scratch Desk Demo` and package `local.reconstruction.scratchdeskdemo`. The APK\r\n"
    + b"has a valid v2 signature and zip alignment; it targets Android API 26+ and\r\n"
    + b"contains only the `armeabi-v7a` native ABI. No device launch was available\r\n"
    + b"for this build. The public download is\r\n"
    + download_link + b" (HTTP 200,\r\n"
    + b"35,159,869 bytes). Full original gameplay parity remains unfinished.\r\n"
)
original = plan.read_bytes()
if plan_heading not in original:
    plan.write_bytes(original + plan_note)
elif old_link in original:
    plan.write_bytes(original.replace(old_link, download_link))
