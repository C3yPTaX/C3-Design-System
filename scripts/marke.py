"""Formen der Marke im Stil Glas: Kachel, Buchstaben, Schriftzug und Produktzeichen.

Wird von build-assets.py, build-wallpapers.py und build-product-icon.py benutzt.
Alle Farben kommen aus tokens/tokens.json. Regeln stehen in guidelines/branding.md.

Benötigt Pillow und resvg-py (pip install pillow resvg-py).
"""

import io
import json
import xml.etree.ElementTree as ET
from pathlib import Path

import resvg_py
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
TOKENS = json.loads((ROOT / "tokens" / "tokens.json").read_text(encoding="utf-8"))["color"]

ICON_SIZES = [16, 20, 24, 32, 40, 48, 64, 128, 256]
SMALL_MAX = 32           # bis zu dieser Größe die einfache Kachel mit kräftigeren Formen
SMALL_SYMBOL_MAX = 24    # bis zu dieser Größe das vereinfachte Produktzeichen


def farbe(name: str) -> str:
    gruppe, key = name.split(".")
    wert = TOKENS[gruppe][key]["$value"]
    return farbe(wert[1:-1].removeprefix("color.")) if wert.startswith("{") else wert


CYAN, ICE, DEEP = farbe("accent.default"), farbe("brand.ice"), farbe("brand.deep")
TEXT = farbe("text.primary")
CANVAS = farbe("bg.canvas")

# Buchstaben, nachgezeichnet nach dem Original-Logo. Koordinaten 347..910 x 405..665
C = "M420,405 H645 L597,461 H445 L418,490 V585 L442,608 H628 L575,665 H415 L347,600 V482 Z"
D3 = ("M692,405 H865 L908,450 V478 L862,523 L910,575 V607 L858,665 H617 L672,608 H815 L843,583 "
      "L815,562 H725 L760,522 H800 L838,485 L815,461 H637 Z")

# Schriftzug als eigene Striche, keine Schriftart. Versalhöhe 80: Pfad, Breite, Schnitt
SCHRIFTZUG = [
    ("M90,7 H24 Q7,7 7,24 V56 Q7,73 24,73 H90", 84, "gross"),
    ("M5,7 H64 Q80,7 80,20 V27 Q80,40 64,40 H20 M64,40 Q80,40 80,53 V60 Q80,73 64,73 H5", 92, "cyan"),
    ("M0,12 L39,81 M80,12 L46,72 Q34,97 18,97 H8", 80, "klein"),
    ("M7,80 V7 H64 Q80,7 80,22 V35 Q80,50 64,50 H7", 88, "gross"),
    ("M0,7 H92 M46,7 V80", 92, "gross"),
    ("M10,29 H56 Q73,29 73,45 V80 M73,51 H23 Q7,51 7,62 Q7,73 23,73 H73", 81, "gross"),
    ("M-3,-8 L93,88 M93,-8 L-3,88", 90, "gross"),
]


def verlauf(id_: str, y1: float, y2: float, *stufen) -> str:
    stops = "".join(f'<stop offset="{o}" stop-color="{f}" stop-opacity="{a}"/>' for o, f, a in stufen)
    return f'<linearGradient id="{id_}" gradientUnits="userSpaceOnUse" x1="0" y1="{y1}" x2="0" y2="{y2}">{stops}</linearGradient>'


