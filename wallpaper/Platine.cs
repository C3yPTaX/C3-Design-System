// Vorlagen für das Motiv Code: Leiterbahnen um das Logo und das Raster der Zeichen.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using C3Ui;

// Je Bildpunkt vier Werte: Deckung der Bahn, Weg entlang der Bahn, Kennzahl der Bahn, Lötauge
sealed class Board
{
    const double Lane = 15, Line = 1.35, Pad = 4.2;     // Maße bei 1080 Punkten Höhe

    readonly int w, h;
    readonly double s, cx, cy;
    readonly float[] data;
    readonly Random random = new Random(3);

    // Verlauf der Bündel auf der rechten Seite, vom Logo aus gemessen. Links gespiegelt mit eigenen Maßen.
    static readonly double[][] Right =
    {
        new double[] { 6, 285, -78, 385, -78, 545, -238, 745, -238, 880, -373, 2600, -373 },
        new double[] { 5, 285, 4, 610, 4, 700, -86, 2600, -86 },
        new double[] { 6, 285, 86, 400, 86, 575, 261, 790, 261, 860, 331, 2600, 331 },
        new double[] { 5, 95, -285, 95, -330, 215, -450, 215, -1200 },
    };
    static readonly double[][] Left =
    {
        new double[] { 6, 285, -86, 420, -86, 610, -276, 2600, -276 },
        new double[] { 5, 285, -4, 520, -4, 610, 86, 760, 86, 840, 6, 2600, 6 },
        new double[] { 6, 285, 78, 365, 78, 560, 273, 2600, 273 },
        new double[] { 5, 95, -285, 95, -350, 165, -420, 165, -1200 },
    };
    // Bausteine: Mitte, halbe Breite, halbe Höhe, Beinchen je Seite
    static readonly double[][] ChipsRight = { new double[] { 800, 88, 52, 34, 6 }, new double[] { 520, -372, 40, 40, 5 } };
    static readonly double[][] ChipsLeft = { new double[] { 720, -112, 46, 46, 6 }, new double[] { 480, 392, 56, 30, 7 } };

    Board(int w, int h, double cy)
    {
        this.w = w; this.h = h; this.cy = cy; cx = w / 2.0; s = Math.Min(w / 1920.0, h / 1080.0);
        data = new float[4 * w * h];
    }

    // plates: Flächen der Symbolgruppen in Bildpunkten. Mit ihnen laufen die Bahnen genau dorthin, sonst über den ganzen Schirm.
    public static int Texture(int w, int h, double cy, IList<Rectangle> plates)
    {
        var b = new Board(w, h, cy);
        for (int side = -1; side <= 1; side += 2)
        {
            var mine = plates.Select(b.Local).Where(p => side < 0 ? p.Right < -Free : p.Left > Free).OrderBy(p => p.Top + p.Bottom).ToList();
            var ways = side < 0 ? Left : Right;
            if (mine.Count > 0) b.Route(mine, side);
            else for (int i = 0; i < 3; i++) b.Bundle(ways[i], side);
            if (!plates.Select(b.Local).Any(p => p.Left < 250 && p.Right > -250 && p.Top < -300)) b.Bundle(ways[3], side);
            foreach (var c in side < 0 ? ChipsLeft : ChipsRight)
            {
                var area = RectangleF.FromLTRB((float)(side * c[0] - c[2] - 24), (float)(c[1] - c[3] - 24), (float)(side * c[0] + c[2] + 24), (float)(c[1] + c[3] + 24));
                if (mine.Count == 0 && !plates.Select(b.Local).Any(area.IntersectsWith)) b.Chip(c, side);
            }
        }
        foreach (var p in plates) b.Frame(b.Local(p));
        var pin = GCHandle.Alloc(b.data, GCHandleType.Pinned);
        try { return GL.Texture(0x881A, w, h, 0x1908, 0x1406, pin.AddrOfPinnedObject(), 0x2600); } finally { pin.Free(); }
    }

    const double Free = 300;       // so weit bleibt es neben dem Logo frei
    public const float Corner = 14;

    RectangleF Local(Rectangle r) { return new RectangleF((float)((r.X - cx) / s), (float)((r.Y - cy) / s), (float)(r.Width / s), (float)(r.Height / s)); }

