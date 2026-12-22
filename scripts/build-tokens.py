"""Erzeugt plattformspezifische Token-Dateien aus tokens/tokens.json.

    python scripts/build-tokens.py          schreibt die Dateien
    python scripts/build-tokens.py --check  prüft nur, ob sie aktuell sind

Ausgaben:
    tokens/c3.css                CSS Custom Properties, Profil Web. Desktop über data-c3-profile="desktop"
    tokens/c3-theme.ps1          Hashtable $C3 für PowerShell und WinForms, Profil Desktop
    tokens/c3-theme.cs           C3Theme.Create() für C#, dieselben Schlüssel wie $C3
    tokens/tokens-desktop.json   Alle Tokens im Profil Desktop, gleicher Aufbau wie tokens.json

Keine Abhängigkeiten außer Python 3.9 oder neuer.
"""

import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / "tokens" / "tokens.json"
OUT_CSS = ROOT / "tokens" / "c3.css"
OUT_PS1 = ROOT / "tokens" / "c3-theme.ps1"
OUT_CS = ROOT / "tokens" / "c3-theme.cs"
OUT_DESKTOP = ROOT / "tokens" / "tokens-desktop.json"

VERSION = (ROOT / "VERSION").read_text(encoding="utf-8").strip()
HEADER = f"Version {VERSION}. Generiert aus tokens/tokens.json mit scripts/build-tokens.py. Nicht von Hand bearbeiten."

# WinForms kennt keine Fallback-Listen. Diese Schriften sind auf jedem Windows vorhanden.
WINFORMS_FONTS = {"ui": "Segoe UI", "mono": "Consolas"}


# Deckender Ersatz für Glas, wenn Transparenz abgeschaltet oder nicht verfügbar ist
GLASS_SOLID = {"panel": "surface.card", "float": "surface.popover", "field": "surface.input",
               "control": "surface.control", "active": "accent.subtle",
               "line": "border.subtle", "edge": "border.subtle", "edgeLow": "border.subtle"}
DESKTOP_SEL = '[data-c3-profile="desktop"]'


def merge(base, over, path=()):
    """Legt die Werte eines Profils über die Grundwerte. Neue Pfade sind ein Fehler."""
    for key, child in over.items():
        if key == "$description":
            continue
        if key not in base:
            raise SystemExit("Profil überschreibt unbekannten Token: " + ".".join(path + (key,)))
        if "$value" in child:
            base[key]["$value"] = child["$value"]
        else:
            merge(base[key], child, path + (key,))
    return base


def flatten(node, path=(), inherited_type=None, out=None):
    """Liefert {('color','accent','default'): (type, value)}."""
    if out is None:
        out = {}
    t = node.get("$type", inherited_type)
    if "$value" in node:
        out[path] = (t, node["$value"])
        return out
    for key, child in node.items():
        if key.startswith("$"):
            continue
        flatten(child, path + (key,), t, out)
    return out


REF = re.compile(r"^\{([^}]+)\}$")


def resolve(value, tokens, seen=()):
    if isinstance(value, str):
        m = REF.match(value)
        if m:
            key = tuple(m.group(1).split("."))
            if key in seen or key not in tokens:
                raise SystemExit(f"Ungültige Referenz: {value}")
            return resolve(tokens[key][1], tokens, seen + (key,))
        return value
    if isinstance(value, dict):
        return {k: resolve(v, tokens, seen) for k, v in value.items()}
    if isinstance(value, list):
        return [resolve(v, tokens, seen) for v in value]
    return value


def css_name(path):
    return "--c3-" + "-".join(re.sub(r"(?<!^)(?=[A-Z])", "-", p).lower() for p in path)


def css_family(families):
    generic = {"sans-serif", "serif", "monospace", "system-ui", "-apple-system", "BlinkMacSystemFont"}
    return ", ".join(f if f in generic else f'"{f}"' for f in families)


def css_value(t, v, path, tokens):
    raw = tokens[path][1]
    ref = REF.match(raw) if isinstance(raw, str) else None
    if ref:  # Referenzen bleiben im CSS als var() erhalten
        return f"var({css_name(tuple(ref.group(1).split('.')))})"
    if t == "fontFamily":
        return css_family(v)
    if t == "cubicBezier":
        return "cubic-bezier({})".format(", ".join(str(x) for x in v))
    if t == "shadow":
        return f"{v['offsetX']} {v['offsetY']} {v['blur']} {v['spread']} {v['color']}"
    if t == "typography":
        return "{w} {s}/{lh} {f}".format(
            w=v["fontWeight"], s=v["fontSize"], lh=v["lineHeight"], f=css_family(v["fontFamily"])
        )
    return str(v)


