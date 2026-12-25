#version 130
// Bild des animierten Wallpapers. PASS 0 rechnet die Lichtschleier klein und weich vor,
// PASS 1 legt alles Unbewegte einmal ab, PASS 2 setzt beides mit dem Mauslicht zusammen.
// CODE wählt in PASS 2 das Motiv: 0 nur Lichtschleier, 1 dazu Coderegen und Leiterbahnen.
// Grund, Lage und Logo entsprechen scripts/build-wallpapers.py. Farben kommen aus den Tokens.

uniform vec4 area;          // Lage und Größe des Monitors im Ziel, y von unten
uniform float centerY;      // Höhe der Logomitte, 0 oben bis 1 unten
uniform vec3 deep, glow, teal, accent, green, ice, panel;
out vec4 color;

vec2 topLeft() { return vec2(gl_FragCoord.x - area.x, area.w - (gl_FragCoord.y - area.y)); }

float hash(vec2 p)
{
    vec3 q = fract(vec3(p.xyx) * .1031);
    q += dot(q, q.yzx + 33.33);
    return fract((q.x + q.y) * q.z);
}

#if PASS == 0

uniform vec2 drift[4];      // langsame Kreisbahnen, deshalb kein Sprung und kein Ende

vec2 grad(vec2 p) { float a = 6.2831853 * hash(p); return vec2(cos(a), sin(a)); }

float noise(vec2 p)
{
    vec2 i = floor(p), f = p - i, u = f * f * f * (f * (f * 6. - 15.) + 10.);
    return 1.5 * mix(mix(dot(grad(i), f), dot(grad(i + vec2(1, 0)), f - vec2(1, 0)), u.x),
                     mix(dot(grad(i + vec2(0, 1)), f - vec2(0, 1)), dot(grad(i + 1.), f - 1.), u.x), u.y);
}

// Eine Stoffbahn: weiche Falte mit einer helleren Kante
vec2 fold(vec2 p, vec2 a, vec2 b, float seed)
{
    p += .42 * vec2(noise(p * .9 + a + seed), noise(p * .9 + b + seed + 17.));
    float v = noise(p * vec2(.55, 1.5) + b * .5 + seed * 3.);
    float d = abs(v);
    float body = exp(-d * d * 22.);
    float edge = exp(-d * d * 420.);
    float reach = smoothstep(-.35, .55, noise(p * .7 - a * .6 + seed * 5.));
    return vec2(body, edge) * reach;
}

void main()
{
    vec2 p = (topLeft() - .5 * area.zw) / area.w;
    p = mat2(.94, -.34, .34, .94) * p;
    vec2 s = fold(p * 1.25, drift[0], drift[1], 3.) + .75 * fold(p * 1.7, drift[2], drift[3], 41.)
           + .5 * fold(p * 2.3, drift[1], drift[2], 87.);
    color = vec4(s, 0, 1);
}

#elif PASS == 1

// Alles Unbewegte, einmal je Größe. LAYER 0: Logo und Vignette, 1: Grund und Ruhe hinter dem Logo, 2: Rauschen
uniform sampler2D mark, word;
uniform vec4 markBox, wordBox;   // Lage oben links und Größe in Pixeln
uniform int layer;

float radial(vec2 p, vec2 c, vec2 r) { vec2 d = (p - c) / r; return clamp(1. - length(d), 0., 1.); }

// Schwarzen Grund der Grafik entfernen, weicher Rand
vec3 art(sampler2D t, vec4 box, vec2 p, float feather)
{
    vec2 q = p - box.xy;
    if (box.z < 1. || q.x < 0. || q.y < 0. || q.x > box.z || q.y > box.w) return vec3(0);
    vec3 c = clamp((texture(t, q / box.zw).rgb * 255. - 16.) / 239., 0., 1.);
    vec2 e = min(q, box.zw - q);
    return c * clamp(min(e.x, e.y) / (min(box.z, box.w) * feather), 0., 1.);
}

void main()
{
    vec2 p = topLeft(), size = area.zw, c = vec2(.5, centerY) * size, l = (p - c) / size.y;
    if (layer == 0)
    {
        vec3 a = 1. - (1. - art(mark, markBox, p, .06)) * (1. - art(word, wordBox, p, .15));
        color = vec4(a, mix(.72, 1., pow(radial(p, .5 * size, size * vec2(.95, 1.1)), .6)));
    }
    else if (layer == 1)
        color = vec4(mix(deep, glow, .55 * pow(radial(p, c, size * vec2(.42, .62)), 2.2)), 1. - .72 * exp(-dot(l, l) * 14.));
    else
    {
        // Dreieckig verteiltes Rauschen vor dem Runden, sonst entstehen Ringe
        vec3 n = vec3(hash(p) - hash(p + 71.7), hash(p + 13.1) - hash(p + 37.3), hash(p + 5.9) - hash(p + 91.3));
        color = vec4((n * .7 + n.x * .5) / 255., 1);
    }
}

#else

uniform sampler2D veil, logo, ground, grain, plates;
uniform float shown;             // Einblenden der Glasflächen unter den Symbolen
uniform vec3 mouse;              // Lage in Pixeln, Stärke