    // Vom Logo zu den Gruppen einer Seite. Die Bündel starten in derselben Reihenfolge übereinander und kreuzen sich deshalb nie.
    void Route(List<RectangleF> groups, int side)
    {
        const double gap = 26, cut = 34;
        var lanes = groups.Select(g => Math.Max(3, Math.Min(5, (int)(g.Height / 40)))).ToList();
        double y = -(lanes.Sum(n => (n - 1) * Lane) + (groups.Count - 1) * gap) / 2;
        var starts = new List<double>();
        foreach (int n in lanes) { starts.Add(y + (n - 1) * Lane / 2); y += (n - 1) * Lane + gap; }
        // Wer nach oben muss, biegt von oben gezählt zuerst ab, nach unten umgekehrt
        double up = 372, down = 372;
        var turn = new double[groups.Count];
        for (int i = 0; i < groups.Count; i++) if (Middle(groups[i]) < starts[i]) { turn[i] = up + lanes[i] * Lane / 2; up += lanes[i] * Lane + 20; }
        for (int i = groups.Count - 1; i >= 0; i--) if (Middle(groups[i]) >= starts[i]) { turn[i] = down + lanes[i] * Lane / 2; down += lanes[i] * Lane + 20; }
        for (int i = 0; i < groups.Count; i++)
        {
            double from = starts[i], to = Middle(groups[i]), end = side < 0 ? -groups[i].Right : groups[i].Left, d = to - from, x = turn[i];
            // Reicht die Gruppe bis unter oder über das Logo, führen die Bahnen von dort senkrecht hinein
            if (end - 60 < x && Math.Abs(d) > groups[i].Height / 2 + 2.4 * cut && groups[i].Width > 260)
            {
                double c = Math.Sign(d) * cut;
                x = Math.Max(x, end + 60);
                Bundle(new[] { lanes[i], 285, from, x - cut, from, x, from + c, x, d > 0 ? groups[i].Top : groups[i].Bottom }, side, true, groups[i]);
                continue;
            }
            x = Math.Min(x, end - 60);
            var def = new List<double> { lanes[i], 285, from };
            if (Math.Abs(d) > 2.4 * cut)
            {
                double c = Math.Sign(d) * cut;
                def.AddRange(new[] { x - cut, from, x, from + c, x, to - c, x + cut, to });
            }
            else if (Math.Abs(d) > 1) def.AddRange(new[] { x - Math.Abs(d) / 2, from, x + Math.Abs(d) / 2, to });
            def.AddRange(new[] { end, to });
            Bundle(def.ToArray(), side, true, groups[i]);
        }
    }

    static double Middle(RectangleF r) { return r.Top + r.Height / 2; }

    static List<PointF> Outline(RectangleF r)
    {
        float c = Corner;
        return new List<PointF> { new PointF(r.Left + c, r.Top), new PointF(r.Right - c, r.Top), new PointF(r.Right, r.Top + c), new PointF(r.Right, r.Bottom - c),
            new PointF(r.Right - c, r.Bottom), new PointF(r.Left + c, r.Bottom), new PointF(r.Left, r.Bottom - c), new PointF(r.Left, r.Top + c) };
    }

    // Ruhende Umrandung mit Beinchen oben und unten
    void Frame(RectangleF r)
    {
        var p = Outline(r);
        for (int i = 0; i < p.Count; i++) Segment(p[i], p[(i + 1) % p.Count], 0, 0, -1, Line, 0);
        int pins = Math.Max(3, (int)(r.Width / 46));
        for (int i = 0; i < pins; i++)
        {
            float x = r.Left + r.Width * (i + .5f) / pins;
            Segment(new PointF(x, r.Top - 4), new PointF(x, r.Top - 10), 0, 0, -1, 3, 0);
            Segment(new PointF(x, r.Bottom + 4), new PointF(x, r.Bottom + 10), 0, 0, -1, 3, 0);
        }
    }