def solid_lines(mapping, indent):
    out = [f"{indent}{css_name(('color', 'glass', k))}: var({css_name(('color',) + tuple(v.split('.')))});"
           for k, v in mapping.items()]
    return out + [f"{indent}{css_name(('glass', 'blur'))}: 0px;"]


def build_css(tokens, desktop):
    lines = [f"/* {HEADER} */", "", ":root {", "  color-scheme: dark;"]
    group = None
    for path, (t, _) in tokens.items():
        if path[0] != group:
            group = path[0]
            lines.append("")
        v = resolve(tokens[path][1], tokens)
        lines.append(f"  {css_name(path)}: {css_value(t, v, path, tokens)};")
    lines.append("}")
    lines += ["", "/* Profil Desktop: kompaktere Maße, gleiche Form und gleiches Glas. Am html-Element oder an einem Bereich setzen. */",
              DESKTOP_SEL + " {"]
    for path, (t, _) in desktop.items():
        if desktop[path] != tokens[path]:
            lines.append(f"  {css_name(path)}: {css_value(t, resolve(desktop[path][1], desktop), path, desktop)};")
    lines.append("}")
    lines += [
        "",
        "/* Reduzierte Bewegung: keine Wege und Skalierungen, Farb- und Deckkraftwechsel bleiben. */",
        "@media (prefers-reduced-motion: reduce) {",
        f"  :root, {DESKTOP_SEL} {{",
    ]
    for path, (t, _) in tokens.items():
        if path[:2] == ("motion", "distance"):
            lines.append(f"    {css_name(path)}: 0px;")
        if path[:2] == ("motion", "scale"):
            lines.append(f"    {css_name(path)}: 1;")
        if path == ("motion", "duration", "glide"):
            lines.append(f"    {css_name(path)}: 1ms;")
    lines += ["  }", "}"]
    solid = solid_lines(GLASS_SOLID, "    ")
    lines += ["", "/* Ohne Transparenz: Glas wird zur deckenden Fläche. */"]
    for cond in ("@media (prefers-reduced-transparency: reduce)",
                 "@supports not ((backdrop-filter: blur(1px)) or (-webkit-backdrop-filter: blur(1px)))"):
        lines += [cond + " {", "  :root {", *solid, "  }", "}"]
    lines.append("")
    return "\n".join(lines)


def ps_color(hexv):
    h = hexv.lstrip("#")
    r, g, b = (int(h[i:i + 2], 16) for i in (0, 2, 4))
    a = int(h[6:8], 16) if len(h) == 8 else 255
    return f"[System.Drawing.Color]::FromArgb({a}, {r}, {g}, {b})"


def ps_number(x):
    return str(int(x)) if float(x).is_integer() else repr(float(x))


def px(v):
    return float(str(v).removesuffix("px"))


def theme_tree(tokens):
    """Verschachtelte Schlüssel wie Color.Accent.Default, die Werte als PowerShell-Ausdruck."""
    tree = {}

    def put(keys, value):
        node = tree
        for k in keys[:-1]:
            node = node.setdefault(k, {})
        node[keys[-1]] = value

    for path, (t, _) in tokens.items():
        v = resolve(tokens[path][1], tokens)
        top = path[0]
        if top == "color":
            put(("Color",) + path[1:], ps_color(v))
        elif top == "font" and path[1] == "family":
            put(("Font", "Family", path[2]), f"'{WINFORMS_FONTS[path[2]]}'")
        elif top == "font" and path[1] == "size":
            put(("Font", "SizePt", path[2]), ps_number(px(v) * 0.75))
        elif top == "font" and path[1] == "weight":
            put(("Font", "Weight", path[2]), ps_number(v))
        elif top in ("space", "radius", "size"):
            put((top.capitalize(),) + path[1:], ps_number(px(v)))
        elif top == "motion" and path[1] == "duration":
            put(("Motion", "DurationMs", path[2]), ps_number(float(v.removesuffix("ms"))))
        elif top == "motion" and path[1] == "easing":
            put(("Motion", "Easing", path[2]), "@(" + ", ".join(ps_number(x) for x in v) + ")")
        elif top == "motion" and path[1] == "distance":
            put(("Motion", "DistancePx", path[2]), ps_number(px(v)))
        elif top == "motion" and path[1] == "scale":
            put(("Motion", "Scale", path[2]), ps_number(v))
        elif top == "typography":
            put(("Font", "StylePt", path[1]), ps_number(px(v["fontSize"]) * 0.75))
        elif top == "shadow":
            put(("Shadow", path[1]), {"Color": ps_color(v["color"]), "Y": ps_number(px(v["offsetY"])), "Blur": ps_number(px(v["blur"]))})
    return tree


