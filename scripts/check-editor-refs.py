#!/usr/bin/env python3
"""Fails when runtime code references UnityEditor outside #if UNITY_EDITOR guards.

The editor compiles such code fine; only player builds break, so this must run
without a Unity license to be useful as a CI gate.
"""
import re
import sys
from pathlib import Path

RUNTIME_ROOT = Path("Assets/Scripts")
GUARD_OPEN = re.compile(r"^\s*#if\s+UNITY_EDITOR\b")
COND_OPEN = re.compile(r"^\s*#if\b")
COND_CLOSE = re.compile(r"^\s*#endif\b")
USAGE = re.compile(r"\bUnityEditor\b")

failures = []
for path in sorted(RUNTIME_ROOT.rglob("*.cs")):
    if "/Editor/" in path.as_posix():
        continue
    guard_depth = 0
    cond_depth = 0
    for lineno, line in enumerate(path.read_text(encoding="utf-8").splitlines(), 1):
        if COND_OPEN.match(line):
            cond_depth += 1
            if GUARD_OPEN.match(line):
                guard_depth = cond_depth
        elif COND_CLOSE.match(line):
            if guard_depth == cond_depth:
                guard_depth = 0
            cond_depth = max(0, cond_depth - 1)
        elif USAGE.search(line) and guard_depth == 0:
            failures.append(f"{path}:{lineno}: unguarded UnityEditor reference")

if failures:
    print("\n".join(failures))
    print(f"\n{len(failures)} unguarded UnityEditor reference(s) in runtime code", file=sys.stderr)
    sys.exit(1)
print("editor-refs check passed")