    // Das Signal der mittleren Bahn läuft in beide Richtungen um den Chip weiter
    void Around(RectangleF r, int side, PointF entry, bool upright, double way, float id)
    {
        var p = Outline(r);
        if (upright)
        {
            if (entry.Y > r.Top + r.Height / 2) p = p.Select(q => new PointF(q.X, r.Top + r.Bottom - q.Y)).ToList();
            var far = new PointF(r.Left + r.Width / 2, p[4].Y);
            Follow(new[] { entry, p[1], p[2], p[3], p[4], far }, way, id); Follow(new[] { entry, p[0], p[7], p[6], p[5], far }, way, id);
            return;
        }
        if (side > 0) p = p.Select(q => new PointF(r.Left + r.Right - q.X, q.Y)).ToList();
        // Jetzt liegt die Kante zum Logo zwischen Punkt 2 und 3, gegenüber zwischen 6 und 7
        var port = new PointF(p[2].X, r.Top + r.Height / 2); var back = new PointF(p[6].X, port.Y);
        Follow(new[] { port, p[2], p[1], p[0], p[7], back }, way, id); Follow(new[] { port, p[3], p[4], p[5], p[6], back }, way, id);
    }

    void Follow(PointF[] path, double at, float id)
    {
        for (int i = 1; i < path.Length; i++) { Segment(path[i - 1], path[i], at, 1, id, Line + .1, 0); at += Dist(path[i - 1], path[i]); }
    }

    void Bundle(double[] def, int side) { Bundle(def, side, false, RectangleF.Empty); }

    // Parallele Bahnen: der Mittelweg wird je Spur seitlich versetzt, die Ecken bleiben sauber
    void Bundle(double[] def, int side, bool docked, RectangleF plate)
    {
        int lanes = (int)def[0], n = (def.Length - 1) / 2;
        var mid = new PointF[n];
        for (int i = 0; i < n; i++) mid[i] = new PointF((float)(side * def[1 + 2 * i]), (float)def[2 + 2 * i]);
        for (int k = 0; k < lanes; k++)
        {
            double off = (k - (lanes - 1) / 2.0) * Lane;
            var way = new List<PointF>();
            for (int i = 0; i < n; i++)
            {
                PointF a = Dir(mid[Math.Max(0, i - 1)], mid[Math.Max(1, i)]), b = Dir(mid[Math.Min(n - 2, i)], mid[Math.Min(n - 1, i + 1)]);
                double nx = -(a.Y + b.Y), ny = a.X + b.X, len = nx * nx + ny * ny, m = 2 * off / len;
                way.Add(new PointF((float)(mid[i].X + nx * m), (float)(mid[i].Y + ny * m)));
            }
            if (docked)
            {
                bool main = k == lanes / 2;
                double name = main ? .6 * random.NextDouble() : random.NextDouble(), length = 0;
                Trace(way, name, false);
                var last = way[way.Count - 1];
                var into = Dir(way[way.Count - 2], last);
                Segment(new PointF(last.X - into.X * 9, last.Y - into.Y * 9), new PointF(last.X - into.X * 3, last.Y - into.Y * 3), 0, 0, -1, 3.4, 0);
                for (int i = 1; i < way.Count; i++) length += Dist(way[i - 1], way[i]);
                if (main) Around(plate, side, last, Math.Abs(into.Y) > .5, length, (float)name);
                continue;
            }
            // Etwa die Hälfte endet vorher in einem Lötauge
            if (random.NextDouble() < .55) Cut(way, .35 + .6 * random.NextDouble());
            Trace(way, random.NextDouble(), true);
        }
    }

    static PointF Dir(PointF a, PointF b)
    {
        double x = b.X - a.X, y = b.Y - a.Y, l = Math.Sqrt(x * x + y * y);
        return new PointF((float)(x / l), (float)(y / l));
    }

    static double Dist(PointF a, PointF b) { double x = b.X - a.X, y = b.Y - a.Y; return Math.Sqrt(x * x + y * y); }

    static void Cut(List<PointF> way, double part)
    {
        double left = part * 900;      // sichtbarer Teil der Bahn
        for (int i = 1; i < way.Count; i++)
        {
            double l = Dist(way[i - 1], way[i]);
            if (left < l)
            {
                double t = Math.Max(left, Math.Min(24, l)) / l;
                way[i] = new PointF((float)(way[i - 1].X + (way[i].X - way[i - 1].X) * t), (float)(way[i - 1].Y + (way[i].Y - way[i - 1].Y) * t));
                way.RemoveRange(i + 1, way.Count - i - 1);
                return;
            }
            left -= l;
        }
    }