def key_name(k):
    return k[0].upper() + k[1:] if k[0].isalpha() else k


def build_cs(tokens):
    def value(v):
        v = v.replace("[System.Drawing.Color]::", "Color.")
        if v.startswith("@("):
            return "new double[] { " + v[2:-1] + " }"
        return '"' + v[1:-1] + '"' if v.startswith("'") else v

    def emit(node, indent):
        pad = "    " * indent
        out = []
        for k, v in node.items():
            if isinstance(v, dict):
                out += [f'{pad}{{ "{key_name(k)}", new Hashtable {{'] + emit(v, indent + 1) + [f"{pad}}} }},"]
            else:
                out.append(f'{pad}{{ "{key_name(k)}", {value(v)} }},')
        return out

    return "\n".join([
        f"// {HEADER}",
        "// Profil Desktop für C#. Verwendung: Theme.Load(C3Theme.Create());",
        "", "using System.Collections;", "using System.Drawing;", "",
        "namespace C3Ui", "{", "    public static class C3Theme", "    {",
        "        public static Hashtable Create()", "        {", "            return new Hashtable", "            {",
        *emit(theme_tree(tokens), 4), "            };", "        }", "    }", "}", ""])


def build_ps1(tokens):
    tree = theme_tree(tokens)

    def emit(node, indent):
        pad = "    " * indent
        out = []
        for k, v in node.items():
            key = key_name(k)
            if isinstance(v, dict):
                out.append(f"{pad}'{key}' = @{{")
                out += emit(v, indent + 1)
                out.append(f"{pad}}}")
            else:
                out.append(f"{pad}'{key}' = {v}")
        return out

    lines = [
        f"# {HEADER}",
        "# Profil Desktop: kompakte Maße für Windows-Programme.",
        "#",
        "# Verwendung:  . \"$PSScriptRoot\\c3-theme.ps1\"",
        "#              $form.BackColor = $C3.Color.Bg.Canvas",
        "#              $font = New-Object System.Drawing.Font($C3.Font.Family.Ui, $C3.Font.StylePt.Body)",
        "# Schriftgrößen in Punkt, Maße in Pixel bei 96 dpi, Dauer in Millisekunden.",
        "",
        "Add-Type -AssemblyName System.Drawing",
        "",
        "$C3 = @{",
    ]
    lines += emit(tree, 1)
    lines += ["}", ""]
    return "\n".join(lines)


def main():
    tree = json.loads(SRC.read_text(encoding="utf-8"))
    profile = tree.pop("desktop")
    tokens = flatten(tree)
    tree = merge(json.loads(json.dumps(tree)), profile)
    tree["$description"] = f"C3yPTaX Design Tokens, Profil Desktop. {HEADER}"
    desktop = flatten(tree)
    outputs = {
        OUT_CSS: build_css(tokens, desktop),
        OUT_PS1: build_ps1(desktop),
        OUT_CS: build_cs(desktop),
        OUT_DESKTOP: json.dumps(tree, ensure_ascii=False, indent=2) + "\n",
    }
    if "--check" in sys.argv:
        stale = [p.name for p, text in outputs.items()
                 if not p.exists() or p.read_text(encoding="utf-8-sig") != text]
        if stale:
            raise SystemExit("Veraltet, bitte scripts/build-tokens.py ausführen: " + ", ".join(stale))
        print("Token-Dateien sind aktuell.")
        return
    for p, text in outputs.items():
        # Windows PowerShell 5.1 liest UTF-8 nur mit BOM korrekt
        enc = "utf-8-sig" if p.suffix == ".ps1" else "utf-8"
        p.write_text(text, encoding=enc, newline="\n")
    print(f"{len(tokens)} Tokens geschrieben.")


if __name__ == "__main__":
    main()
