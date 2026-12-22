# C3yPTaX Design System: WinForms-Beispiel
#
# Zeigt den Glas-Look in einem nativen Windows-Fenster: ruhende Lichtfelder, schwebende Seitenleiste,
# Glaskarten, runde Buttons und gleitende Markierungen, dazu Fokus, Fehler und Erfolg.
# Gedacht als Vorlage, nicht als fertige Bibliothek.
#
# Start unter Windows mit Windows PowerShell 5.1:
#   powershell -ExecutionPolicy Bypass -File .\examples\winforms-demo.ps1

Add-Type -AssemblyName System.Windows.Forms, System.Drawing
. "$PSScriptRoot\..\tokens\c3-theme.ps1"

Add-Type -ReferencedAssemblies System.Windows.Forms, System.Drawing, System.Core -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C3Demo
{
    // Werte aus c3-theme.ps1, einmal beim Start gesetzt
    public static class Theme
    {
        public static float Scale = 1;
        public static Color Canvas, LightAccent, LightSecondary, LightBase;
        public static Color Panel, Control, Active, Line, Edge, EdgeLow, Field, SwitchTrack;
        public static Color Text, TextSecondary, TextMuted, TextDisabled, OnAccent;
        public static Color Accent, AccentHover, AccentPressed, AccentText, Focus, BorderControl;
        public static Color ControlHover, ControlPressed, Disabled, Success, Warning, Danger;
        public static Font Body, Label, Caption, Heading, Display;
        public static bool Lights = true;
        public static int RadiusPanel, RadiusItem, RadiusButton;
        public static int Instant, Fast, Normal, Glide, Loop;
        public static double[] Standard, Liquid, Linear;

        public static int S(double px) { return (int)Math.Round(px * Scale); }

        // Farbe mit Deckkraft auf eine deckende Farbe legen
        public static Color Over(Color top, Color bottom)
        {
            double a = top.A / 255.0;
            return Color.FromArgb((int)Math.Round(top.R * a + bottom.R * (1 - a)),
                (int)Math.Round(top.G * a + bottom.G * (1 - a)), (int)Math.Round(top.B * a + bottom.B * (1 - a)));
        }

        public static Color Tone(string tone)
        {
            return tone == "text" ? Text : tone == "secondary" ? TextSecondary : tone == "ok" ? Success : tone == "warn" ? Warning : tone == "error" ? Danger : TextMuted;
        }
    }

    public static class Native
    {
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        // Muss vor dem ersten Fenster laufen, sonst vergrößert Windows das Fenster nur als Bild
        public static void EnableDpi() { SetProcessDPIAware(); }

        // Dunkle native Titelleiste, unter Windows 11 zusätzlich in der angegebenen Farbe
        public static void DarkTitleBar(Form f, Color caption)
        {
            int on = 1;
            DwmSetWindowAttribute(f.Handle, 20, ref on, 4);
            int colorRef = caption.R | (caption.G << 8) | (caption.B << 16);
            DwmSetWindowAttribute(f.Handle, 35, ref colorRef, 4);
        }
    }

    // Alle Animationen laufen über einen gemeinsamen Timer, der sich selbst stoppt
    public static class Motion
    {
        // Windows-Einstellung "Animationseffekte". Aus bedeutet: keine Übergänge.
        public static bool Enabled = SystemInformation.UIEffectsEnabled;

        class Item { public object Key; public int Ms; public double[] Easing; public Action<double> Step; public Stopwatch Watch; }
        static readonly List<Item> items = new List<Item>();
        static Timer timer;

        public static void Run(object key, int ms, double[] easing, Action<double> step)
        {
            items.RemoveAll(i => i.Key == key);
            if (!Enabled || ms <= 0) { step(1); return; }
            items.Add(new Item { Key = key, Ms = ms, Easing = easing, Step = step, Watch = Stopwatch.StartNew() });
            if (timer == null) { timer = new Timer { Interval = 15 }; timer.Tick += Tick; }
            timer.Start();
        }

        static void Tick(object sender, EventArgs e)
        {
            foreach (var i in items.ToArray())
            {
                var c = i.Key as Control;
                if (c != null && c.IsDisposed) { items.Remove(i); continue; }
                double t = Math.Min(1.0, i.Watch.Elapsed.TotalMilliseconds / i.Ms);
                if (t >= 1.0) items.Remove(i);
                i.Step(Ease(t, i.Easing));
            }
            if (items.Count == 0) timer.Stop();
        }

        // Kubische Bézierkurve wie in CSS. Anfang und Ende werden exakt getroffen.
        public static double Ease(double t, double[] p)
        {
            if (t <= 0) return 0;
            if (t >= 1) return 1;
            double lo = 0, hi = 1, s = t;
            for (int i = 0; i < 16; i++)
            {
                s = (lo + hi) / 2;
                double x = 3 * (1 - s) * (1 - s) * s * p[0] + 3 * (1 - s) * s * s * p[2] + s * s * s;
                if (x < t) lo = s; else hi = s;
            }
            return 3 * (1 - s) * (1 - s) * s * p[1] + 3 * (1 - s) * s * s * p[3] + s * s * s;
        }

        public static double Mix(double a, double b, double t) { return a + (b - a) * t; }

        public static Color Lerp(Color a, Color b, double t)
        {
            return Color.FromArgb((int)Math.Round(Mix(a.A, b.A, t)), (int)Math.Round(Mix(a.R, b.R, t)),
                (int)Math.Round(Mix(a.G, b.G, t)), (int)Math.Round(Mix(a.B, b.B, t)));
        }

        // Gleitende Markierung: Die Kante in Laufrichtung geht vor, die andere zieht nach
        public static void Slide(object key, float from0, float from1, float to0, float to1, Action<float, float> step)
        {
            bool forward = to0 > from0;
            Run(key, Theme.Glide, Theme.Linear, t =>
            {
                double lead = Ease(Math.Min(1, t * Theme.Glide / Theme.Normal), Theme.Liquid), trail = Ease(t, Theme.Liquid);
                step((float)Mix(from0, to0, forward ? trail : lead), (float)Mix(from1, to1, forward ? lead : trail));
            });
        }
    }

    public static class Draw
    {
        public static GraphicsPath Rounded(RectangleF r, float radius)
        {
            float d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));   // Radius.Full wird zur halben Höhe
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Fill(Graphics g, RectangleF r, float radius, Color c)
        {
            using (var p = Rounded(r, radius)) using (var b = new SolidBrush(c)) g.FillPath(b, p);
        }

        // Rahmen liegt vollständig innerhalb von r
        public static void Stroke(Graphics g, RectangleF r, float radius, Color c, float width)
        {
            r.Inflate(-width / 2, -width / 2);
            using (var p = Rounded(r, radius - width / 2)) using (var pen = new Pen(c, width)) g.DrawPath(pen, p);
        }

        // Glasfläche: Füllung, umlaufend eine leise Kante, oben eine Spur heller
        public static void Glass(Graphics g, RectangleF r, float radius)
        {
            float w = Math.Max(1, Theme.S(1));
            Fill(g, r, radius, Theme.Panel);
            r.Inflate(-w / 2, -w / 2);
            using (var p = Rounded(r, radius - w / 2))
            using (var b = new LinearGradientBrush(new RectangleF(r.X, r.Y - 1, r.Width, radius + 1), Theme.Edge, Theme.EdgeLow, 90f))
            using (var pen = new Pen(b, w))
            {
                b.WrapMode = WrapMode.TileFlipXY;
                var state = g.Save();
                g.SetClip(new RectangleF(r.X - w, r.Y - w, r.Width + 2 * w, radius + w));
                g.DrawPath(pen, p);
                g.Restore(state);
                g.SetClip(new RectangleF(r.X - w, r.Y - w, r.Width + 2 * w, radius + w), CombineMode.Exclude);
                using (var low = new Pen(Theme.EdgeLow, w)) g.DrawPath(low, p);
                g.Restore(state);
                g.ResetClip();
            }
        }

        public static void Dot(Graphics g, float x, float centerY, Color c)
        {
            float d = Theme.S(8);
            using (var b = new SolidBrush(c)) g.FillEllipse(b, x, centerY - d / 2, d, d);
        }

        public static void Text(Graphics g, string text, Font font, Rectangle r, Color c, TextFormatFlags align)
        {
            TextRenderer.DrawText(g, text, font, r, c, align | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }

        // Text senkrecht so ausrichten, dass die Großbuchstaben genau in der Mitte stehen.
        // VerticalCenter rechnet die Unterlängen mit, der Text säße dann etwa 1 px zu tief.
        // baseline: Texte verschiedener Größe in einer Zeile stehen auf der Grundlinie dieser Schrift.
        public static void Middle(Graphics g, string text, Font font, Rectangle r, Color c, TextFormatFlags align, Font baseline = null)
        {
            if (string.IsNullOrEmpty(text)) return;
            var line = Ink(baseline ?? font);
            int bottom = (int)Math.Round(r.Y + (r.Height + line.Y - line.X) / 2.0, MidpointRounding.AwayFromZero);
            Text(g, text, font, new Rectangle(r.X, bottom - Ink(font).Y, r.Width, font.Height + Theme.S(2)), c, align | TextFormatFlags.SingleLine);
        }

        static readonly Dictionary<Font, Point> inks = new Dictionary<Font, Point>();

        // Oberste und unterste Pixelzeile eines H, einmal pro Schrift gemessen. Schriftmaße allein sind zu ungenau.
        static Point Ink(Font font)
        {
            Point ink;
            if (inks.TryGetValue(font, out ink)) return ink;
            using (var b = new Bitmap(font.Height * 2, font.Height * 2, PixelFormat.Format32bppRgb))
            {
                using (var g = Graphics.FromImage(b)) { g.Clear(Color.Black); Text(g, "H", font, new Rectangle(0, 0, b.Width, b.Height), Color.White, TextFormatFlags.Left); }
                int top = -1, bottom = 0;
                for (int y = 0; y < b.Height; y++)
                    for (int x = 0; x < b.Width; x++)
                        if (b.GetPixel(x, y).G > 110) { if (top < 0) top = y; bottom = y + 1; break; }
                return inks[font] = new Point(Math.Max(0, top), bottom);
            }
        }

        // Symbole im 16er-Raster, gleiche Formen wie in der Web-Vorschau
        public static void Icon(Graphics g, string name, float x, float y, Color c)
        {
            var state = g.Save();
            g.TranslateTransform(x, y);
            g.ScaleTransform(Theme.Scale, Theme.Scale);
            using (var pen = new Pen(c, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                if (name == "grid")
                    foreach (var q in new[] { new PointF(2, 2), new PointF(9, 2), new PointF(2, 9), new PointF(9, 9) })
                        g.DrawRectangle(pen, q.X, q.Y, 5, 5);
                else if (name == "device")
                {
                    using (var p = Rounded(new RectangleF(4, 4, 8, 8), 1.5f)) g.DrawPath(pen, p);
                    foreach (float v in new[] { 6f, 10f })
                    {
                        g.DrawLine(pen, v, 1.5f, v, 4); g.DrawLine(pen, v, 12, v, 14.5f);
                        g.DrawLine(pen, 1.5f, v, 4, v); g.DrawLine(pen, 12, v, 14.5f, v);
                    }
                }
                else if (name == "settings")
                {
                    g.DrawEllipse(pen, 5.75f, 5.75f, 4.5f, 4.5f);
                    for (int i = 0; i < 8; i++)
                    {
                        double a = i * Math.PI / 4;
                        float cx = (float)Math.Cos(a), cy = (float)Math.Sin(a);
                        g.DrawLine(pen, 8 + 4.5f * cx, 8 + 4.5f * cy, 8 + 6.4f * cx, 8 + 6.4f * cy);
                    }
                }
                else if (name == "error")
                {
                    g.DrawEllipse(pen, 2, 2, 12, 12); g.DrawLine(pen, 6, 6, 10, 10); g.DrawLine(pen, 10, 6, 6, 10);
                }
                else if (name == "ok")
                {
                    g.DrawEllipse(pen, 2, 2, 12, 12);
                    g.DrawLines(pen, new[] { new PointF(5.5f, 8.2f), new PointF(7.3f, 10), new PointF(10.5f, 6.4f) });
                }
            }
            g.Restore(state);
        }
    }

    // Fenster mit drei ruhenden Lichtfeldern. Lage und Auslauf wie c3-lights in c3-ui.css.
    public class C3Window : Form
    {
        static readonly double[] Falloff = { 1, .93, .77, .57, .38, .22, .10, .03, 0 };
        Bitmap lights;

        public C3Window()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        // Mittlere Farbe der obersten Zeile, damit die native Titelleiste ohne Kante anschließt
        public static Color TopColor(int w, int h)
        {
            if (!Theme.Lights) return Theme.Canvas;
            using (var b = Render(w, h))
            {
                long r = 0, g = 0, bl = 0;
                for (int x = 0; x < w; x++) { var c = b.GetPixel(x, 0); r += c.R; g += c.G; bl += c.B; }
                return Color.FromArgb((int)(r / w), (int)(g / w), (int)(bl / w));
            }
        }

        static double Strength(double x, double y, double cx, double cy, double rx, double ry)
        {
            double dx = (x - cx) / rx, dy = (y - cy) / ry, d = Math.Sqrt(dx * dx + dy * dy) / .12;
            int i = (int)d;
            return i >= 8 ? 0 : Falloff[i] + (Falloff[i + 1] - Falloff[i]) * (d - i);
        }

        static Bitmap Render(int w, int h)
        {
            var bmp = new Bitmap(w, h, PixelFormat.Format32bppRgb);
            var data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, bmp.PixelFormat);
            double m = Math.Max(w, h);
            var from = Theme.Canvas;
            Parallel.For(0, h, y =>
            {
                var row = new int[w];
                uint seed = (uint)(y + 1) * 2654435761u;
                for (int x = 0; x < w; x++)
                {
                    double r = from.R, g = from.G, b = from.B;
                    Blend(ref r, ref g, ref b, Theme.LightBase, Strength(x, y, .60 * w, 1.24 * h, m, .6 * m));
                    Blend(ref r, ref g, ref b, Theme.LightSecondary, Strength(x, y, 1.08 * w, .18 * h, .8 * m, .7 * m));
                    Blend(ref r, ref g, ref b, Theme.LightAccent, Strength(x, y, .08 * w, -.16 * h, .9 * m, .7 * m));
                    seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5;
                    double n = seed / 4294967296.0;   // feines Rauschen statt Rundung, sonst entstehen Streifen
                    row[x] = (int)(r + n) << 16 | (int)(g + n) << 8 | (int)(b + n);
                }
                Marshal.Copy(row, 0, data.Scan0 + y * data.Stride, w);
            });
            bmp.UnlockBits(data);
            return bmp;
        }

        static void Blend(ref double r, ref double g, ref double b, Color c, double strength)
        {
            double a = c.A / 255.0 * strength;
            r += (c.R - r) * a; g += (c.G - g) * a; b += (c.B - b) * a;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (ClientSize.Width < 1 || ClientSize.Height < 1) return;
            if (!Theme.Lights) { base.OnPaintBackground(e); return; }
            if (lights == null || lights.Size != ClientSize)
            {
                if (lights != null) lights.Dispose();
                lights = Render(ClientSize.Width, ClientSize.Height);
            }
            e.Graphics.DrawImageUnscaled(lights, 0, 0);
        }

        protected override void Dispose(bool disposing) { if (disposing && lights != null) lights.Dispose(); base.Dispose(disposing); }
    }

    // Durchscheinender Bereich ohne eigene Fläche
    public class C3Page : Panel
    {
        public C3Page()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }
    }

    // Beschriftung. Die Mitte des Rechtecks ist die Mitte der Großbuchstaben.
    public class C3Text : C3Page
    {
        public string Tone = "text";
        public C3Text() { AccessibleRole = AccessibleRole.StaticText; }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); AccessibleName = Text; Invalidate(); }
        protected override void OnPaint(PaintEventArgs e) { Draw.Middle(e.Graphics, Text, Font, ClientRectangle, Theme.Tone(Tone), TextFormatFlags.Left); }
    }

    // Überblendet beim Seitenwechsel von der alten zur neuen Seite
    public class C3Fade : Control
    {
        Bitmap from, to;
        double amount;

        C3Fade()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.Opaque, true);
            TabStop = false;
        }

        static Bitmap Shot(Control c)
        {
            var b = new Bitmap(c.Width, c.Height, PixelFormat.Format32bppPArgb);
            c.DrawToBitmap(b, new Rectangle(0, 0, b.Width, b.Height));
            return b;
        }

        public static void Run(Control oldPage, Control newPage)
        {
            if (!Motion.Enabled || oldPage.Width < 1 || oldPage.Height < 1) { newPage.Visible = true; oldPage.Visible = false; return; }
            var host = oldPage.Parent;
            // Läuft noch eine Blende, wird sie durch die neue ersetzt
            foreach (var running in new List<Control>(OfType(host))) running.Dispose();
            var f = new C3Fade { Bounds = oldPage.Bounds, Anchor = oldPage.Anchor, from = Shot(oldPage) };
            host.Controls.Add(f);
            f.BringToFront();
            f.Update();
            newPage.Visible = true; oldPage.Visible = false;
            f.to = Shot(newPage);
            Motion.Run(f, Theme.Normal, Theme.Standard, t => { f.amount = t; if (t >= 1) f.Dispose(); else f.Invalidate(); });
        }

        static IEnumerable<Control> OfType(Control host) { foreach (Control c in host.Controls) if (c is C3Fade) yield return c; }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.DrawImageUnscaled(from, 0, 0);
            if (to == null || amount <= 0) return;
            using (var a = new ImageAttributes())
            {
                a.SetColorMatrix(new ColorMatrix { Matrix33 = (float)amount });
                e.Graphics.DrawImage(to, new Rectangle(0, 0, to.Width, to.Height), 0, 0, to.Width, to.Height, GraphicsUnit.Pixel, a);
            }
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing) { if (from != null) from.Dispose(); if (to != null) to.Dispose(); }
        }
    }

    public class C3Card : C3Page
    {
        public string Title = "";

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            Draw.Glass(e.Graphics, new RectangleF(0, 0, Width, Height), Theme.RadiusPanel);
            Draw.Middle(e.Graphics, Title, Theme.Heading, new Rectangle(Theme.S(16), 0, Width - Theme.S(32), Theme.S(48)), Theme.Text, TextFormatFlags.Left);
        }
    }

    // Kennzahlen in einer Karte, durch Linien getrennt
    public class C3Stats : C3Card
    {
        readonly List<string[]> stats = new List<string[]>();
        public void Add(string label, string value, string meta, string tone) { stats.Add(new[] { label, value, meta, tone }); }
        public void Update(int index, string value) { stats[index][1] = value; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int pad = Theme.S(16), w = (Width - pad) / Math.Max(1, stats.Count);
            for (int i = 0; i < stats.Count; i++)
            {
                int x = pad + i * w;
                var s = stats[i];
                if (i > 0) using (var b = new SolidBrush(Theme.Line)) e.Graphics.FillRectangle(b, x - pad, pad, Theme.S(1), Height - 2 * pad);
                Draw.Middle(e.Graphics, s[0], Theme.Caption, new Rectangle(x, Theme.S(14), w - pad, Theme.S(16)), Theme.TextMuted, TextFormatFlags.Left);
                Draw.Middle(e.Graphics, s[1], Theme.Heading, new Rectangle(x, Theme.S(32), w - pad, Theme.S(24)), Theme.Text, TextFormatFlags.Left);
                Draw.Middle(e.Graphics, s[2], Theme.Caption, new Rectangle(x, Theme.S(58), w - pad, Theme.S(16)), Theme.Tone(s[3]), TextFormatFlags.Left);
            }
        }
    }

    // Karte mit Titel und Zeilen: Name, Status mit Punkt, rechts ein Wert
    public class C3List : C3Card
    {
        readonly List<string[]> rows = new List<string[]>();
        double glow;
        public int Limit = 6;

        public void Add(string name, string status, string tone, string value) { rows.Add(new[] { name, status, tone, value }); Invalidate(); }

        // Neue Zeile oben einfügen. Sie leuchtet kurz auf und klingt aus.
        public void Prepend(string name, string status, string tone, string value)
        {
            rows.Insert(0, new[] { name, status, tone, value });
            if (rows.Count > Limit) rows.RemoveRange(Limit, rows.Count - Limit);
            Motion.Run(this, Theme.Loop, Theme.Standard, t => { glow = 1 - t; Invalidate(); });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            int pad = Theme.S(16), rowH = Theme.S(40), top = Theme.S(48), inner = Width - 2 * pad;
            int nameW = (int)(inner * .40), statusW = (int)(inner * .34);
            for (int i = 0; i < rows.Count; i++)
            {
                int y = top + i * rowH;
                var r = rows[i];
                if (i == 0 && glow > 0)
                    Draw.Fill(g, new RectangleF(Theme.S(8), y + 1, Width - Theme.S(16), rowH - 1), Theme.RadiusItem,
                        Color.FromArgb((int)(Theme.Active.A * glow), Theme.Active));
                using (var b = new SolidBrush(Theme.Line)) g.FillRectangle(b, pad, y, inner, Theme.S(1));
                // Lange Namen brechen um, statt abgeschnitten zu werden
                var nameBox = new Rectangle(pad, y, nameW - Theme.S(8), rowH);
                var wrap = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl;
                if (TextRenderer.MeasureText(g, r[0], Theme.Label, Size.Empty, TextFormatFlags.NoPadding).Width <= nameBox.Width)
                    Draw.Middle(g, r[0], Theme.Label, nameBox, Theme.Text, TextFormatFlags.Left);
                else
                {
                    int h = TextRenderer.MeasureText(g, r[0], Theme.Label, nameBox.Size, wrap | TextFormatFlags.NoPadding).Height;
                    Draw.Text(g, r[0], Theme.Label, new Rectangle(pad, y + (rowH - h) / 2, nameBox.Width, h), Theme.Text, wrap);
                }
                Draw.Dot(g, pad + nameW, y + rowH / 2f, Theme.Tone(r[2]));
                Draw.Middle(g, r[1], Theme.Caption, new Rectangle(pad + nameW + Theme.S(16), y, statusW, rowH), Theme.TextSecondary, TextFormatFlags.Left, Theme.Label);
                Draw.Middle(g, r[3], Theme.Caption, new Rectangle(pad, y, inner, rowH), Theme.TextMuted, TextFormatFlags.Right, Theme.Label);
            }
        }
    }

    // Basis für bedienbare Elemente. Rundherum bleiben 4 px für den Fokusring mit 2 px Abstand.
    public abstract class C3Interactive : Control
    {
        protected bool Hovered, Armed;
        protected static int Ring { get { return Theme.S(4); } }

        protected C3Interactive()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.StandardDoubleClick, false);   // schnelle Klicks zählen einzeln
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        // Sichtbare Fläche setzen, der Platz für den Ring kommt außen dazu
        public void Place(int x, int y, int w, int h) { SetBounds(x - Ring, y - Ring, w + 2 * Ring, h + 2 * Ring); }

        protected RectangleF Face { get { return new RectangleF(Ring, Ring, Width - 2 * Ring, Height - 2 * Ring); } }

        protected void PaintRing(Graphics g, RectangleF r, float radius)
        {
            if (!Focused || !ShowFocusCues) return;
            r.Inflate(Ring, Ring);
            Draw.Stroke(g, r, radius + Ring, Theme.Focus, Theme.S(2));
        }

        protected virtual void StateChanged() { Invalidate(); }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); Hovered = true; StateChanged(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); Hovered = false; StateChanged(); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            Focus(); Armed = true; StateChanged();
        }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); Armed = false; StateChanged(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Armed = false; StateChanged(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Armed = false; StateChanged(); }
        protected override void OnChangeUICues(UICuesEventArgs e) { base.OnChangeUICues(e); Invalidate(); }

        // Nur die linke Taste löst aus. Control meldet sonst auch Rechtsklicks als Click.
        protected override void OnClick(EventArgs e)
        {
            var m = e as MouseEventArgs;
            if (m == null || m.Button == MouseButtons.Left) base.OnClick(e);
        }

        static bool IsTrigger(KeyEventArgs e) { return e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter; }
        protected override void OnKeyDown(KeyEventArgs e) { base.OnKeyDown(e); if (IsTrigger(e) && !Armed) { Armed = true; StateChanged(); } }
        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            if (!IsTrigger(e) || !Armed) return;
            Armed = false; StateChanged();
            OnClick(EventArgs.Empty);
        }
        public void PerformClick() { if (Enabled) OnClick(EventArgs.Empty); }
    }

    public class C3Button : C3Interactive
    {
        public bool Primary;
        Color current, target;

        public C3Button() { AccessibleRole = AccessibleRole.PushButton; }

        Color Wanted
        {
            get
            {
                if (!Enabled) return Theme.Disabled;
                if (Armed) return Primary ? Theme.AccentPressed : Theme.ControlPressed;
                if (Hovered) return Primary ? Theme.AccentHover : Theme.ControlHover;
                return Primary ? Theme.Accent : Theme.Control;
            }
        }

        protected override void OnCreateControl() { base.OnCreateControl(); current = target = Wanted; }

        protected override void StateChanged()
        {
            var from = current;
            var to = Wanted;
            if (to == target) return;
            target = to;
            Motion.Run(this, !Enabled ? 0 : Armed ? Theme.Instant : Theme.Fast, Theme.Standard,
                t => { current = Motion.Lerp(from, to, t); Invalidate(); });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            Draw.Fill(g, Face, Theme.RadiusButton, current);
            if (!Primary && Enabled) Draw.Stroke(g, Face, Theme.RadiusButton, Theme.Line, Theme.S(1));
            PaintRing(g, Face, Math.Min(Theme.RadiusButton, Face.Height / 2));
            Draw.Middle(g, Text, Theme.Label, ClientRectangle, !Enabled ? Theme.TextDisabled : Primary ? Theme.OnAccent : Theme.Text,
                TextFormatFlags.HorizontalCenter);
        }
    }

    // Schalter: Der Knopf streckt sich unterwegs
    public class C3Switch : C3Interactive
    {
        bool on;
        float left, right;   // Kanten des Knopfs, 0 bis 1

        public C3Switch() { AccessibleRole = AccessibleRole.CheckButton; right = .5f; }

        public bool Checked
        {
            get { return on; }
            set
            {
                if (on == value) return;
                on = value;
                float a = on ? .5f : 0;
                if (IsHandleCreated) Motion.Slide(this, left, right, a, a + .5f, (l, r) => { left = l; right = r; Invalidate(); });
                else { left = a; right = a + .5f; }
            }
        }

        protected override void OnClick(EventArgs e)
        {
            var m = e as MouseEventArgs;
            if (m == null || m.Button == MouseButtons.Left) Checked = !Checked;
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            var f = Face;
            double pos = Math.Min(1, Math.Max(0, left + right - .5));
            Draw.Fill(g, f, f.Height, Motion.Lerp(Theme.SwitchTrack, Theme.Accent, pos));
            float gap = Theme.S(3), d = f.Height - 2 * gap, travel = f.Width - 2 * gap - d;
            float x0 = f.X + gap + travel * left * 2, x1 = f.X + gap + d + travel * (right - .5f) * 2;
            Draw.Fill(g, new RectangleF(x0, f.Y + gap, Math.Max(d, x1 - x0), d), d, Motion.Lerp(Theme.TextSecondary, Theme.OnAccent, pos));
            PaintRing(g, f, f.Height / 2);
        }
    }

    // Navigation mit gleitender Markierung. Pfeiltasten wechseln den Eintrag.
    public class C3Nav : C3Interactive
    {
        class Item { public string Text, Icon, Count = ""; public double Heat; }
        readonly List<Item> items = new List<Item>();
        int selected, hover = -1;
        float top, bottom;
        public event EventHandler SelectedChanged;

        public C3Nav() { AccessibleRole = AccessibleRole.PageTabList; }

        static int ItemH { get { return Theme.S(32); } }
        static int Step { get { return ItemH + Theme.S(4); } }
        public int Selected { get { return selected; } }
        public void Add(string text, string icon) { items.Add(new Item { Text = text, Icon = icon }); top = 0; bottom = ItemH; Announce(); }
        public void SetCount(int index, string count) { items[index].Count = count; Invalidate(); }

        void Announce() { AccessibleName = "Hauptnavigation, " + items[selected].Text; }

        public void Select(int index)
        {
            if (index < 0 || index >= items.Count || index == selected) return;
            selected = index;
            Announce();
            Motion.Slide(this, top, bottom, index * Step, index * Step + ItemH, (a, b) => { top = a; bottom = b; Invalidate(); });
            if (SelectedChanged != null) SelectedChanged(this, EventArgs.Empty);
        }

        int Hit(Point p)
        {
            int y = p.Y - Ring, i = y / Step;
            return y >= 0 && i < items.Count && y % Step < ItemH && p.X >= Ring && p.X < Width - Ring ? i : -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int h = Hit(e.Location);
            Cursor = h < 0 ? Cursors.Default : Cursors.Hand;
            SetHover(h);
        }
        protected override void OnMouseLeave(EventArgs e) { SetHover(-1); base.OnMouseLeave(e); }

        void SetHover(int index)
        {
            if (index == hover) return;
            Warm(hover, 0); Warm(index, 1);
            hover = index;
        }

        void Warm(int index, double to)
        {
            if (index < 0) return;
            var item = items[index];
            double from = item.Heat;
            Motion.Run(item, Theme.Fast, Theme.Standard, t => { item.Heat = Motion.Mix(from, to, t); Invalidate(); });
        }
        protected override void OnMouseClick(MouseEventArgs e) { base.OnMouseClick(e); if (e.Button == MouseButtons.Left) Select(Hit(e.Location)); }
        protected override bool IsInputKey(Keys k) { return k == Keys.Up || k == Keys.Down || base.IsInputKey(k); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Up) Select(selected - 1);
            if (e.KeyCode == Keys.Down) Select(selected + 1);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            float w = Width - 2 * Ring;
            Draw.Fill(g, new RectangleF(Ring, Ring + top, w, bottom - top), Theme.RadiusItem, Theme.Active);
            for (int i = 0; i < items.Count; i++)
            {
                var r = new Rectangle(Ring, Ring + i * Step, (int)w, ItemH);
                var item = items[i];
                // Anteil der Markierung über diesem Eintrag, so wechselt die Farbe mit der gleitenden Fläche
                double on = Math.Max(0, Math.Min(bottom, i * Step + ItemH) - Math.Max(top, i * Step)) / ItemH;
                if (item.Heat > 0) Draw.Fill(g, r, Theme.RadiusItem, Color.FromArgb((int)(Theme.Line.A * item.Heat * (1 - on)), Theme.Line));
                Draw.Icon(g, item.Icon, r.X + Theme.S(12), r.Y + (ItemH - Theme.S(16)) / 2, Motion.Lerp(Theme.TextMuted, Theme.AccentText, on));
                Draw.Middle(g, item.Text, Theme.Body, new Rectangle(r.X + Theme.S(40), r.Y, r.Width - Theme.S(40), r.Height),
                    Motion.Lerp(Theme.TextSecondary, Theme.Text, Math.Max(on, item.Heat)), TextFormatFlags.Left);
                if (item.Count != "")
                {
                    int cw = Math.Max(Theme.S(20), TextRenderer.MeasureText(g, item.Count, Theme.Caption, Size.Empty, TextFormatFlags.NoPadding).Width + Theme.S(12));
                    var c = new Rectangle(r.Right - Theme.S(12) - cw, r.Y + (ItemH - Theme.S(20)) / 2, cw, Theme.S(20));
                    Draw.Fill(g, c, c.Height, Theme.Line);
                    Draw.Middle(g, item.Count, Theme.Caption, c, Theme.TextSecondary, TextFormatFlags.HorizontalCenter, Theme.Body);
                }
            }
            PaintRing(g, new RectangleF(Ring, Ring + selected * Step, w, ItemH), Theme.RadiusItem);
        }
    }

    // Native TextBox in einem gezeichneten Rahmen
    public class C3Field : C3Page
    {
        class Input : TextBox
        {
            public string Placeholder = "";
            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                // WM_PAINT am Bildschirm, WM_PRINTCLIENT beim Überblenden der Seiten
                if (m.Msg != 0x000F && m.Msg != 0x0318 || TextLength > 0 || Placeholder == "") return;
                using (var g = m.Msg == 0x000F ? Graphics.FromHwnd(Handle) : Graphics.FromHdc(m.WParam))
                    TextRenderer.DrawText(g, Placeholder, Font, new Point(0, 0), Theme.TextMuted, BackColor, TextFormatFlags.NoPadding);
            }
        }

        readonly Input box = new Input();
        bool error, hover;
        Color border = Theme.BorderControl, target = Theme.BorderControl;
        public TextBox Box { get { return box; } }
        public string Placeholder { get { return box.Placeholder; } set { box.Placeholder = value; } }
        public bool Error { get { return error; } set { error = value; StateChanged(); } }

        void StateChanged()
        {
            var from = border;
            var to = error ? Theme.Danger : box.Focused ? Theme.Accent : hover ? Theme.TextMuted : Theme.BorderControl;
            Invalidate();
            if (to == target) return;
            target = to;
            Motion.Run(this, Theme.Fast, Theme.Standard, t => { border = Motion.Lerp(from, to, t); Invalidate(); });
        }

        public C3Field()
        {
            Cursor = Cursors.IBeam;
            box.BorderStyle = BorderStyle.None;
            box.BackColor = Theme.Field; box.ForeColor = Theme.Text; box.Font = Theme.Body;
            box.GotFocus += delegate { StateChanged(); };
            box.LostFocus += delegate { StateChanged(); };
            box.TextChanged += delegate { if (box.TextLength < 2) box.Invalidate(); };
            box.MouseEnter += delegate { hover = true; StateChanged(); };
            box.MouseLeave += delegate { hover = false; StateChanged(); };
            Controls.Add(box);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; StateChanged(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; StateChanged(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); box.Focus(); }
        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            box.SetBounds(Theme.S(12), (Height - box.Height) / 2, Width - Theme.S(24), box.Height);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            var r = new RectangleF(0, 0, Width, Height);
            Draw.Fill(g, r, Theme.RadiusItem, Theme.Field);
            Draw.Stroke(g, r, Theme.RadiusItem, border, Theme.S(box.Focused ? 2 : 1));
        }
    }

    // Hilfetext, Fehler oder Erfolg unter einem Feld. Status immer mit Symbol.
    public class C3Hint : C3Page
    {
        string tone = "";
        public void Show(string text, string newTone) { Text = text; tone = newTone; AccessibleName = text; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int x = tone == "" ? 0 : Theme.S(22);
            if (x > 0) Draw.Icon(g, tone, 0, (Height - Theme.S(16)) / 2, Theme.Tone(tone));
            Draw.Middle(g, Text, Theme.Caption, new Rectangle(x, 0, Width - x, Height), Theme.Tone(tone), TextFormatFlags.Left);
        }
    }

    // Statuspunkt mit Text, zum Beispiel unten in der Seitenleiste
    public class C3Status : C3Page
    {
        public string Tone = "ok", Info = "";
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Draw.Dot(e.Graphics, 0, Height / 2f, Theme.Tone(Tone));
            Draw.Middle(e.Graphics, Text, Theme.Caption, new Rectangle(Theme.S(16), 0, Width, Height), Theme.TextMuted, TextFormatFlags.Left);
            Draw.Middle(e.Graphics, Info, Theme.Caption, ClientRectangle, Theme.TextMuted, TextFormatFlags.Right);
        }
    }
}
'@

