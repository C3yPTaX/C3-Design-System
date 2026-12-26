"""Erzeugt Logo, Kompaktlogo, Schriftzug, Marken-Icon und Profilbild.

    python scripts/build-assets.py

Die Formen stehen in scripts/marke.py, die Farben in tokens/tokens.json.
Benötigt Pillow und resvg-py (pip install pillow resvg-py).
"""

import marke
from marke import ROOT, dokument, render

OUT = ROOT / "assets"


def hauptlogo() -> str:
    """Kompaktlogo über dem Schriftzug, quadratisch auf dunklem Grund."""
    wort, breite = marke.schriftzug()
    s = 88 / breite
    return dokument(f'<rect width="128" height="128" fill="{marke.CANVAS}"/>'
                    f'<svg x="29" y="14" width="70" height="70" viewBox="0 0 128 128">{marke.zeichen_c3()}</svg>'
                    f'<g transform="translate({64 - breite * s / 2:.3f},97) scale({s:.5f})">{wort}</g>')


def main() -> None:
    for ordner in ("logo", "mark", "icon", "profile"):
        (OUT / ordner).mkdir(exist_ok=True)
    wort, breite = marke.schriftzug()
    svg = {
        "logo/c3yptax-logo": hauptlogo(),
        "logo/c3yptax-wordmark": dokument(wort, f"-4 -4 {breite + 8} 112"),
        "mark/c3yptax-mark": dokument(marke.zeichen_c3()),
    }
    for name, text in svg.items():
        (OUT / f"{name}.svg").write_text(text, encoding="utf-8", newline="\n")

    for s in (256, 512, 1024):
        render(svg["logo/c3yptax-logo"], s).convert("RGB").save(OUT / "logo" / f"c3yptax-logo-{s}.png", optimize=True)
        render(dokument(marke.grund() + marke.buchstaben(92)), s).convert("RGB").save(
            OUT / "profile" / f"c3yptax-avatar-{s}.jpg", quality=94, subsampling=0, optimize=True)
    for s in (128, 256, 512, 1024):
        render(svg["mark/c3yptax-mark"], s).save(OUT / "mark" / f"c3yptax-mark-{s}.png", optimize=True)

    icons = {s: render(dokument(marke.zeichen_c3(s)), s) for s in marke.ICON_SIZES}
    for s, im in icons.items():
        im.save(OUT / "icon" / f"c3yptax-icon-{s}.png", optimize=True)
    marke.speichere_ico(icons, OUT / "icon" / "c3yptax.ico")
    print("Logo, Icon und Profilbild erzeugt.")


if __name__ == "__main__":
    main()
