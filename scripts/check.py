"""Qualitätsprüfung des Design-Systems.

    python scripts/check.py

Prüft:
    1. Originale unverändert (SHA-256)
    2. Generierte Token-Dateien aktuell
    3. Kontraste der festgelegten Farbpaare (WCAG 2.2)
    4. Sprachregeln in Dokumentation und Beispielen
    5. Keine privaten Daten (E-Mail-Adressen, Telefonnummern)
    6. ICO-Dateien enthalten alle Größen, Produktzeichen sind gültig
    7. Wallpaper vollständig und in der richtigen Größe
    8. Links und genannte Dateien vorhanden
    9. Referenzen in ui/ passen zum Code, Symbole heißen im Web und unter Windows gleich
   10. Tokennamen in der Dokumentation existieren
   11. install.py liefert vollständige Dateien, PowerShell-Dateien haben eine BOM
   12. Web läuft unter strenger CSP: kein style-Attribut, kein Inline-Skript, kein eingefügtes style-Element
   13. Feste Texte in allen Sprachen vollständig und im Web wie unter Windows gleich, neue Bausteine für beide vorhanden

Benötigt Pillow für Punkt 6 und 7. Ohne Pillow werden diese Punkte übersprungen.
"""

import hashlib
import json
import re
import subprocess
import sys
import tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
errors = []


def fail(msg):
    errors.append(msg)


# 1. Originale -----------------------------------------------------------------
sums = ROOT / "assets" / "originals" / "SHA256SUMS"
for line in sums.read_text().splitlines():
    digest, name = line.split(maxsplit=1)
    f = sums.parent / name
    if not f.exists():
        fail(f"Original fehlt: {name}")
    elif hashlib.sha256(f.read_bytes()).hexdigest() != digest:
        fail(f"Original verändert: {name}")

# 2. Tokens --------------------------------------------------------------------
r = subprocess.run([sys.executable, str(ROOT / "scripts" / "build-tokens.py"), "--check"],
                   capture_output=True, text=True)
if r.returncode != 0:
    fail((r.stderr or r.stdout).strip())

# 3. Kontraste -----------------------------------------------------------------
tokens = json.loads((ROOT / "tokens" / "tokens.json").read_text(encoding="utf-8"))
if "color" in tokens["desktop"]:
    fail("Profil desktop darf keine Farben überschreiben, die Kontraste gelten für beide Profile")


def tok(path):
    node = tokens
    for p in path.split("."):
        node = node[p]
    v = node["$value"]
    return tok(v[1:-1]) if v.startswith("{") else v


def lum(hexv):
    h = hexv.lstrip("#")
    c = [int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)]
    c = [x / 12.92 if x <= 0.04045 else ((x + 0.055) / 1.055) ** 2.4 for x in c]
    return 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]


def ratio(a, b):
    la, lb = sorted((lum(a), lum(b)), reverse=True)
    return (la + 0.05) / (lb + 0.05)


TEXT, UI = 4.5, 3.0
pairs = []
for bg in ("bg.canvas", "bg.subtle", "surface.card", "surface.input", "surface.popover"):
    for fg in ("text.primary", "text.secondary", "text.muted", "accent.text",
               "status.success", "status.warning", "status.danger"):
        pairs.append((fg, bg, TEXT))
    pairs.append(("border.focus", bg, UI))
    pairs.append(("accent.default", bg, UI))
pairs += [
    ("text.primary", "surface.control", TEXT),
    ("text.primary", "surface.controlHover", TEXT),
    ("text.onAccent", "accent.default", TEXT),
    ("text.onAccent", "accent.hover", TEXT),
    ("text.onAccent", "accent.pressed", TEXT),
    ("text.primary", "accent.subtle", TEXT),
    ("accent.text", "accent.subtle", TEXT),
    ("status.success", "status.successSubtle", TEXT),
    ("status.warning", "status.warningSubtle", TEXT),
    ("status.danger", "status.dangerSubtle", TEXT),
    ("#FFFFFF", "status.dangerSolid", TEXT),
    ("#FFFFFF", "status.dangerSolidHover", TEXT),
]
for fg, bg, need in pairs:
    a = fg if fg.startswith("#") else tok("color." + fg)
    b = tok("color." + bg)
    got = ratio(a, b)
    if got < need:
        fail(f"Kontrast {fg} auf {bg}: {got:.2f} < {need}")