[C3Demo.Native]::EnableDpi()
[System.Windows.Forms.Application]::EnableVisualStyles()

# Maße gelten für 96 dpi und werden einmal mit der Skalierung des Systems verrechnet
$screen = [System.Drawing.Graphics]::FromHwnd([IntPtr]::Zero)
$scale = $screen.DpiX / 96
$screen.Dispose()
function S([double]$px) { return [int][Math]::Round($px * $scale) }

function New-C3Font([double]$pt, [bool]$semibold) {
    $family = if ($semibold) { "$($C3.Font.Family.Ui) Semibold" } else { $C3.Font.Family.Ui }
    return New-Object System.Drawing.Font($family, [single]($pt / 0.75 * $scale), [System.Drawing.FontStyle]::Regular, [System.Drawing.GraphicsUnit]::Pixel)
}

# Tokens an die Controls übergeben -----------------------------------------------

$T = [C3Demo.Theme]
$T::Scale = $scale
$T::Canvas = $C3.Color.Bg.Canvas
$T::LightAccent = $C3.Color.Light.Accent; $T::LightSecondary = $C3.Color.Light.Secondary; $T::LightBase = $C3.Color.Light.Base
$T::Panel = $C3.Color.Glass.Panel; $T::Control = $C3.Color.Glass.Control; $T::Active = $C3.Color.Glass.Active
$T::Line = $C3.Color.Glass.Line; $T::Edge = $C3.Color.Glass.Edge; $T::EdgeLow = $C3.Color.Glass.EdgeLow
# Die native TextBox braucht eine deckende Farbe: Feld auf Glas auf Hintergrund
$T::Field = $T::Over($C3.Color.Glass.Field, $T::Over($C3.Color.Glass.Panel, $C3.Color.Bg.Canvas))
$T::SwitchTrack = $C3.Color.Surface.ControlHover
$T::Text = $C3.Color.Text.Primary; $T::TextSecondary = $C3.Color.Text.Secondary; $T::TextMuted = $C3.Color.Text.Muted
$T::TextDisabled = $C3.Color.Text.Disabled; $T::OnAccent = $C3.Color.Text.OnAccent
$T::Accent = $C3.Color.Accent.Default; $T::AccentHover = $C3.Color.Accent.Hover; $T::AccentPressed = $C3.Color.Accent.Pressed
$T::AccentText = $C3.Color.Accent.Text; $T::Focus = $C3.Color.Border.Focus; $T::BorderControl = $C3.Color.Border.Control
$T::ControlHover = $C3.Color.Surface.ControlHover; $T::ControlPressed = $C3.Color.Surface.ControlPressed; $T::Disabled = $C3.Color.Surface.Disabled
$T::Success = $C3.Color.Status.Success; $T::Warning = $C3.Color.Status.Warning; $T::Danger = $C3.Color.Status.Danger
$T::Body = New-C3Font $C3.Font.StylePt.Body $false
$T::Label = New-C3Font $C3.Font.StylePt.Label $true
$T::Caption = New-C3Font $C3.Font.StylePt.Caption $false
$T::Heading = New-C3Font $C3.Font.StylePt.Heading $true
$T::Display = New-C3Font $C3.Font.StylePt.Display $true
$T::RadiusPanel = S $C3.Radius.Lg; $T::RadiusItem = S $C3.Radius.Sm; $T::RadiusButton = $C3.Radius.Control
$T::Instant = $C3.Motion.DurationMs.Instant; $T::Fast = $C3.Motion.DurationMs.Fast; $T::Normal = $C3.Motion.DurationMs.Normal
$T::Glide = $C3.Motion.DurationMs.Glide; $T::Loop = $C3.Motion.DurationMs.Loop
$T::Standard = $C3.Motion.Easing.Standard; $T::Liquid = $C3.Motion.Easing.Liquid; $T::Linear = $C3.Motion.Easing.Linear

