"""Erzeugt die Wallpaper in Full HD, WQHD und 4K, jeweils mit und ohne Schriftzug.

    python scripts/build-wallpapers.py

Aufbau: Kompaktlogo mittig auf dunklem Grund mit schwachem Lichthof und ruhigen
Höhenlinien. Alles ist Vektor und wird in jeder Auflösung neu gezeichnet.
Benötigt Pillow und resvg-py (pip install pillow resvg-py).
"""

import math
import random

from PIL import Image, ImageChops

import marke
from marke import CANVAS, CYAN, ROOT, dokument, render

OUT = ROOT / "assets" / "wallpaper"
SIZES = [(3840, 2160), (2560, 1440), (1920, 1080)]

# Alle Maße gelten für 1920 x 1080
B, H = 1920, 1080
LOGO = 250               # Kantenlänge des Kompaktlogos
MITTE, MITTE_WORT = 528, 490
WORT_Y, WORT_SCALE = 676, .46
LINIEN = 17              # Anzahl der Höhen, jede fünfte in Cyan
SAAT_LINIEN, SAAT_KORN = 31, 3   # nicht ändern, sonst ändern sich alle Bilder


def hoehenlinien() -> str:
    """Höhenlinien einer weichen Zufallslandschaft (Marching Squares), als Vektorpfade."""
    z = random.Random(SAAT_LINIEN)
    huegel = [(z.uniform(-.1, 1.1) * B / H, z.uniform(-.1, 1.1), z.uniform(.15, .34),
               z.choice((-1, 1)) * z.uniform(.6, 1)) for _ in range(15)]
    nx, ny = 256, 144
    dx, dy = B / H / nx, 1 / ny
    gitter = [[sum(a * math.exp(-((i * dx - p) ** 2 + (j * dy - q) ** 2) / (2 * r * r)) for p, q, r, a in huegel)
               for i in range(nx + 1)] for j in range(ny + 1)]
    tief, hoch = min(map(min, gitter)), max(map(max, gitter))
    return "".join(linie(gitter, tief + (hoch - tief) * k / (LINIEN + 1), dx, dy, k % 5 == 0) for k in range(1, LINIEN + 1))


def linie(gitter, v, dx, dy, betont) -> str:
    def punkt(a, b):
        (i1, j1), (i2, j2) = sorted((a, b))
        g1, g2 = gitter[j1][i1], gitter[j2][i2]
        t = (v - g1) / (g2 - g1)
        return round((i1 + (i2 - i1) * t) * dx * H, 2), round((j1 + (j2 - j1) * t) * dy * H, 2)

    stuecke = []
    for j in range(len(gitter) - 1):
        for i in range(len(gitter[0]) - 1):
            ecken = [(i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)]
            schnitt = [punkt(a, b) for a, b in zip(ecken, ecken[1:] + ecken[:1])
                       if (gitter[a[1]][a[0]] > v) != (gitter[b[1]][b[0]] > v)]
            stuecke += zip(schnitt[::2], schnitt[1::2])

    nachbarn = {}
    for n, (a, b) in enumerate(stuecke):
        nachbarn.setdefault(a, []).append(n)
        nachbarn.setdefault(b, []).append(n)
    offen = set(range(len(stuecke)))

    def verfolge(p):
        weg = [p]
        while (n := next((n for n in nachbarn[p] if n in offen), None)) is not None:
            offen.discard(n)
            a, b = stuecke[n]
            p = b if a == p else a
            weg.append(p)
        return weg

    # Offene Linien beginnen am Rand, danach folgen die geschlossenen
    d = ""
    for start in [p for p, n in nachbarn.items() if len(n) == 1] + [a for a, _ in stuecke]:
        weg = verfolge(start)
        if len(weg) > 2:
            d += "M" + " L".join(f"{x},{y}" for x, y in weg)
    f, a, w = (CYAN, .30, 1.6) if betont else (marke.farbe("text.secondary"), .11, 1.1)
    return f'<path d="{d}" fill="none" stroke="{f}" stroke-opacity="{a}" stroke-width="{w}" stroke-linejoin="round"/>'


def bild(linien: str, mit_wort: bool) -> str:
    cy = MITTE_WORT if mit_wort else MITTE
    svg = f'''<defs><radialGradient id="hof" cx=".5" cy=".48" r=".62"><stop offset="0" stop-color="{CYAN}" stop-opacity=".10"/><stop offset="1" stop-color="{CYAN}" stop-opacity="0"/></radialGradient>
<radialGradient id="ruhe" gradientUnits="userSpaceOnUse" cx="{B / 2}" cy="545" r="520"><stop offset=".45" stop-color="#000"/><stop offset="1" stop-color="#FFF"/></radialGradient>
<mask id="mitte" maskUnits="userSpaceOnUse" x="0" y="0" width="{B}" height="{H}"><rect width="{B}" height="{H}" fill="url(#ruhe)"/></mask></defs>
<rect width="{B}" height="{H}" fill="{CANVAS}"/><rect width="{B}" height="{H}" fill="url(#hof)"/><g mask="url(#mitte)">{linien}</g>
<svg x="{(B - LOGO) / 2}" y="{cy - LOGO / 2}" width="{LOGO}" height="{LOGO}" viewBox="0 0 128 128">{marke.zeichen_c3()}</svg>'''
    if mit_wort:
        wort, breite = marke.schriftzug()
        svg += f'<g transform="translate({(B - breite * WORT_SCALE) / 2},{WORT_Y}) scale({WORT_SCALE})">{wort}</g>'
    return dokument(svg, f"0 0 {B} {H}")


def korn(w: int, h: int) -> Image.Image:
    """Feines Rauschen um 128, damit der dunkle Verlauf in 8 Bit keine Ringe bildet."""
    z = random.Random(SAAT_KORN)
    roh = [Image.frombytes("L", (w, h), z.randbytes(w * h)) for _ in range(2)]
    grau = ImageChops.add(*(r.point([v * 6 // 256 for v in range(256)]) for r in roh)).point(lambda v: v + 123)
    return Image.merge("RGB", [grau] * 3)


def main() -> None:
    OUT.mkdir(exist_ok=True)
    linien = hoehenlinien()
    svg = {"": bild(linien, False), "-wordmark": bild(linien, True)}
    for w, h in SIZES:
        rauschen = korn(w, h)
        for tag, text in svg.items():
            fertig = ImageChops.add(render(text, w, h).convert("RGB"), rauschen, 1, -128)
            fertig.save(OUT / f"c3yptax-wallpaper{tag}-{w}x{h}.png", optimize=True)
    print("Wallpaper erzeugt.")


if __name__ == "__main__":
    main()