# Glas: Text muss auch über der hellsten Stelle der Lichtfelder lesbar sein.
def rgb(hexv):
    h = hexv.lstrip("#")
    return [int(h[i:i + 2], 16) for i in (0, 2, 4)], int(h[6:8], 16) / 255 if len(h) == 8 else 1.0


def over(top, bottom):
    (t, a), (b, _) = rgb(top), rgb(bottom)
    return "#" + "".join(f"{round(x * a + y * (1 - a)):02X}" for x, y in zip(t, b))


def saturate(hexv, s):
    c, _ = rgb(hexv)
    grey = 0.213 * c[0] + 0.715 * c[1] + 0.072 * c[2]
    return "#" + "".join(f"{round(min(255, max(0, grey + (x - grey) * s))):02X}" for x in c)


# Die drei Lichtfelder liegen in verschiedenen Ecken, deshalb zählt das hellste einzelne.
canvas = tok("color.bg.canvas")
bright = max((over(tok("color.light." + n), canvas) for n in ("accent", "secondary", "base")), key=lum)
panel = over(tok("color.glass.panel"), bright)
backdrops = {
    "Fenster": bright,
    "Glas": panel,
    "Glas, Feld": over(tok("color.glass.field"), panel),
    "Glas, Button": over(tok("color.glass.control"), panel),
    "Glas, aktiv": over(tok("color.glass.active"), panel),
    "Auswahlkarte, gewählt": over(tok("color.glass.active"), over(tok("color.glass.field"), panel)),
    "Glas, schwebend über Cyan": over(tok("color.glass.float"), saturate(tok("color.accent.default"), tokens["glass"]["saturate"]["$value"])),
}
glass = [(fg, name) for name in backdrops for fg in ("text.primary", "text.secondary", "accent.text")]
glass += [(fg, name) for name in ("Fenster", "Glas", "Glas, Feld")
          for fg in ("text.muted", "status.success", "status.warning", "status.danger")]
for fg, name in glass:
    got = ratio(tok("color." + fg), backdrops[name])
    if got < TEXT:
        fail(f"Kontrast {fg} auf {name}: {got:.2f} < {TEXT}")
pairs += glass

# 4. Sprachregeln --------------------------------------------------------------
FORBIDDEN = {
    "–": "Halbgeviertstrich",
    "—": "Geviertstrich",
    "»": "Doppel-Chevron",
    "«": "Doppel-Chevron",
    "≫": "Doppel-Chevron",
    "…": "Auslassungszeichen",
    "...": "drei Punkte",
    ">>": "Doppel-Chevron",
}


def prose(text, suffix):
    if suffix == ".md":
        text = re.sub(r"```.*?```", "", text, flags=re.S)
        text = re.sub(r"`[^`\n]*`", "", text)
        text = re.sub(r"<!--.*?-->", "", text, flags=re.S)
    else:  # HTML: nur sichtbarer Text
        text = re.sub(r"<(script|style)\b.*?</\1>", "", text, flags=re.S | re.I)
        text = re.sub(r"<code\b.*?</code>", "", text, flags=re.S | re.I)
        text = re.sub(r"<[^>]+>", " ", text)
    return text


docs = [p for p in ROOT.rglob("*") if p.suffix in (".md", ".html") and ".git" not in p.parts]
for p in docs:
    text = prose(p.read_text(encoding="utf-8"), p.suffix)
    for n, line in enumerate(text.splitlines(), 1):
        for ch, name in FORBIDDEN.items():
            if ch in line:
                fail(f"{p.relative_to(ROOT)}: {name} in Zeile mit '{line.strip()[:60]}'")

