"""Fails unless the package holds the plugin DLL and every native DLL is 32-bit (PE machine 0x14c)."""
import struct
import sys
from pathlib import Path

root = Path(sys.argv[1])
plugin = root / "BepInEx" / "plugins" / "YesYourGraceAccess.dll"
ok = True
if not plugin.is_file():
    print(f"MISSING: {plugin}")
    ok = False
natives = [p for p in root.glob("*.dll")]
if not natives:
    print("MISSING: no speech DLLs at the package root")
    ok = False
for p in natives:
    data = p.read_bytes()
    pe = struct.unpack_from("<I", data, 0x3C)[0]
    if data[pe:pe + 4] != b"PE\0\0":
        print(f"BAD: {p.name} is not a PE file")
        ok = False
        continue
    machine = struct.unpack_from("<H", data, pe + 4)[0]
    print(f"{p.name}: machine 0x{machine:x}")
    if machine != 0x14C:
        print(f"BAD: {p.name} is not 32-bit (x86)")
        ok = False
sys.exit(0 if ok else 1)