# Sind die Transparenzeffekte in Windows aus, gelten deckende Flächen ohne Lichtfelder
$personalize = Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize' -ErrorAction SilentlyContinue
if ($personalize.EnableTransparency -eq 0) {
    $T::Lights = $false
    $T::Panel = $C3.Color.Surface.Card; $T::Control = $C3.Color.Surface.Control; $T::Field = $C3.Color.Surface.Input
    $T::Active = $C3.Color.Accent.Subtle; $T::Line = $C3.Color.Border.Subtle
    $T::Edge = $C3.Color.Border.Subtle; $T::EdgeLow = $C3.Color.Border.Subtle
}

function New-C3Text([string]$text, $font, [string]$tone, [int]$x, [int]$y, [int]$w, [int]$h) {
    $l = New-Object C3Demo.C3Text
    $l.Font = $font; $l.Tone = $tone; $l.Text = $text
    $l.SetBounds((S $x), (S $y), (S $w), (S $h))
    return $l
}

# Seite mit Titel und Untertitel. Alle Seiten liegen an derselben Stelle.
function New-C3Page([string]$title, [string]$sub) {
    $p = New-Object C3Demo.C3Page
    $p.SetBounds((S 240), 0, (S 660), (S 492))
    $p.Anchor = 'Top, Bottom, Left, Right'
    $p.Controls.Add((New-C3Text $title $T::Display 'text' 0 16 644 28))
    $p.Controls.Add((New-C3Text $sub $T::Body 'secondary' 0 44 644 20))
    return $p
}