# 5. Private Daten -------------------------------------------------------------
EMAIL = re.compile(r"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}")
PHONE = re.compile(r"(?<![\w#.])\+?\d[\d /-]{8,}\d(?![\w])")
ALLOWED_EMAIL = {"noreply@anthropic.com"}
for p in ROOT.rglob("*"):
    if not p.is_file() or ".git" in p.parts or p.suffix not in (".md", ".html", ".json", ".css", ".ps1", ".cs", ".py", ".yml"):
        continue
    text = p.read_text(encoding="utf-8")
    for m in EMAIL.findall(text):
        if m not in ALLOWED_EMAIL:
            fail(f"{p.relative_to(ROOT)}: E-Mail-Adresse {m}")
    if p.suffix in (".md", ".html"):
        for m in PHONE.findall(prose(text, p.suffix)):
            fail(f"{p.relative_to(ROOT)}: mögliche Telefonnummer {m}")

# 6. ICO -----------------------------------------------------------------------
try:
    from PIL import Image
    want = {(s, s) for s in (16, 20, 24, 32, 40, 48, 64, 128, 256)}
    for f in (ROOT / "assets").rglob("*.ico"):
        sizes = Image.open(f).info["sizes"]
        if set(sizes) != want:
            fail(f"{f.name}: ICO-Größen unvollständig, {sorted(sizes)}")
    try:
        import marke
        for f in (ROOT / "assets" / "product-icon").glob("*/produktzeichen.svg"):
            try:
                marke.lies_zeichen(f)
            except SystemExit as e:
                fail(f"{f.parent.name}/{e}")
    except ImportError:
        print("resvg-py fehlt, Prüfung der Produktzeichen übersprungen.")

    # 7. Wallpaper -------------------------------------------------------------
    for tag in ("", "-wordmark"):
        for w, h in ((1920, 1080), (2560, 1440), (3840, 2160)):
            f = ROOT / "assets" / "wallpaper" / f"c3yptax-wallpaper{tag}-{w}x{h}.png"
            if not f.exists():
                fail(f"Wallpaper fehlt: {f.name}")
            elif Image.open(f).size != (w, h):
                fail(f"Wallpaper hat falsche Größe: {f.name}")
except ImportError:
    print("Pillow fehlt, Prüfung von ICO und Wallpapern übersprungen.")

# 8. Links ---------------------------------------------------------------------
md = {p: p.read_text(encoding="utf-8") for p in ROOT.rglob("*.md") if ".git" not in p.parts}
for p, text in md.items():
    for link in re.findall(r"\]\(([^)#]+)(?:#[^)]*)?\)", re.sub(r"```.*?```", "", text, flags=re.S)):
        if not link.startswith(("http", "mailto")) and not (p.parent / link).exists():
            fail(f"{p.relative_to(ROOT)}: Link ins Leere, {link}")
    # Pfade in Backticks, zum Beispiel ui/c3-ui.css
    for ref in re.findall(r"`((?:ui|tokens|scripts|examples|components|guidelines|assets)/[\w./-]*\w\.\w+)`", text):
        if not (ROOT / ref).exists():
            fail(f"{p.relative_to(ROOT)}: Datei gibt es nicht, {ref}")

# 9. Referenz und Code ---------------------------------------------------------
cs = (ROOT / "ui" / "c3-winforms.cs").read_text(encoding="utf-8")
css = (ROOT / "ui" / "c3-ui.css").read_text(encoding="utf-8")
js = (ROOT / "ui" / "c3-ui.js").read_text(encoding="utf-8")
winref, webref = md[ROOT / "ui" / "winforms.md"], md[ROOT / "ui" / "web.md"]
adopt = md[ROOT / "guidelines" / "adoption.md"]

# Alle öffentlichen Bausteine stehen in der Referenz, Hilfsklassen ausgenommen
helper = {"C3Interactive", "C3Veil", "C3Float", "C3Kind", "C3TabStyle", "C3Theme"}
classes = set(re.findall(r"^    public (?:static |sealed |abstract )*(?:class|enum) (C3\w+)", cs, re.M))
for c in sorted(classes - helper):
    if not re.search(rf"\b{c}\b", winref):
        fail(f"ui/winforms.md: {c} fehlt")