#if CODE == 1

uniform sampler2D board, nearSigns, farSigns;
uniform ivec4 cells;             // Größe eines Zeichens, vorn und hinten
uniform float tick, unit;        // Sekunden, Größe eines Punkts bei 1080 Zeilen
uniform float phase[4];          // Umläufe der Signale

// Fallende Zeichen. x: Helligkeit, y: Spitze der Spalte
vec2 rain(vec2 p, ivec2 cell, sampler2D signs, float seed, float speed, float reveal)
{
    ivec2 q = ivec2(p), c = q / cell;
    float a = hash(vec2(c.x, seed)), b = hash(vec2(c.x, seed + 9.)), rows = area.w / float(cell.y);
    float span = rows * (1.5 + b) + 30., run = tick * speed * (.6 + .8 * b) + a * span * 7.;
    float turn = floor(run / span), d = run - turn * span - float(c.y);
    float k = hash(vec2(c.x + 31, turn + seed)), len = mix(9., 24., k);
    float body = d < 0. ? 0. : min(1., d) * exp(-2.4 * d / len) * (.45 + .55 * k);
    float shine = body + reveal;
    if (shine < .004) return vec2(0);
    float own = hash(vec2(c) + seed);
    int sign = int(64. * hash(vec2(c) + floor(tick * .22 + own * 11.) * 3.7 + seed));
    float ink = texelFetch(signs, ivec2(q.x - c.x * cell.x + sign * cell.x, q.y - c.y * cell.y), 0).r;
    return ink * vec2(shine, d < 0. ? 0. : min(1., d) * exp(-1.6 * max(0., d - 1.)));
}

vec3 letters(vec2 p, float m)
{
    vec2 l = (p - vec2(.5, centerY) * area.zw) / unit;
    // Frei bleiben Logo, Schriftzug und der Streifen der Taskleiste
    float room = smoothstep(210., 520., length(l * vec2(.92, 1.)));
    float floorFade = smoothstep(50., 150., (area.w - p.y) / unit);

    vec2 far = rain(p, cells.zw, farSigns, 3., 2.6, 0.), near = rain(p, cells.xy, nearSigns, 57., 4.6, .10 * m);
    float kind = hash(vec2(int(p.x) / cells.x, 5.));
    vec3 tint = mix(teal, green, kind > .62 ? .75 : 0.);
    vec3 col = (teal * far.x * .34 + tint * near.x * (.72 + .30 * m) + mix(tint, ice, .55) * near.y * .42) * mix(.08, 1., room);
    return col * floorFade;
}

vec3 tracks(vec2 p, ivec2 at, float m)
{
    vec2 l = (p - vec2(.5, centerY) * area.zw) / unit;
    vec3 col = vec3(0);

    vec4 b = texelFetch(board, at, 0);
    if (b.r > 0.)
    {
        float light = .22 + .22 * m;
        vec3 signal = vec3(0);
        if (b.b >= 0.)
        {
            float way = 1150., run = phase[int(b.b * 3.99)] + b.b * 13. - b.g / way, x = fract(run) * way;
            float on = step(.45, hash(vec2(floor(run) + 77., b.b * 91.)));
            float tail = on * exp(-x / 60.) * smoothstep(0., 5., x);
            signal = mix(accent, ice, exp(-x / 14.)) * tail * (b.a > .5 ? 1. : .85);
        }
        col += (teal * light + signal) * b.r * smoothstep(280., 520., length(l * vec2(1., 1.05)));
    }
    return col * smoothstep(50., 66., (area.w - p.y) / unit);
}

#endif

void main()
{
    ivec2 at = ivec2(gl_FragCoord.xy - area.xy);
    vec4 l = texelFetch(logo, at, 0), g = texelFetch(ground, at, 0);
    vec2 s = texture(veil, (gl_FragCoord.xy - area.xy) / area.zw).rg * g.a;

    // Unter dem Mauszeiger werden die Falten etwas heller
    vec2 d = (topLeft() - mouse.xy) / (.34 * area.w);
    float u = max(0., 1. - dot(d, d)), m = mouse.z * u * u * u;

    vec3 col = g.rgb + glow * (s.x * (.42 + .55 * m) + .10 * m)
             + mix(teal, accent, .5) * s.y * (.050 + .085 * m);
#if CODE == 1
    col = g.rgb + .6 * (col - g.rgb) + letters(topLeft(), m) * (1. - .7 * texelFetch(board, at, 0).r);
#endif
    // Glas unter den Symbolen. Die Kante fängt das Licht der Schleier.
    vec4 q = texelFetch(plates, at, 0) * vec4(shown, shown, 1, 1);
    col = mix(col, col * .45 + deep * .5 + panel * .10 + glow * .10, q.r);
#if CODE == 1
    col += tracks(topLeft(), at, m) * shown;
#else
    col += (ice * (.055 + .075 * q.b) + mix(teal, accent, .5) * (.16 * s.x + .22 * s.y + .30 * m)) * q.g;
#endif
    col = 1. - (1. - col * l.a) * (1. - l.rgb);
    color = vec4(col + texelFetch(grain, at, 0).rgb, 1);
}

#endif
