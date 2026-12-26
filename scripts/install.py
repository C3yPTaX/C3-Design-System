"""Kopiert das Design-System in ein Projekt und hält es dort aktuell.

    python scripts/install.py <ordner> --fuer powershell   Windows-Programm in PowerShell
    python scripts/install.py <ordner> --fuer csharp       Windows-Programm in C#
    python scripts/install.py <ordner> --fuer web          Browser oder WebView
    python scripts/install.py <ordner>                     aktualisieren, die Art steht in HERKUNFT.txt
    python scripts/install.py <ordner> --pruefen           nur melden, was veraltet oder geändert ist

    --start       legt zusätzlich ein lauffähiges Grundgerüst neben den Ordner
    --ersetzen    überschreibt auch Dateien, die im Projekt von Hand geändert wurden

Anleitung: guidelines/adoption.md. Keine Abhängigkeiten außer Python 3.9 oder neuer.
"""

import argparse
import hashlib
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
FILES = {
    "powershell": ["tokens/c3-theme.ps1", "ui/c3-winforms.ps1", "ui/c3-winforms.cs"],
    "csharp": ["tokens/c3-theme.cs", "ui/c3-winforms.cs"],
    "web": ["tokens/c3.css", "ui/c3-ui.css", "ui/c3-ui.js"],
}
START = {
    "powershell": {"programm.ps1": "programm.ps1"},
    "csharp": {"Program.cs": "Program.cs", "programm.csproj": "programm.csproj"},
    "web": {"index.html": "index.html", "app.js": "app.js"},
}
INFO = "HERKUNFT.txt"


def digest(path):
    # Zeilenenden egal, Git wandelt sie je nach Einstellung um
    return hashlib.sha256(path.read_bytes().replace(b"\r\n", b"\n")).hexdigest()


def commit():
    r = subprocess.run(["git", "rev-parse", "--short", "HEAD"], cwd=ROOT, capture_output=True, text=True)
    return r.stdout.strip() if r.returncode == 0 else "unbekannt"


def read_info(target):
    info = {"files": {}}
    f = target / INFO
    if f.exists():
        for line in f.read_text(encoding="utf-8").splitlines():
            key, _, value = line.partition(": ")
            if key in ("Art", "Version"):
                info[key] = value.strip()
            elif "  " in line and len(line.split("  ")[0]) == 64:
                h, name = line.split("  ", 1)
                info["files"][name] = h
    return info


def main():
    ap = argparse.ArgumentParser(description="Design-System in ein Projekt kopieren oder aktualisieren")
    ap.add_argument("ordner", type=Path)
    ap.add_argument("--fuer", choices=FILES)
    ap.add_argument("--start", action="store_true")
    ap.add_argument("--pruefen", action="store_true")
    ap.add_argument("--ersetzen", action="store_true")
    a = ap.parse_args()

    target = a.ordner.resolve()
    if target == ROOT or ROOT in target.parents:
        sys.exit("Das Ziel liegt im Design-System selbst. Bitte einen Ordner im Projekt angeben.")
    info = read_info(target)
    kind = a.fuer or info.get("Art")
    if kind not in FILES:
        sys.exit("Bitte die Art angeben: --fuer " + ", ".join(FILES))
    version = (ROOT / "VERSION").read_text(encoding="utf-8").strip()

    changed, stale = [], []
    for src in FILES[kind]:
        name = Path(src).name
        here = target / name
        if not here.exists():
            stale.append(f"{name} fehlt")
            continue
        now = digest(here)
        if now == digest(ROOT / src):
            continue
        # Ohne bekannte Herkunft lässt sich eine Änderung nicht ausschließen
        (stale if now == info["files"].get(name) else changed).append(name)

    if a.pruefen:
        for x in stale:
            print("Veraltet: " + x)
        for x in changed:
            print("Von Hand geändert: " + x)
        if stale or changed:
            sys.exit(1)
        print(f"Alles aktuell, Version {version}.")
        return

    if changed and not a.ersetzen:
        sys.exit("Von Hand geändert: " + ", ".join(changed) + "\nÄnderungen gehören ins Design-System. Zum Überschreiben --ersetzen angeben.")

    target.mkdir(parents=True, exist_ok=True)
    lines = [
        "C3yPTaX Design System, unverändert kopiert. Nicht hier bearbeiten.",
        "Quelle: github.com/C3yPTaX/C3-Design-System",
        "Regeln: AGENTS.md im Design-System. Erneuern: python scripts/install.py <dieser Ordner>",
        f"Art: {kind}",
        f"Version: {version}",
        f"Commit: {commit()}",
        "",
    ]
    for src in FILES[kind]:
        name = Path(src).name
        (target / name).write_bytes((ROOT / src).read_bytes())
        lines.append(f"{digest(target / name)}  {name}")
    (target / INFO).write_text("\n".join(lines) + "\n", encoding="utf-8", newline="\n")
    print(f"{len(FILES[kind])} Dateien in Version {version} nach {target} kopiert.")

    if a.start:
        for src, name in START[kind].items():
            out = target.parent / name
            if out.exists():
                print(f"{out.name} gibt es schon, nicht verändert.")
                continue
            data = (ROOT / "examples" / "start" / src).read_bytes()
            for sep in (b"\\", b"/"):
                data = data.replace(b"c3" + sep + b"c3", target.name.encode("utf-8") + sep + b"c3")
            out.write_bytes(data)
            print(f"Grundgerüst: {out}")


if __name__ == "__main__":
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8")
        sys.stderr.reconfigure(encoding="utf-8")
    main()
