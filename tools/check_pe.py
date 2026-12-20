"""Package checks. Default: the "game" folder holds the plugin DLL and 32-bit (PE machine 0x14c) speech DLLs.
With --bepinex: the "bepinex" folder holds BepInEx 5 (core\\BepInEx.dll) and a 32-bit winhttp.dll."""
import struct
import sys
from pathlib import Path

root = Path(sys.argv[1])
bepinex = "--bepinex" in sys.argv[2:]
ok = True


def need(p):
    global ok
    if not p.is_file():
        print(f"MISSING: {p}")
        ok = False


if bepinex:
    need(root / "BepInEx" / "core" / "BepInEx.dll")
    need(root / "BepInEx" / "core" / "BepInEx.Preloader.dll")
    need(root / "doorstop_config.ini")
    need(root / "winhttp.dll")
else:
    need(root / "BepInEx" / "plugins" / "YesYourGraceAccess.dll")

natives = [p for p in root.glob("*.dll")]
if not natives:
    print("MISSING: no native DLLs at the folder root")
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
