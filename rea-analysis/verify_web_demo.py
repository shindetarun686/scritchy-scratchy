"""Run the current exported-game verification workflow."""
from pathlib import Path
import runpy
runpy.run_path(str(Path(__file__).with_name("verify_dayjob_web.py")),run_name="__main__")