    void Trace(List<PointF> way, double id, bool ring)
    {
        double total = 0, at = 0;
        for (int i = 1; i < way.Count; i++) total += Dist(way[i - 1], way[i]);
        bool back = id > .6;           // ein Teil der Signale läuft zum Logo hin
        for (int i = 1; i < way.Count; i++)
        {
            double l = Dist(way[i - 1], way[i]);
            Segment(way[i - 1], way[i], back ? total - at : at, back ? -1 : 1, (float)id, Line, ring && i == way.Count - 1 ? Pad : 0);
            at += l;
        }
        if (ring) Ring(way[way.Count - 1], back ? 0 : total, (float)id);
    }

    void Chip(double[] c, int side)
    {
        double x = side * c[0], y = c[1], a = c[2], b = c[3]; int pins = (int)c[4];
        var p = new[] { new PointF((float)(x - a), (float)(y - b)), new PointF((float)(x + a), (float)(y - b)), new PointF((float)(x + a), (float)(y + b)), new PointF((float)(x - a), (float)(y + b)) };
        for (int i = 0; i < 4; i++) Segment(p[i], p[(i + 1) % 4], 0, 0, -1, Line, 0);
        for (int i = 0; i < pins; i++)
        {
            float px = (float)(x - a + 2 * a * (i + .5) / pins);
            Segment(new PointF(px, (float)(y - b - 3)), new PointF(px, (float)(y - b - 10)), 0, 0, -1, 3, 0);
            Segment(new PointF(px, (float)(y + b + 3)), new PointF(px, (float)(y + b + 10)), 0, 0, -1, 3, 0);
        }
        Ring(new PointF((float)(x - a + 11), (float)(y - b + 11)), 0, -1);
    }

    void Put(int x, int y, double cover, double way, float id, float pad)
    {
        int i = 4 * ((h - 1 - y) * w + x);
        if (cover <= data[i]) return;
        data[i] = (float)Math.Min(1, cover); data[i + 1] = (float)way; data[i + 2] = id; data[i + 3] = pad;
    }

    void Segment(PointF from, PointF to, double way, double step, float id, double width, double stop)
    {
        double ax = cx + from.X * s, ay = cy + from.Y * s, bx = cx + to.X * s, by = cy + to.Y * s;
        double dx = bx - ax, dy = by - ay, l = Math.Sqrt(dx * dx + dy * dy), half = Math.Max(.6, width * s / 2);
        if (l < 1e-6) return;
        dx /= l; dy /= l; stop *= s;
        int x0 = Math.Max(0, (int)(Math.Min(ax, bx) - half - 1)), x1 = Math.Min(w - 1, (int)(Math.Max(ax, bx) + half + 1));
        int y0 = Math.Max(0, (int)(Math.Min(ay, by) - half - 1)), y1 = Math.Min(h - 1, (int)(Math.Max(ay, by) + half + 1));
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                double px = x + .5 - ax, py = y + .5 - ay, t = Math.Max(0, Math.Min(l - stop, px * dx + py * dy));
                double ex = px - dx * t, ey = py - dy * t, c = half + .5 - Math.Sqrt(ex * ex + ey * ey);
                if (c > 0) Put(x, y, c, way + step * t / s, id, 0);
            }
    }

    void Ring(PointF at, double way, float id)
    {
        double ax = cx + at.X * s, ay = cy + at.Y * s, r = Pad * s, half = Math.Max(.6, Line * s / 2);
        for (int y = Math.Max(0, (int)(ay - r - 2)); y <= Math.Min(h - 1, (int)(ay + r + 2)); y++)
            for (int x = Math.Max(0, (int)(ax - r - 2)); x <= Math.Min(w - 1, (int)(ax + r + 2)); x++)
            {
                double c = half + .5 - Math.Abs(Math.Sqrt((x + .5 - ax) * (x + .5 - ax) + (y + .5 - ay) * (y + .5 - ay)) - r);
                if (c > 0) Put(x, y, c, way, id, 1);
            }
    }
}