for name, text in (("ui/winforms.md", winref), ("guidelines/adoption.md", adopt)):
    for c in sorted(set(re.findall(r"(?<![\w-])C3[A-Z]\w+", text)) - classes - helper - {"C3Ui"}):
        fail(f"{name}: {c} gibt es nicht")


def body(cls):
    start = re.search(rf"^    public [\w ]*class {cls}\b", cs, re.M).start()
    nxt = re.search(r"^    \}", cs[start:], re.M)
    return cs[start:start + nxt.end()]


def members(cls):
    text, base = body(cls), re.search(rf"class {cls} : (C3\w+)", cs)
    return text + (members(base.group(1)) if base else "")


loader = (ROOT / "ui" / "c3-winforms.ps1").read_text(encoding="utf-8-sig")
functions = set(re.findall(r"^function ([\w-]+)", loader, re.M))
for name, text in (("ui/winforms.md", winref), ("guidelines/adoption.md", adopt)):
    for f in sorted(set(re.findall(r"\b(?:Add|New|Set|Get|Connect)-C3\w*", text)) - functions):
        fail(f"{name}: Funktion {f} gibt es nicht")
for f in sorted(functions):
    if f not in winref:
        fail(f"ui/winforms.md: Funktion {f} fehlt")

# Jede Zeile der Bausteintabelle nennt nur Eigenschaften, die es an der Klasse gibt
known = {"Text", "Font", "Click", "Visible", "Form", "TextBox", "Box", "TextChanged"}
for row in re.findall(r"^\| (`C3\w+`(?:, `C3\w+`)*) \|(.*)\|$", winref, re.M):
    code = "".join(members(c) for c in re.findall(r"C3\w+", row[0]))
    for word in re.findall(r"`([A-Z]\w+)", row[1]):
        if word not in known and word not in classes and not re.search(rf"\b{word}\b", code + cs[cs.index("enum C3Kind"):][:80] + cs[cs.index("enum C3TabStyle"):][:80]):
            fail(f"ui/winforms.md: {word} gibt es an {row[0]} nicht")

web_classes = set(re.findall(r"\.(c3-[\w-]+)", css))
used = set(c for m in re.findall(r'class="([^"]*)"', webref) for c in m.split()) | set(re.findall(r"`(c3-[a-z][\w-]*)`", webref))
for c in sorted(used - web_classes - {"c3-winforms"}):
    if c.startswith("c3-") and c not in ("c3-hold", "c3-hold-tap", "c3-open", "c3-close"):
        fail(f"ui/web.md: Klasse {c} gibt es nicht")
exports = set(re.findall(r"\w+", re.search(r"return \{ (init.*?) \};", js).group(1)))
for name, text in (("ui/web.md", webref), ("guidelines/adoption.md", adopt)):
    for f in sorted(set(re.findall(r"\bC3\.([a-z]\w+)", text)) - exports):
        fail(f"{name}: C3.{f} gibt es nicht")

web_icons = set(re.findall(r"^    '([a-z-]+)': '<", js, re.M))
win_icons = set(re.findall(r'^            \{ "([a-z-]+)", "', cs, re.M))
if web_icons != win_icons:
    fail(f"Symbole unterscheiden sich: {sorted(web_icons ^ win_icons)}")
for name, text in (("ui/winforms.md", winref), ("ui/web.md", webref)):
    listed = set(re.findall(r"`([a-z-]+)`", re.search(r"^Symbole.*$", text, re.M).group(0)))
    if not web_icons <= listed:
        fail(f"{name}: Symbole fehlen, {sorted(web_icons - listed)}")
for p in (ROOT / "examples").rglob("*.html"):
    text = p.read_text(encoding="utf-8")
    for n in sorted(set(re.findall(r"href=\"#i-([a-z-]+)", text)) - web_icons):
        fail(f"{p.relative_to(ROOT)}: Symbol {n} gibt es nicht")