# Fenster ----------------------------------------------------------------------

$form = New-Object C3Demo.C3Window
$form.Text = 'C3 Manager'
$form.AutoScaleMode = 'None'; $form.SizeGripStyle = 'Hide'
$form.ClientSize = New-Object System.Drawing.Size((S 900), (S 492))
$form.StartPosition = 'CenterScreen'
$form.BackColor = $T::Canvas
$form.ForeColor = $T::Text
$form.Font = $T::Body
$iconPath = Join-Path $PSScriptRoot '..\assets\icon\c3yptax.ico'
if (Test-Path $iconPath) { $form.Icon = New-Object System.Drawing.Icon($iconPath) }
$caption = [C3Demo.C3Window]::TopColor((S 900), (S 492))
$form.Add_HandleCreated({ [C3Demo.Native]::DarkTitleBar($form, $caption) })

# Seitenleiste. Logo, Symbole, Überschrift und Status beginnen auf derselben Linie.
$side = New-Object C3Demo.C3Card
$side.SetBounds((S 16), (S 16), (S $C3.Size.Sidebar), (S 460))
$side.Anchor = 'Top, Bottom, Left'
$logo = New-Object System.Windows.Forms.PictureBox
$logo.SetBounds((S 20), (S 16), (S 32), (S 32))
$logo.BackColor = [System.Drawing.Color]::Transparent
$logoPath = Join-Path $PSScriptRoot '..\assets\icon\c3yptax-icon-128.png'
if (Test-Path $logoPath) {
    # Einmal in bester Qualität auf die Zielgröße bringen, sonst wirkt das Logo ausgefranst
    $source = [System.Drawing.Image]::FromFile((Resolve-Path $logoPath))
    $small = New-Object System.Drawing.Bitmap $logo.Width, $logo.Height
    $g = [System.Drawing.Graphics]::FromImage($small)
    $g.InterpolationMode = 'HighQualityBicubic'; $g.PixelOffsetMode = 'HighQuality'
    $g.DrawImage($source, 0, 0, $small.Width, $small.Height)
    $g.Dispose(); $source.Dispose()
    $logo.Image = $small
}
$side.Controls.Add($logo)
$side.Controls.Add((New-C3Text 'C3 Manager' $T::Heading 'text' 64 16 120 32))
$side.Controls.Add((New-C3Text 'Anwendung' $T::Caption '' 20 64 160 16))