DEFS = "".join([
    verlauf("flaeche", 0, 128, (0, farbe("brand.tileTop"), 1), (.55, farbe("brand.tileMid"), 1), (1, farbe("bg.subtle"), 1)),
    verlauf("kante", 0, 128, (0, ICE, .75), (.45, ICE, .2), (1, CYAN, .75)),
    f'<radialGradient id="licht" gradientUnits="userSpaceOnUse" cx="64" cy="138" r="100"><stop offset="0" stop-color="{CYAN}" stop-opacity=".46"/>'
    f'<stop offset=".55" stop-color="{CYAN}" stop-opacity=".12"/><stop offset="1" stop-color="{CYAN}" stop-opacity="0"/></radialGradient>',
    verlauf("hell", 400, 670, (0, "#FFFFFF", 1), (1, farbe("brand.letter"), 1)),
    verlauf("cyan", 400, 670, (0, farbe("brand.markTop"), 1), (1, farbe("brand.markBottom"), 1)),
    verlauf("vorn", 0, 100, (0, farbe("brand.markTop"), 1), (1, farbe("brand.markBottom"), 1)),
    verlauf("wort", 0, 80, (0, farbe("brand.markTop"), 1), (1, CYAN, 1)),
    '<clipPath id="gross"><rect x="-20" y="0" width="200" height="80"/></clipPath>'
    '<clipPath id="klein"><rect x="-20" y="22" width="200" height="90"/></clipPath>',
    '<filter id="weich" x="-30%" y="-40%" width="160%" height="190%"><feGaussianBlur stdDeviation="13"/></filter>',
    f'<filter id="schatten" x="-30%" y="-30%" width="160%" height="170%"><feDropShadow dx="0" dy="3" stdDeviation="4" flood-color="{DEEP}" flood-opacity=".6"/></filter>',
    '<mask id="oben" maskUnits="userSpaceOnUse" x="300" y="380" width="660" height="320">'
    + "".join(f'<g fill="{f}" stroke="{f}" stroke-width="12" stroke-linejoin="round" transform="translate(0,{y})"><path d="{C}"/><path d="{D3}"/></g>'
              for f, y in (("#FFF", 0), ("#000", 5))) + "</mask>",
])


def dokument(inhalt: str, viewbox: str = "0 0 128 128") -> str:
    return f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{viewbox}"><defs>{DEFS}</defs>{inhalt}</svg>\n'


def render(svg: str, breite: int, hoehe: int = 0) -> Image.Image:
    png = resvg_py.svg_to_bytes(svg_string=svg, width=breite, height=hoehe or breite)
    return Image.open(io.BytesIO(bytes(png))).convert("RGBA")


def kachel(klein: bool = False, kante: float = 1.8) -> str:
    """Glaskachel auf 128 x 128 mit transparenten Ecken."""
    a = 3 if klein else 5
    k = 3.4 if klein else kante
    form = lambda x, r, rest: f'<rect x="{x}" y="{x}" width="{128 - 2 * x}" height="{128 - 2 * x}" rx="{r}" {rest}/>'
    return (form(a, 30, 'fill="url(#flaeche)"') + form(a, 30, 'fill="url(#licht)"')
            + form(a + k / 2, 30 - k / 2, f'fill="none" stroke="url(#kante)" stroke-width="{k}"'))


def grund() -> str:
    """Dieselbe Fläche ohne Ecken und Kante, für Profilbilder mit rundem Zuschnitt."""
    return "".join(f'<rect width="128" height="128" fill="url(#{f})"/>' for f in ("flaeche", "licht"))


def buchstaben(breite: float, klein: bool = False) -> str:
    """C3 mittig auf 128 x 128. Klein ohne Schatten und mit weiterer Lücke."""
    s = breite / 563
    dx = 7 if klein else 0
    strich = f'stroke-width="{6 if klein else 12}" stroke-linejoin="round"'
    teil = lambda d, f, x: f'<path d="{d}" fill="url(#{f})" stroke="url(#{f})" {strich} transform="translate({x},0)"/>'
    schatten = licht = ""
    if not klein:
        schatten = f'<g filter="url(#weich)" opacity=".6" transform="translate(0,14)" fill="{DEEP}"><path d="{C}"/><path d="{D3}"/></g>'
        licht = '<rect x="300" y="380" width="660" height="320" fill="#FFF" opacity=".55" mask="url(#oben)"/>'
    return (f'<g transform="translate({64 - 628.5 * s:.3f},{64 - 535 * s:.3f}) scale({s:.5f})">'
            f'{schatten}{teil(C, "hell", -dx)}{teil(D3, "cyan", dx)}{licht}</g>')


def zeichen_c3(groesse: int = 256) -> str:
    """Das Kompaktlogo in der passenden Fassung für eine Größe in Pixeln."""
    klein = groesse <= SMALL_MAX
    return kachel(klein, 1.8 if groesse >= 128 else 2.6) + buchstaben(106 if klein else 95, klein)


def schriftzug() -> tuple:
    """Der Schriftzug C3yPTaX und seine Breite. Höhe 80, das y reicht bis 104."""
    x, teile = 0, []
    for d, breite, art in SCHRIFTZUG:
        clip = "" if art == "cyan" else f' clip-path="url(#{art})"'
        strich = "url(#wort)" if art == "cyan" else TEXT
        teile.append(f'<g transform="translate({x},0)"><path d="{d}" fill="none" stroke="{strich}" '
                     f'stroke-width="14.5" stroke-linejoin="round"{clip}/></g>')
        x += breite + 20
    return "".join(teile), x - 20