# Symbole, die c3-ui.js selbst einsetzt: svg('name') prüft den Namen zur Laufzeit nicht, ein Tippfehler bliebe unsichtbar.
# Dazu zählen auch die Namen in den Tabellen TONES und STEPS, aus denen svg() gespeist wird.
own_icons = set(n for call in re.findall(r"\bsvg\(([^()]*)\)", js) for n in re.findall(r"'([a-z-]+)'", call))
for table in re.findall(r"const (?:TONES|STEPS) = \{([^}]*)\}", js):
    own_icons |= set(re.findall(r": '([a-z-]+)'", table))
for n in sorted(own_icons - web_icons):
    fail(f"ui/c3-ui.js: svg('{n}') nennt ein Symbol, das es nicht gibt")
if not own_icons >= {"eye", "eye-off", "lock", "check", "close"}:
    fail("check.py findet die Symbolnamen in svg('…') nicht mehr, die Prüfung greift ins Leere")

# 10. Tokennamen in der Dokumentation -------------------------------------------
GROUPS = tuple(k for k in tokens["color"] if not k.startswith("$"))
for p, text in md.items():
    for name in set(re.findall(r"`((?:color|motion|font|space|size|radius|shadow|" + "|".join(GROUPS) + r")(?:\.\w+)+)`", text)):
        node = tokens
        for path in ([name, "color." + name] if name.split(".")[0] in GROUPS else [name]):
            node = tokens
            for part in path.split("."):
                node = node.get(part) if isinstance(node, dict) else None
            if node is not None:
                break
        if node is None and not (name.startswith("glass.") and name.split(".")[1] in tokens["glass"]) and name.split(".")[0] != "scale":
            fail(f"{p.relative_to(ROOT)}: Token gibt es nicht, {name}")

# 11. Übernahme ----------------------------------------------------------------
with tempfile.TemporaryDirectory() as tmp:
    for kind in ("powershell", "csharp", "web"):
        base = [sys.executable, str(ROOT / "scripts" / "install.py"), str(Path(tmp) / kind / "c3")]
        for extra in (["--fuer", kind, "--start"], ["--pruefen"]):
            r = subprocess.run(base + extra, capture_output=True, text=True, encoding="utf-8")
            if r.returncode != 0:
                fail(f"install.py {kind} {' '.join(extra)}: {(r.stderr or r.stdout).strip()}")
for p in ROOT.rglob("*.ps1"):
    if ".git" not in p.parts and not p.read_bytes().startswith(b"\xef\xbb\xbf"):
        fail(f"{p.relative_to(ROOT)}: ohne BOM, Windows PowerShell liest Umlaute falsch")

# 12. Strenge CSP ---------------------------------------------------------------
# Was der Browser unter style-src und script-src ohne 'unsafe-inline' ablehnt, darf nirgends stehen.
# element.style.setProperty und element.style.breite = wert bleiben erlaubt, das ist kein Attribut im Markup.
CSP_JS = {
    r"""style\s*=\s*\\?["']""": "style-Attribut in HTML-Text",
    r"""setAttribute\(\s*["']style["']""": "style-Attribut über setAttribute",
    r"""createElement\(\s*["']style["']\)""": "eingefügtes style-Element",
    r"<style\b": "eingefügtes style-Element",
    r"""\son[a-z]+\s*=\s*\\?["']""": "Inline-Handler in HTML-Text",
    r"\beval\(|new Function\(": "Code aus Text",
    r"""javascript:""": "javascript-Adresse",
}
for n, line in enumerate(js.splitlines(), 1):
    for pattern, name in CSP_JS.items():
        if re.search(pattern, line):
            fail(f"ui/c3-ui.js Zeile {n}: {name}, läuft nicht unter strenger CSP")
for m in re.findall(r"url\(\s*[\"']?(?!data:|%23|#)([^)\"']+)", css):
    fail(f"ui/c3-ui.css: lädt {m}, erlaubt sind nur data-Adressen")