$nav = New-Object C3Demo.C3Nav
$nav.Add('Übersicht', 'grid'); $nav.Add('Geräte', 'device'); $nav.Add('Einstellungen', 'settings')
$nav.SetCount(0, '6')
$nav.Place((S 8), (S 88), (S 184), (S 104))
$side.Controls.Add($nav)

$status = New-Object C3Demo.C3Status
$status.Text = 'Verbunden'; $status.Info = 'Version 2.0'
$status.SetBounds((S 20), (S 424), (S 160), (S 20)); $status.Anchor = 'Bottom, Left'
$side.Controls.Add($status)

# Übersicht
$pageHome = New-C3Page 'Übersicht' 'Profile, Geräte und letzte Aktivitäten'
$stats = New-Object C3Demo.C3Stats
$stats.Add('Profile', '6', '1 Entwurf', '')
$stats.Add('Verbundene Geräte', '1 von 3', 'Controller A aktiv', '')
$stats.Add('Letzte Synchronisierung', '09:42', 'Erfolgreich', 'ok')
$stats.SetBounds(0, (S 80), (S 644), (S 88)); $stats.Anchor = 'Top, Left, Right'
$pageHome.Controls.Add($stats)

$list = New-Object C3Demo.C3List
$list.Title = 'Zuletzt geändert'
$list.Add('Standardprofil', 'Verbunden', 'ok', 'Heute, 09:42')
$list.Add('Präzision', 'Getrennt', '', 'Gestern, 18:10')
$list.Add('Streaming', 'Firmware veraltet', 'warn', '12. Nov.')
$list.Add('Testlauf', 'Entwurf', '', '8. Nov.')
$list.Add('Aufnahme', 'Getrennt', '', '5. Nov.')
$list.Add('Schreibtisch', 'Getrennt', '', '2. Nov.')
$list.SetBounds(0, (S 180), (S 356), (S 296)); $list.Anchor = 'Top, Left, Right'
$pageHome.Controls.Add($list)