# Produktzeichen ---------------------------------------------------------------
SVG = "{http://www.w3.org/2000/svg}"
KLASSEN = {"vorn", "hinten", "loch", "status", "linie-vorn", "linie-hinten", "linie-loch"}


def lies_zeichen(pfad: Path) -> tuple:
    """Liest ein Produktzeichen und gibt die Fassungen für große und kleine Icons zurück.

    Ein Zeichen ohne Klassen, wie bis Version 2, gilt vollständig als Vordergrund.
    """
    ET.register_namespace("", SVG[1:-1])
    wurzel = ET.parse(pfad).getroot()
    if " ".join(wurzel.get("viewBox", "").split()) != "0 0 100 100":
        raise SystemExit(f'{pfad.name}: viewBox muss "0 0 100 100" sein.')
    gruppen = {}
    for g in wurzel.findall(f"{SVG}g"):
        if g.get("id") in ("gross", "klein"):
            gruppen[g.get("id")] = g
            wurzel.remove(g)
    gross = gruppen.get("gross", wurzel)
    formen = [e for t in (gross, gruppen.get("klein", [])) for e in t if isinstance(e.tag, str)]
    if not formen:
        raise SystemExit(f"{pfad.name}: keine Formen gefunden.")
    for e in formen:
        klasse = e.get("class")
        if klasse is None:
            e.set("class", "vorn")
        elif klasse not in KLASSEN:
            raise SystemExit(f"{pfad.name}: Klasse {klasse} gibt es nicht. Erlaubt: {', '.join(sorted(KLASSEN))}")
    text = lambda g: "".join(ET.tostring(e, encoding="unicode") for e in g if isinstance(e.tag, str))
    return text(gross), text(gruppen["klein"]) if "klein" in gruppen else text(gross)


def produktzeichen(formen: str, klein: bool, anteil: float) -> str:
    """Setzt ein Zeichen mittig auf 128 x 128. Farben und Strichstärken kommen von hier."""
    w = 11 if klein else 7.5
    dunkel = farbe("brand.tileMid")
    stil = (f".vorn{{fill:url(#vorn);stroke:{dunkel};stroke-width:{0 if klein else 9};paint-order:stroke}}"
            f".hinten{{fill:{dunkel};stroke:{TEXT};stroke-width:{w};stroke-linejoin:round}}.loch{{fill:{farbe('bg.subtle')}}}"
            f".status{{fill:{farbe('status.success')}}}"
            f".linie-vorn,.linie-hinten,.linie-loch{{fill:none;stroke:{TEXT};stroke-width:{w};stroke-linecap:round;stroke-linejoin:round}}"
            f".linie-vorn{{stroke:{CYAN}}}.linie-loch{{stroke:{farbe('bg.subtle')};stroke-width:7}}")
    m = 128 * anteil
    return (f'<svg x="{64 - m / 2}" y="{64 - m / 2}" width="{m}" height="{m}" viewBox="0 0 100 100" overflow="visible">'
            f"<style>{stil}</style>{formen}</svg>")


def produkt_icon(pfad: Path, groesse: int) -> Image.Image:
    """Programmicon eines Produkts mit transparentem Hintergrund."""
    gross, klein = lies_zeichen(pfad)
    einfach = groesse <= SMALL_MAX
    zeichen = produktzeichen(klein if groesse <= SMALL_SYMBOL_MAX else gross, einfach, .72 if einfach else .62)
    return render(dokument(kachel(einfach, 1.8 if groesse >= 128 else 2.6) + zeichen), groesse)


def produkt_profil(pfad: Path, groesse: int) -> Image.Image:
    """Quadratisches Profilbild eines Produkts. Das Zeichen bleibt auch im runden Zuschnitt ganz."""
    zeichen = produktzeichen(lies_zeichen(pfad)[0], False, .68)
    return render(dokument(f'{grund()}<g filter="url(#schatten)">{zeichen}</g>'), groesse).convert("RGB")


def speichere_ico(bilder: dict, ziel: Path) -> None:
    bilder[256].save(ziel, format="ICO", sizes=[(s, s) for s in ICON_SIZES],
                     append_images=[bilder[s] for s in ICON_SIZES[:-1]])
