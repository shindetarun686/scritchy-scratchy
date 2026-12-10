"""Print bounded tails of Unity build diagnostics on Windows."""
import sys
from pathlib import Path

for name in sys.argv[1:]:
    path = Path(name)
    print(f"FILE {path} {path.stat().st_size} bytes")
    lines = path.read_text(encoding="utf-8", errors="replace").splitlines()
    for line in lines[-18:]:
        print(line[:500])