$card = New-Object C3Demo.C3Card
$card.Title = 'Neues Profil'
$card.SetBounds((S 368), (S 180), (S 276), (S 192)); $card.Anchor = 'Top, Right'
$card.Controls.Add((New-C3Text 'Profilname' $T::Label 'secondary' 16 48 244 18))
$field = New-Object C3Demo.C3Field
$field.SetBounds((S 16), (S 70), (S 244), (S $C3.Size.Control.Md))
$field.Placeholder = 'Zum Beispiel Turnier'
$field.Box.MaxLength = 18
$field.Box.AccessibleName = 'Profilname'
$card.Controls.Add($field)
$hint = New-Object C3Demo.C3Hint
$hint.SetBounds((S 16), (S 108), (S 244), (S 20))
$hintText = 'Später jederzeit änderbar.'
$hint.Show($hintText, '')
$card.Controls.Add($hint)

# Beide Buttons gleich breit, zusammen so breit wie das Feld
$btnCancel = New-Object C3Demo.C3Button
$btnCancel.Text = 'Abbrechen'
$btnCancel.Place((S 16), (S 144), (S 118), (S $C3.Size.Control.Md))
$btnSave = New-Object C3Demo.C3Button
$btnSave.Text = 'Profil anlegen'; $btnSave.Primary = $true
$btnSave.Place((S 142), (S 144), (S 118), (S $C3.Size.Control.Md))
$card.Controls.AddRange(@($btnCancel, $btnSave))
$pageHome.Controls.Add($card)

