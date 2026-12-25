"""Checks the translations in src/YesYourGraceAccess/Lang against en.txt: no unknown keys, no missing keys,
and the same {0} {1} placeholders. Exit 1 on an error (unknown key or placeholder mismatch); missing keys only warn,
because the mod then speaks the English message."""
import re
import sys
from pathlib import Path

lang_dir = Path(sys.argv[1] if len(sys.argv) > 1 else "src/YesYourGraceAccess/Lang")


def read(p):
    table = {}
    for n, line in enumerate(p.read_text(encoding="utf-8").splitlines(), 1):
        if not line or line.startswith("#"):
            continue
        if "=" not in line:
            print(f"{p.name}:{n}: no '='")
            continue
        k, v = line.split("=", 1)
        table[k.strip()] = v.strip()
    return table


en = read(lang_dir / "en.txt")
ok = True
for p in sorted(lang_dir.glob("*.txt")):
    if p.name == "en.txt":
        continue
    t = read(p)
    unknown = [k for k in t if k not in en]
    missing = [k for k in en if k not in t]
    bad = [k for k in t if k in en and sorted(set(re.findall(r"\{\d\}", t[k]))) != sorted(set(re.findall(r"\{\d\}", en[k])))]
    print(f"{p.name}: {len(t)} of {len(en)} messages")
    for k in unknown:
        print(f"  ERROR unknown key {k}")
    for k in bad:
        print(f"  ERROR placeholders differ in {k}")
    for k in missing:
        print(f"  missing {k} (English is used)")
    ok = ok and not unknown and not bad
sys.exit(0 if ok else 1)
