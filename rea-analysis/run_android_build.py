"""Start the Unity Android APK build without opening an editor window."""
import json
import os
import subprocess
from pathlib import Path

root = Path(__file__).resolve().parents[1]
editor = Path(r"C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Unity.exe")
project = root / "ScritchyScratchyRebuild2"
log = root / "rea-analysis" / "Logs" / "scratch-desk-android-build.log"
if not editor.is_file() or not project.is_dir():
    raise SystemExit("Unity editor or project is missing")
env = os.environ.copy()
env.update(DOTNET_PROCESSOR_COUNT="2", DOTNET_EnableDiagnostics="0", EMCC_CORES="2")
args = [str(editor), "-batchmode", "-nographics", "-quit", "-projectPath", str(project),
        "-buildTarget", "Android", "-executeMethod", "ReconstructionBuild.Android",
        "-job-worker-count", "2", "-logFile", str(log)]
process = subprocess.Popen(args, env=env, stdin=subprocess.DEVNULL,
                           stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL,
                           creationflags=subprocess.CREATE_NO_WINDOW)
state = {"pid": process.pid, "log": str(log), "project": str(project)}
(root / "rea-analysis" / "Logs" / "scratch-desk-android-process.json").write_text(json.dumps(state, indent=2), encoding="utf-8")
print(json.dumps(state))