$device = New-Object C3Demo.C3Card
$device.Title = 'Controller A'
$device.SetBounds((S 368), (S 384), (S 276), (S 92)); $device.Anchor = 'Top, Right'
$deviceStatus = New-Object C3Demo.C3Status
$deviceStatus.Text = 'Verbunden'; $deviceStatus.Info = 'Firmware 2.4.1'
$deviceStatus.SetBounds((S 16), (S 54), (S 244), (S 20))
$device.Controls.Add($deviceStatus)
$pageHome.Controls.Add($device)

$script:profiles = 6
$btnSave.Add_Click({
    $name = $field.Box.Text.Trim()
    if (-not $name) {
        $field.Error = $true
        $hint.Show('Bitte einen Namen eingeben.', 'error')
        [void]$field.Box.Focus()
        return
    }
    $script:profiles++
    $list.Prepend($name, 'Getrennt', '', 'Gerade eben')
    $stats.Update(0, "$($script:profiles)")
    $nav.SetCount(0, "$($script:profiles)")
    $field.Box.Clear()
    $hint.Show('Das Profil wurde angelegt.', 'ok')
})
$btnCancel.Add_Click({ $field.Error = $false; $field.Box.Clear(); $hint.Show($hintText, '') })
# Sobald wieder ein Name im Feld steht, verschwindet die Meldung
$field.Box.Add_TextChanged({ if ($field.Box.Text.Trim()) { $field.Error = $false; $hint.Show($hintText, '') } })
$field.Box.Add_KeyDown({ param($s, $e)
    if ($e.KeyCode -eq 'Return') { $e.SuppressKeyPress = $true; $btnSave.PerformClick() }
    if ($e.KeyCode -eq 'Escape') { $e.SuppressKeyPress = $true; $btnCancel.PerformClick() }
})