if "@import" in css:
    fail("ui/c3-ui.css: @import lädt fremde Stile")

CSP_HTML = {
    r"""\sstyle\s*=\s*["']""": "style-Attribut",
    r"<style\b": "style-Element",
    r"<script(?![^>]*\bsrc=)[^>]*>": "Skript ohne src",
    r"""\son[a-z]+\s*=\s*["']""": "Inline-Handler",
}
samples = {"ui/web.md": "\n".join(re.findall(r"```(?:html|js)?\n(.*?)```", webref, re.S))}
for p in (ROOT / "examples").rglob("*"):
    if p.suffix in (".html", ".js") and p.name != "winforms-demo.ps1":
        samples[str(p.relative_to(ROOT)).replace("\\", "/")] = p.read_text(encoding="utf-8")
for name, text in samples.items():
    for pattern, what in CSP_HTML.items():
        hit = re.search(pattern, text)
        if hit:
            fail(f"{name}: {what} ({hit.group(0).strip()[:40]}), läuft nicht unter strenger CSP")

# 13. Texte und Bausteine für beide Plattformen ----------------------------------
block = re.search(r"const TEXTS = \{\n(.*?)\n  \};", js, re.S)
langs = dict(re.findall(r"^    (\w+): \{\n(.*?)^    \},", block.group(1), re.S | re.M)) if block else {}
keys = {lang: set(re.findall(r"^      (\w+):", body, re.M)) for lang, body in langs.items()}
if set(keys) != {"de", "en", "el"}:
    fail(f"ui/c3-ui.js: Sprachen in TEXTS sind {sorted(keys)}, erwartet de, en, el")
for lang, have in keys.items():
    if have != keys.get("de", have):
        fail(f"ui/c3-ui.js: Texte in {lang} weichen von de ab, {sorted(have ^ keys['de'])}")
for key in sorted(set(re.findall(r"data-c3-(?:text|label)=\"(\w+)\"", webref + "".join(samples.values()))) - keys.get("de", set())):
    fail(f"Text {key} gibt es in C3.texts nicht")

# Gemeinsame Schlüssel lauten im Web und unter Windows in jeder Sprache gleich. Platzhalter zählen nicht mit.
win_texts = {}
for lang in ("de", "en", "el"):
    part = re.search(rf'\{{ "{lang}", new Dictionary<string, string> \{{(.*?)\}} \}}', cs, re.S)
    win_texts[lang] = dict(re.findall(r'\{ "(\w+)", "([^"]*)" \}', part.group(1))) if part else {}
for lang, text in langs.items():
    web_texts = dict(re.findall(r"^      (\w+): '([^']*)',", text, re.M))
    for key in sorted(set(web_texts) & set(win_texts.get(lang, {}))):
        if web_texts[key] != win_texts[lang][key]:
            fail(f"Text {key} in {lang}: Web '{web_texts[key]}', Windows '{win_texts[lang][key]}'")

# Jeder neue Baustein braucht beide Seiten und die Regel in components/
rules = "".join(text for p, text in md.items() if p.parent.name == "components")
for web_name, win_name in (("c3-choice", "C3Choice"), ("c3-steps", "C3Steps"), ("c3-log", "C3Log"), ("c3-scroll", "C3Scroll"), ("c3-secret", "Secret")):
    if web_name not in web_classes:
        fail(f"ui/c3-ui.css: {web_name} fehlt")
    if not re.search(rf"\b{win_name}\b", cs):
        fail(f"ui/c3-winforms.cs: {win_name} fehlt, das Gegenstück zu {web_name}")
    for where, text in (("ui/web.md", webref), ("components/", rules), ("examples/preview.html", samples.get("examples/preview.html", ""))):
        if web_name not in text:
            fail(f"{where}: {web_name} fehlt")

if errors:
    print("Fehler:")
    for e in errors:
        print("  " + e)
    sys.exit(1)
print(f"Alle Prüfungen bestanden ({len(pairs)} Farbpaare, {len(docs)} Dokumente).")