// Glas unter den Symbolgruppen. Je Bildpunkt: Fläche, Kante, Lichtkante oben
static class Plates
{
    // Etwas größer als die Rasterfelder, aber nie über den Rand
    public static List<Rectangle> Fit(IEnumerable<Rectangle> groups, Rectangle area, double cy, float unit)
    {
        var list = new List<Rectangle>();
        foreach (var g in groups)
        {
            if (!area.Contains(g.X + g.Width / 2, g.Y + g.Height / 2)) continue;
            var r = Order.Plate(g);
            r = Rectangle.Intersect(r, Rectangle.Inflate(area, -4, -4));
            r.Offset(-area.X, -area.Y);
            // Vor dem Logo und bei sehr großen Gruppen gibt es kein Glas
            var logo = new Rectangle((int)(area.Width / 2 - 250 * unit), (int)(cy - 250 * unit), (int)(500 * unit), (int)(560 * unit));
            if (r.IntersectsWith(logo) || r.Width > .45 * area.Width || r.Width < 20 || r.Height < 20) continue;
            list.Add(r);
        }
        return list;
    }

    public static int Texture(int w, int h, IList<Rectangle> plates, float radius, bool cut)
    {
        var data = new float[4 * w * h];
        foreach (var r in plates)
        {
            double cx = r.X + r.Width / 2.0, cy = r.Y + r.Height / 2.0, hw = r.Width / 2.0, hh = r.Height / 2.0;
            for (int y = Math.Max(0, r.Y - 2); y < Math.Min(h, r.Bottom + 2); y++)
                for (int x = Math.Max(0, r.X - 2); x < Math.Min(w, r.Right + 2); x++)
                {
                    double px = Math.Abs(x + .5 - cx), py = Math.Abs(y + .5 - cy), d;
                    if (cut) d = Math.Max(Math.Max(px - hw, py - hh), (px + py - hw - hh + radius) * .7071);
                    else { double qx = px - hw + radius, qy = py - hh + radius; d = Math.Min(Math.Max(qx, qy), 0) + Math.Sqrt(Math.Pow(Math.Max(qx, 0), 2) + Math.Pow(Math.Max(qy, 0), 2)) - radius; }
                    double fill = Math.Max(0, Math.Min(1, .5 - d)), edge = Math.Max(0, Math.Min(1, 1.0 - Math.Abs(d + .5)));
                    int i = 4 * ((h - 1 - y) * w + x);
                    data[i] = (float)Math.Max(data[i], fill); data[i + 1] = (float)Math.Max(data[i + 1], edge);
                    data[i + 2] = (float)Math.Max(0, 1 - (y - r.Y) / 48.0);
                }
        }
        var pin = GCHandle.Alloc(data, GCHandleType.Pinned);
        try { return GL.Texture(0x881A, w, h, 0x1908, 0x1406, pin.AddrOfPinnedObject(), 0x2600); } finally { pin.Free(); }
    }
}

// 64 Zeichen in einer Reihe, genau so groß wie später am Bildschirm
static class Glyphs
{
    const string Signs = "0123456789ABCDEF{}[]()<>/\\;:=+*&|!?#$%^~_@ｱｲｳｴｵｶｷｸｹｺﾊﾋﾌﾍﾎﾗﾘﾙﾚﾛﾜﾝ";

    public static int Texture(int w, int h)
    {
        using (var b = new Bitmap(w * 64, h, PixelFormat.Format32bppRgb))
        {
            using (var g = Graphics.FromImage(b))
            using (var latin = new Font(Mono(), h * .72f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var kana = new Font("MS Gothic", h * .72f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var f = new StringFormat(StringFormat.GenericTypographic) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                for (int i = 0; i < Signs.Length && i < 64; i++)
                {
                    g.SetClip(new Rectangle(i * w, 0, w, h));
                    g.DrawString(Signs[i].ToString(), Signs[i] > 255 ? kana : latin, Brushes.White, new RectangleF(i * w - w, 0, 3 * w, h), f);
                }
            }
            var d = b.LockBits(new Rectangle(0, 0, b.Width, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppRgb);
            try { return GL.Texture(0x8058, b.Width, h, 0x80E1, 0x1401, d.Scan0, 0x2600); } finally { b.UnlockBits(d); }
        }
    }

    // Erste vorhandene Schrift aus den Tokens
    static string Mono()
    {
        using (var all = new InstalledFontCollection())
        {
            var have = new HashSet<string>(all.Families.Select(x => x.Name));
            return new[] { "Cascadia Mono", "Consolas" }.FirstOrDefault(have.Contains) ?? "Courier New";
        }
    }
}