# Geräte
$pageDevices = New-C3Page 'Geräte' 'Verbundene und bekannte Controller'
$devices = New-Object C3Demo.C3List
$devices.Title = 'Controller'
$devices.Add('Controller A', 'Verbunden', 'ok', 'Firmware 2.4.1')
$devices.Add('Controller B', 'Getrennt', '', 'Firmware 2.4.1')
$devices.Add('Controller C', 'Update verfügbar', 'warn', 'Firmware 2.2.0')
$devices.SetBounds(0, (S 80), (S 644), (S 176)); $devices.Anchor = 'Top, Left, Right'
$pageDevices.Controls.Add($devices)

# Einstellungen
$pageOptions = New-C3Page 'Einstellungen' 'Änderungen gelten sofort'
$options = New-Object C3Demo.C3Card
$options.SetBounds(0, (S 80), (S 644), (S 128)); $options.Anchor = 'Top, Left, Right'
$y = 0
foreach ($o in @(@('Beim Start laden', 'Aktiv nach jedem Neustart', $true), @('Automatisch sichern', 'Nach jeder Änderung', $false))) {
    $options.Controls.Add((New-C3Text $o[0] $T::Label 'text' 16 ($y + 14) 480 18))
    $options.Controls.Add((New-C3Text $o[1] $T::Caption '' 16 ($y + 33) 480 16))
    $sw = New-Object C3Demo.C3Switch
    $sw.AccessibleName = $o[0]; $sw.Checked = $o[2]
    $sw.Place((S 592), (S ($y + 22)), (S 36), (S 20)); $sw.Anchor = 'Top, Right'
    $options.Controls.Add($sw)
    $y += 64
}
$line = New-Object System.Windows.Forms.Panel
$line.BackColor = $T::Line
$line.SetBounds((S 16), (S 64), (S 612), (S 1)); $line.Anchor = 'Top, Left, Right'
$options.Controls.Add($line)
$pageOptions.Controls.Add($options)

$pages = @($pageHome, $pageDevices, $pageOptions)
$pageDevices.Visible = $false; $pageOptions.Visible = $false
$script:page = $pageHome
$nav.Add_SelectedChanged({
    $next = $pages[$nav.Selected]
    [C3Demo.C3Fade]::Run($script:page, $next)
    $script:page = $next
})

$form.Controls.AddRange($pages)
$form.Controls.Add($side)
$form.MinimumSize = $form.Size
$form.ActiveControl = $field.Box

# Fenster weich einblenden (motion.duration.slow, motion.easing.enter)
if ([C3Demo.Motion]::Enabled) {
    $form.Opacity = 0
    $form.Add_Shown({ [C3Demo.Motion]::Run('fade', $C3.Motion.DurationMs.Slow, $C3.Motion.Easing.Enter, [Action[double]] { param($t) $form.Opacity = $t }) })
}

[void]$form.ShowDialog()
$form.Dispose()
