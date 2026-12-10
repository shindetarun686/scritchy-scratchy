"""Summarize pending repository files before publishing."""
from pathlib import Path
import subprocess

root = Path(__file__).resolve().parents[1]
paths = subprocess.check_output(
    ["git", "ls-files", "-m", "-o", "--exclude-standard", "-z"], cwd=root
).decode("utf-8", "surrogateescape").split("\0")
files = []
for item in paths:
    if not item:
        continue
    path = root / item
    if path.is_file():
        files.append((path.stat().st_size, item))
    elif path.is_dir():
        for child in path.rglob("*"):
            if child.is_file():
                files.append((child.stat().st_size, child.relative_to(root).as_posix()))
print("Pending files:", len(files), "total MiB:", round(sum(size for size, _ in files) / 1048576, 1))
for size, name in sorted(files, reverse=True)[:35]:
    print(f"{size / 1048576:7.1f} MiB {name}")
print("Suspicious names:")
for _, name in files:
    if any(word in name.lower() for word in ("token", "secret", "credential", ".env", ".pem", ".key")):
        print(name)
