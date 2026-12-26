"""Erzeugt das Programmicon eines Produkts aus seinem Produktzeichen.

    python scripts/build-product-icon.py <zeichen.svg> <zielordner> [--name NAME] [--profil]

Das Zeichen ist eine SVG-Datei mit viewBox "0 0 100 100". Aufbau und Regeln
stehen in guidelines/branding.md, Abschnitt Produkt-Icons.

Ausgabe im Zielordner:
    NAME.ico                 alle Größen in einer Datei
    NAME-icon-<größe>.png    jede Größe einzeln
    NAME-profil-1024.png     mit --profil: quadratisches Bild für Discord und andere Konten

Benötigt Pillow und resvg-py (pip install pillow resvg-py).
"""

import argparse
from pathlib import Path

import marke


def main() -> None:
    parser = argparse.ArgumentParser(description="Programmicon eines Produkts erzeugen.")
    parser.add_argument("zeichen", type=Path, help="SVG-Datei mit dem Produktzeichen")
    parser.add_argument("zielordner", type=Path, help="Ordner für ICO und PNG")
    parser.add_argument("--name", help="Dateiname ohne Endung, Standard ist der Name der Zeichen-Datei")
    parser.add_argument("--profil", action="store_true", help="zusätzlich ein Profilbild erzeugen")
    args = parser.parse_args()

    name = args.name or args.zeichen.stem
    args.zielordner.mkdir(parents=True, exist_ok=True)
    icons = {s: marke.produkt_icon(args.zeichen, s) for s in marke.ICON_SIZES}
    for s, im in icons.items():
        im.save(args.zielordner / f"{name}-icon-{s}.png", optimize=True)
    marke.speichere_ico(icons, args.zielordner / f"{name}.ico")
    if args.profil:
        marke.produkt_profil(args.zeichen, 1024).save(args.zielordner / f"{name}-profil-1024.png", optimize=True)
    print(f"Icon erzeugt: {args.zielordner / (name + '.ico')}")


if __name__ == "__main__":
    main()
