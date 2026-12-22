// C3yPTaX Design System: Bausteine für Windows-Programme (WinForms)
//
// Das Gegenstück zu c3-ui.css und c3-ui.js. Darf übernommen, gekürzt und angepasst werden.
// Läuft in Windows PowerShell 5.1 über Add-Type und in jedem C#-Projekt ab .NET Framework 4.7.
//
//   PowerShell:  . .\c3-winforms.ps1 lädt diese Datei samt Tokens und Helfern.
//   C#:          Native.EnableDpi(); Theme.Load(C3Theme.Create()); mit c3-theme.cs aus tokens/
//
// Kurzreferenz aller Klassen mit Beispielen: ui/winforms.md
// Farben, Schriften, Radien, Dauern und die Maße der Bedienelemente kommen aus den Tokens.
// Maße einzelner Bausteine stehen in components/. Alles im Einsatz: examples/winforms-demo.ps1

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C3Ui
{
    // Tokens --------------------------------------------------------------------

    public static class Theme
    {
        public static float Scale = 1;
        public static bool Lights = true;
        public static Color Canvas, LightAccent, LightSecondary, LightBase;
        public static Color Panel, Control, Active, Line, Edge, EdgeLow, Field, Popover, Overlay, Track;
        public static Color Text, TextSecondary, TextMuted, TextDisabled, OnAccent, Link;
        public static Color Accent, AccentHover, AccentPressed, AccentText, Focus;
        public static Color BorderControl, BorderSubtle, BorderDefault, BorderStrong;
        public static Color ControlHover, ControlPressed, Disabled, Skeleton;
        public static Color Success, Warning, Danger, DangerSolid, DangerSolidHover, DangerSubtle, DangerBorder;
        public static Font Body, Label, Caption, CaptionStrong, Heading, Display, Mono;
        public static int RadiusCheck, RadiusItem, RadiusMenu, RadiusPanel, RadiusDialog;
        public static int Pad, ControlMd, RowH, RowCompact;   // Innenabstand von Karten, Höhe von Bedienelementen und Zeilen
        public static int Instant, Fast, Normal, Slow, Glide, Stagger, Hold, Loop, Spin;
        public static int Shift, Enter;
        public static double Press, Squash;
        public static double[] Standard, EaseEnter, Exit, Liquid, Linear;
        public static Shadow ShadowFloat, ShadowDialog;

        public struct Shadow { public Color Color; public int Y, Blur; }

        public static int S(double px) { return (int)Math.Round(px * Scale, MidpointRounding.AwayFromZero); }

        // Farbe mit Deckkraft auf eine deckende Farbe legen
        public static Color Over(Color top, Color bottom)
        {
            double a = top.A / 255.0;
            return Color.FromArgb((int)Math.Round(top.R * a + bottom.R * (1 - a)),
                (int)Math.Round(top.G * a + bottom.G * (1 - a)), (int)Math.Round(top.B * a + bottom.B * (1 - a)));
        }

        public static Color Tone(string tone)
        {
            switch (tone)
            {
                case "text": return Text;
                case "secondary": return TextSecondary;
                case "ok": return Success;
                case "warn": return Warning;
                case "error": return Danger;
                case "info": return AccentText;
                default: return TextMuted;
            }
        }

        // Punkt im Badge. Info nutzt den vollen Akzent, der Text dazu accent.text.
        public static Color Dot(string tone) { return tone == "info" ? Accent : Tone(tone); }

        static object At(IDictionary root, string path)
        {
            object node = root;
            foreach (var key in path.Split('.')) node = ((IDictionary)node)[key];
            return node;
        }

        static double[] Curve(object list)
        {
            var c = new List<double>();
            foreach (var v in (IEnumerable)list) c.Add(Convert.ToDouble(v, CultureInfo.InvariantCulture));
            return c.ToArray();
        }

        static Font MakeFont(string family, double pt)
        {
            return new Font(family, (float)(pt / 0.75 * Scale), FontStyle.Regular, GraphicsUnit.Pixel);
        }

        // Skalierung des Systems. 1 entspricht 96 dpi.
        public static float SystemScale()
        {
            using (var g = Graphics.FromHwnd(IntPtr.Zero)) return g.DpiX / 96f;
        }

        // Sind die Transparenzeffekte in Windows aus, gelten deckende Flächen ohne Lichtfelder
        public static bool SystemTransparency()
        {
            if (SystemInformation.HighContrast) return false;
            object v = Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", 1);
            return !(v is int) || (int)v != 0;
        }

        public static void Load(IDictionary c3) { Load(c3, SystemScale(), SystemTransparency()); }

        public static void Load(IDictionary c3, float scale, bool transparency)
        {
            Scale = scale;
            Lights = transparency;
            Func<string, Color> c = p => (Color)At(c3, "Color." + p);
            Func<string, int> ms = p => Convert.ToInt32(At(c3, "Motion.DurationMs." + p));
            Func<string, int> px = p => S(Convert.ToDouble(At(c3, p), CultureInfo.InvariantCulture));
            Func<string, Shadow> shadow = p => new Shadow { Color = (Color)At(c3, "Shadow." + p + ".Color"), Y = px("Shadow." + p + ".Y"), Blur = px("Shadow." + p + ".Blur") };

            Canvas = c("Bg.Canvas"); Overlay = c("Bg.Overlay"); Popover = c("Surface.Popover");
            LightAccent = c("Light.Accent"); LightSecondary = c("Light.Secondary"); LightBase = c("Light.Base");
            Panel = c("Glass.Panel"); Control = c("Glass.Control"); Active = c("Glass.Active");
            Line = c("Glass.Line"); Edge = c("Glass.Edge"); EdgeLow = c("Glass.EdgeLow");
            // Die native TextBox braucht eine deckende Farbe: Feld auf Glas auf Hintergrund
            Field = Over(c("Glass.Field"), Over(Panel, Canvas));
            if (!transparency)
            {
                Panel = c("Surface.Card"); Control = c("Surface.Control"); Field = c("Surface.Input"); Active = c("Accent.Subtle");
                Line = Edge = EdgeLow = c("Border.Subtle");
            }
            Track = ControlHover = c("Surface.ControlHover"); ControlPressed = c("Surface.ControlPressed"); Disabled = c("Surface.Disabled");
            Skeleton = c("Surface.Control");
            Text = c("Text.Primary"); TextSecondary = c("Text.Secondary"); TextMuted = c("Text.Muted"); TextDisabled = c("Text.Disabled");
            OnAccent = c("Text.OnAccent"); Link = c("Text.Link");
            Accent = c("Accent.Default"); AccentHover = c("Accent.Hover"); AccentPressed = c("Accent.Pressed"); AccentText = c("Accent.Text");
            Focus = c("Border.Focus"); BorderControl = c("Border.Control"); BorderSubtle = c("Border.Subtle"); BorderDefault = c("Border.Default"); BorderStrong = c("Border.Strong");
            // Kontrastdesign: Kanten und Linien deutlich sichtbar, leise Texte eine Stufe heller
            if (SystemInformation.HighContrast)
            {
                Line = Edge = EdgeLow = BorderSubtle = BorderControl;
                BorderDefault = BorderStrong = BorderControl = TextMuted;
                TextMuted = TextSecondary; TextSecondary = Text;
            }
            Success = c("Status.Success"); Warning = c("Status.Warning"); Danger = c("Status.Danger");
            DangerSolid = c("Status.DangerSolid"); DangerSolidHover = c("Status.DangerSolidHover");
            DangerSubtle = c("Status.DangerSubtle"); DangerBorder = c("Status.DangerBorder");

            string ui = (string)At(c3, "Font.Family.Ui"), semibold = ui + " Semibold";
            Func<string, double> pt = p => Convert.ToDouble(At(c3, "Font.StylePt." + p), CultureInfo.InvariantCulture);
            Body = MakeFont(ui, pt("Body")); Caption = MakeFont(ui, pt("Caption")); Mono = MakeFont((string)At(c3, "Font.Family.Mono"), pt("Code"));
            CaptionStrong = MakeFont(semibold, pt("Caption")); Label = MakeFont(semibold, pt("Label")); Heading = MakeFont(semibold, pt("Heading")); Display = MakeFont(semibold, pt("Display"));

            Pad = px("Space.Card"); ControlMd = px("Size.Control.Md"); RowH = px("Size.Row.Default"); RowCompact = px("Size.Row.Compact");
            RadiusCheck = px("Radius.Xs"); RadiusItem = px("Radius.Sm"); RadiusMenu = px("Radius.Md"); RadiusPanel = px("Radius.Lg"); RadiusDialog = px("Radius.Xl");
            Instant = ms("Instant"); Fast = ms("Fast"); Normal = ms("Normal"); Slow = ms("Slow"); Glide = ms("Glide");
            Stagger = ms("Stagger"); Hold = ms("Hold"); Loop = ms("Loop"); Spin = ms("Spin");
            Shift = px("Motion.DistancePx.Shift"); Enter = px("Motion.DistancePx.Enter");
            Press = Convert.ToDouble(At(c3, "Motion.Scale.Press"), CultureInfo.InvariantCulture);
            Squash = Convert.ToDouble(At(c3, "Motion.Scale.Squash"), CultureInfo.InvariantCulture);
            Standard = Curve(At(c3, "Motion.Easing.Standard")); EaseEnter = Curve(At(c3, "Motion.Easing.Enter")); Exit = Curve(At(c3, "Motion.Easing.Exit"));
            Liquid = Curve(At(c3, "Motion.Easing.Liquid")); Linear = Curve(At(c3, "Motion.Easing.Linear"));
            ShadowFloat = shadow("Md"); ShadowDialog = shadow("Lg");
        }
    }

    // Windows -------------------------------------------------------------------

    public static class Native
    {
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
        [DllImport("dwmapi.dll")] internal static extern int DwmFlush();
        [DllImport("user32.dll")] static extern bool SystemParametersInfo(int action, int p, out bool value, int flags);
        [DllImport("user32.dll")] internal static extern bool RedrawWindow(IntPtr h, IntPtr rect, IntPtr region, int flags);
        [DllImport("user32.dll")] internal static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, IntPtr l);
        [DllImport("user32.dll")] internal static extern bool WaitMessage();
        [DllImport("user32.dll")] internal static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dst, ref Point pos, ref Size size, IntPtr src, ref Point srcPos, int key, ref Blend blend, int flags);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string app, string ids);
        [DllImport("gdi32.dll")] internal static extern IntPtr CreateCompatibleDC(IntPtr dc);
        [DllImport("gdi32.dll")] internal static extern bool DeleteDC(IntPtr dc);
        [DllImport("gdi32.dll")] internal static extern IntPtr SelectObject(IntPtr dc, IntPtr o);
        [DllImport("gdi32.dll")] internal static extern bool DeleteObject(IntPtr o);
        [DllImport("gdi32.dll")] internal static extern IntPtr CreateDIBSection(IntPtr dc, ref BitmapInfo info, int usage, out IntPtr bits, IntPtr section, int offset);
        [DllImport("gdi32.dll")] internal static extern bool BitBlt(IntPtr dst, int x, int y, int w, int h, IntPtr src, int sx, int sy, int op);
        [DllImport("gdi32.dll")] internal static extern bool GdiFlush();
        [DllImport("gdi32.dll")] internal static extern bool SetViewportOrgEx(IntPtr dc, int x, int y, IntPtr old);
        [DllImport("msimg32.dll")] internal static extern bool AlphaBlend(IntPtr dst, int x, int y, int w, int h, IntPtr src, int sx, int sy, int sw, int sh, Blend blend);

        [StructLayout(LayoutKind.Sequential)]
        internal struct BitmapInfo { public int Size, Width, Height; public short Planes, Bits; public int Compression, ImageSize, Xppm, Yppm, Used, Important, Colors; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        internal struct Blend { public byte Op, Flags, Alpha, Format; }

        // Muss vor dem ersten Fenster laufen, sonst vergrößert Windows das Fenster nur als Bild
        public static void EnableDpi() { SetProcessDPIAware(); }

        // Windows-Einstellung "Animationseffekte". Aus bedeutet: keine Bewegung.
        public static bool SystemAnimations() { bool on; return !SystemParametersInfo(0x1042, 0, out on, 0) || on; }

        // Dunkle native Titelleiste, unter Windows 11 zusätzlich in der angegebenen Farbe
        public static void Caption(Form f, Color c)
        {
            int on = 1, colorRef = c.R | (c.G << 8) | (c.B << 16);
            DwmSetWindowAttribute(f.Handle, 20, ref on, 4);
            DwmSetWindowAttribute(f.Handle, 35, ref colorRef, 4);
        }

        [DllImport("user32.dll")] static extern bool ShowScrollBar(IntPtr h, int bar, bool show);

        // Mehrzeiliges Feld: kein Innenrand, Bildlaufleiste nur bei Bedarf
        public static void Tidy(TextBox b)
        {
            if (!b.Multiline || !b.IsHandleCreated) return;
            SendMessage(b.Handle, 0x00D3, (IntPtr)3, IntPtr.Zero);
            int lines = (int)SendMessage(b.Handle, 0x00BA, IntPtr.Zero, IntPtr.Zero);
            ShowScrollBar(b.Handle, 1, lines * b.Font.Height > b.ClientSize.Height + Theme.S(4));
        }

        [DllImport("user32.dll")] static extern bool PrintWindow(IntPtr h, IntPtr dc, int flags);

        // Bild des Fensters samt offenem Dialog, auch wenn es verdeckt oder außerhalb des Bildschirms liegt
        public static void Picture(Form f, string file)
        {
            f.Refresh();
            using (var b = new Bitmap(f.Width, f.Height))
            {
                using (var g = Graphics.FromImage(b))
                {
                    IntPtr dc = g.GetHdc();
                    try { PrintWindow(f.Handle, dc, 2); } finally { g.ReleaseHdc(dc); }
                }
                b.Save(file, System.Drawing.Imaging.ImageFormat.Png);
            }
        }

        // Dunkle Bildlaufleisten in mehrzeiligen Feldern
        public static void DarkScrollbars(Control c) { SetWindowTheme(c.Handle, "DarkMode_Explorer", null); }
    }

    // Bild im Speicher mit eigenem GDI-Kontext. Kopieren und Überblenden laufen darüber deutlich schneller als mit GDI+.
    public sealed class Layer : IDisposable
    {
        public readonly int Width, Height;
        public readonly IntPtr Dc;
        public readonly Graphics G;
        readonly IntPtr bits, bitmap, old;

        public Layer(int w, int h)
        {
            Width = Math.Max(1, w); Height = Math.Max(1, h);
            Dc = Native.CreateCompatibleDC(IntPtr.Zero);
            var info = new Native.BitmapInfo { Size = 40, Width = Width, Height = -Height, Planes = 1, Bits = 32 };
            bitmap = Native.CreateDIBSection(Dc, ref info, 0, out bits, IntPtr.Zero, 0);
            old = Native.SelectObject(Dc, bitmap);
            G = Graphics.FromHdc(Dc);
        }

        public Rectangle Bounds { get { return new Rectangle(0, 0, Width, Height); } }
        public int[] Read() { G.Flush(); Native.GdiFlush(); var p = new int[Width * Height]; Marshal.Copy(bits, p, 0, p.Length); return p; }
        public void Write(int[] p) { Native.GdiFlush(); Marshal.Copy(p, 0, bits, p.Length); }
        public void WriteRow(int y, int[] row) { Marshal.Copy(row, 0, bits + y * Width * 4, Width); }

        // Ausschnitt deckend, halb deckend oder mit eigener Deckkraft pro Pixel auf einen anderen Kontext legen
        public void To(IntPtr dst, Rectangle src, int x, int y, double alpha, bool perPixel)
        {
            var whole = src;
            src.Intersect(Bounds);
            x += src.X - whole.X; y += src.Y - whole.Y;
            int a = (int)Math.Round(Math.Max(0, Math.Min(1, alpha)) * 255);
            if (src.Width < 1 || src.Height < 1 || a == 0) return;
            if (a == 255 && !perPixel) Native.BitBlt(dst, x, y, src.Width, src.Height, Dc, src.X, src.Y, 0x00CC0020);
            else Native.AlphaBlend(dst, x, y, src.Width, src.Height, Dc, src.X, src.Y, src.Width, src.Height,
                new Native.Blend { Alpha = (byte)a, Format = (byte)(perPixel ? 1 : 0) });
        }

        public void To(Graphics g, Rectangle src, int x, int y)
        {
            IntPtr dc = g.GetHdc();
            try { To(dc, src, x, y, 1, false); } finally { g.ReleaseHdc(dc); }
        }

        // Control samt Kindern hineinzeichnen
        public void Print(Control c, int x, int y)
        {
            G.Flush();
            Native.SetViewportOrgEx(Dc, x, y, IntPtr.Zero);
            Native.SendMessage(c.Handle, 0x0317, Dc, (IntPtr)(4 | 8 | 16));   // WM_PRINT: Inhalt, Hintergrund, Kinder
            Native.SetViewportOrgEx(Dc, 0, 0, IntPtr.Zero);
        }

        public static Layer Of(Control c) { var l = new Layer(c.Width, c.Height); l.Print(c, 0, 0); return l; }

        public void Dispose() { G.Dispose(); Native.SelectObject(Dc, old); Native.DeleteObject(bitmap); Native.DeleteDC(Dc); }
    }

    // Bewegung ------------------------------------------------------------------

    // Alle Animationen laufen über einen gemeinsamen Takt. Er folgt der Bildfrequenz des Monitors
    // und steht still, wenn sich nichts bewegt. In einem Schritt nie einen Dialog öffnen oder sonst
    // auf Eingaben warten: Ereignisse für den Aufrufer gehen über Post.
    public static class Motion
    {
        static bool enabled = Native.SystemAnimations();

        // Aus bedeutet reduzierte Bewegung. Laufende Schleifen ruhen dann, der Ladekreis dreht halb so schnell.
        public static bool Enabled
        {
            get { return enabled; }
            set
            {
                if (enabled == value) return;
                enabled = value;
                foreach (Form f in Application.OpenForms) f.Invalidate(true);
                if (items.Count > 0 && pump != null) { running = true; wake.Set(); }
            }
        }
        public static int Frames;          // nur zum Messen

        class Item
        {
            public object Key; public int Ms, Delay; public double[] Easing; public Action<double> Step; public bool Endless, Half;
            public double Start, Last, Phase;
        }
        static readonly List<Item> items = new List<Item>();
        static readonly Stopwatch clock = Stopwatch.StartNew();
        static readonly AutoResetEvent wake = new AutoResetEvent(false);
        static volatile bool running;
        static volatile int queued;
        static long rest;                  // vor diesem Zeitpunkt kein neues Bild
        static Control pump;

        public static void Run(object key, int ms, double[] easing, Action<double> step) { Run(key, ms, 0, easing, step, false); }

        // always: läuft auch bei reduzierter Bewegung, zum Beispiel die Haltezeit
        public static void Run(object key, int ms, int delay, double[] easing, Action<double> step, bool always)
        {
            Stop(key);
            if ((!Enabled && !always) || ms <= 0) { step(1); return; }
            Add(new Item { Key = key, Ms = ms, Delay = delay, Easing = easing, Step = step });
        }

        // Endlos von 0 bis 1, bis Stop aufgerufen wird. Bei reduzierter Bewegung ruht die Schleife.
        public static void Repeat(object key, int ms, Action<double> step) { Repeat(key, ms, false, step); }

        // half: läuft bei reduzierter Bewegung halb so schnell weiter, für den Ladekreis
        public static void Repeat(object key, int ms, bool half, Action<double> step)
        {
            Stop(key);
            Add(new Item { Key = key, Ms = ms, Step = step, Endless = true, Half = half });
        }

        // Nach dem laufenden Schritt ausführen. Ereignisse, deren Empfänger einen Dialog öffnen könnte,
        // gehen hierüber. In einem Schritt selbst würde eine eigene Nachrichtenschleife den Takt anhalten.
        public static void Post(Action action)
        {
            if (pump != null && pump.IsHandleCreated) pump.BeginInvoke(action); else action();
        }

        public static void Stop(object key) { items.RemoveAll(i => i.Key == key); }
        public static bool Busy(object key) { return items.Exists(i => i.Key == key); }

        // Einmalig nach einer Wartezeit, ohne den Takt laufen zu lassen
        public static System.Windows.Forms.Timer Later(int ms, Action action)
        {
            var t = new System.Windows.Forms.Timer { Interval = Math.Max(1, ms) };
            t.Tick += delegate { t.Dispose(); action(); };
            t.Start();
            return t;
        }

        static void Add(Item i)
        {
            i.Start = -1;                  // die Zeit läuft erst ab dem ersten gezeigten Bild
            items.Add(i);
            // Das Hilfsfenster gehört dem Thread, der zuerst animiert. Endet er, entsteht es neu.
            if (pump == null || pump.IsDisposed || !pump.IsHandleCreated)
            {
                pump = new Control();
                if (pump.Handle == IntPtr.Zero) return;
                queued = 0;
                new Thread(Beat) { IsBackground = true, Name = "C3 Takt" }.Start(pump);
            }
            running = true;
            wake.Set();
        }

        static void Beat(object window)
        {
            var mine = (Control)window;
            var w = new Stopwatch();
            while (true)
            {
                while (!running) wake.WaitOne();
                if (mine != pump) { wake.Set(); return; }   // ein neuer Takt hat übernommen
                w.Restart();
                // Wartet auf das nächste Bild. Ohne Desktopkomposition ein fester Takt.
                if (Native.DwmFlush() != 0 || w.Elapsed.TotalMilliseconds < 1) Thread.Sleep(8);
                // Nach jedem Bild bleibt mindestens halb so viel Zeit frei, wie es gekostet hat. Sonst kämen
                // Eingaben und Timer nicht mehr durch, denn Windows stellt sie hinter gesendete Nachrichten.
                if (!running || queued == 1 || clock.ElapsedTicks < Interlocked.Read(ref rest)) continue;
                queued = 1;
                try { mine.BeginInvoke((Action)Tick); } catch (InvalidOperationException) { queued = 0; return; }
            }
        }

        static void Tick()
        {
            long began = clock.ElapsedTicks;
            Frames++;
            try { Advance(); }
            finally
            {
                long end = clock.ElapsedTicks;
                Interlocked.Exchange(ref rest, end + Math.Min((end - began) / 2, Stopwatch.Frequency / 60));
                queued = 0;
            }
        }

        static double now, last;

        static void Advance()
        {
            // Nach einem Aussetzer geht es an derselben Stelle weiter, statt zu springen
            double real = clock.Elapsed.TotalMilliseconds;
            now += Math.Min(real - last, 34);
            last = real;
            bool busy = false;
            foreach (var i in items.ToArray())
            {
                if (!items.Contains(i)) continue;   // ein anderer Schritt hat sie beendet
                var c = i.Key as Control;
                if (c != null && c.IsDisposed) { items.Remove(i); continue; }
                if (i.Start < 0) i.Start = i.Last = now;
                if (i.Endless)
                {
                    double speed = enabled ? 1 : i.Half ? .5 : 0;
                    i.Phase += (now - i.Last) / i.Ms * speed;
                    i.Last = now;
                    if (speed == 0) continue;
                    busy = true;
                    i.Step(i.Phase - Math.Floor(i.Phase));
                    continue;
                }
                busy = true;
                double t = (now - i.Start - i.Delay) / i.Ms;
                if (t < 0) continue;
                if (t >= 1) items.Remove(i);
                i.Step(Ease(t, i.Easing));
            }
            if (!busy) running = false;
            // Sofort zeichnen, damit jedes Bild den Stand dieses Takts zeigt
            var open = new Form[Application.OpenForms.Count];
            ((ICollection)Application.OpenForms).CopyTo(open, 0);
            foreach (var f in open) if (f.IsHandleCreated && f.Visible) Native.RedrawWindow(f.Handle, IntPtr.Zero, IntPtr.Zero, 0x0100 | 0x0080);
        }

        // Kubische Bézierkurve wie in CSS. Anfang und Ende werden exakt getroffen.
        public static double Ease(double t, double[] p)
        {
            if (t <= 0) return 0;
            if (t >= 1) return 1;
            double lo = 0, hi = 1, s = t;
            for (int i = 0; i < 20; i++)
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
            t = Math.Max(0, Math.Min(1, t));
            return Color.FromArgb((int)Math.Round(Mix(a.A, b.A, t)), (int)Math.Round(Mix(a.R, b.R, t)),
                (int)Math.Round(Mix(a.G, b.G, t)), (int)Math.Round(Mix(a.B, b.B, t)));
        }

        public static Color Fade(Color c, double t) { return Color.FromArgb((int)Math.Round(c.A * Math.Max(0, Math.Min(1, t))), c); }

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

    // Zeichnen ------------------------------------------------------------------

    public static class Draw
    {
        public static void Smooth(Graphics g) { g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.Half; }

        public static GraphicsPath Rounded(RectangleF r, float radius)
        {
            float d = Math.Max(.1f, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));   // Radius.Full wird zur halben Höhe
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
            if (c.A == 0 || r.Width <= 0 || r.Height <= 0) return;
            using (var p = Rounded(r, radius)) using (var b = new SolidBrush(c)) g.FillPath(b, p);
        }

        // Rahmen liegt vollständig innerhalb von r
        public static void Stroke(Graphics g, RectangleF r, float radius, Color c, float width)
        {
            if (c.A == 0) return;
            radius = Math.Min(radius, Math.Min(r.Width, r.Height) / 2);
            r.Inflate(-width / 2, -width / 2);
            using (var p = Rounded(r, radius - width / 2)) using (var pen = new Pen(c, width)) g.DrawPath(pen, p);
        }

        public static void Rule(Graphics g, int x, int y, int w) { using (var b = new SolidBrush(Theme.Line)) g.FillRectangle(b, x, y, w, Theme.S(1)); }

        // Kante aus Licht: umlaufend leise, oben eine Spur heller
        public static void Rim(Graphics g, RectangleF r, float radius)
        {
            float w = Math.Max(1, Theme.S(1));
            r.Inflate(-w / 2, -w / 2);
            var state = g.Save();
            using (var p = Rounded(r, radius - w / 2))
            using (var b = new LinearGradientBrush(new RectangleF(r.X, r.Y - 1, r.Width, radius + 1), Theme.Edge, Theme.EdgeLow, 90f) { WrapMode = WrapMode.TileFlipXY })
            using (var pen = new Pen(b, w))
            using (var low = new Pen(Theme.EdgeLow, w))
            {
                var top = new RectangleF(r.X - w, r.Y - w, r.Width + 2 * w, radius + w);
                g.SetClip(top, CombineMode.Intersect);
                g.DrawPath(pen, p);
                g.Restore(state);
                state = g.Save();
                g.SetClip(top, CombineMode.Exclude);
                g.DrawPath(low, p);
            }
            g.Restore(state);
        }

        public static void Glass(Graphics g, RectangleF r, float radius) { Fill(g, r, radius, Theme.Panel); Rim(g, r, radius); }

        // Gleitende Markierung mit feiner Lichtkante oben
        public static void Marker(Graphics g, RectangleF r, float radius, Color c)
        {
            radius = Math.Min(radius, Math.Min(r.Width, r.Height) / 2);
            Fill(g, r, radius, c);
            float w = Theme.S(1);
            float d = radius * 2 - w;
            if (d <= 0) return;
            using (var pen = new Pen(Theme.Line, w))
            using (var arc = new GraphicsPath())
            {
                arc.AddArc(r.X + w / 2, r.Y + w / 2, d, d, 225, 45);
                arc.AddArc(r.Right - w / 2 - d, r.Y + w / 2, d, d, 270, 45);
                g.DrawPath(pen, arc);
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

        // Ohne eigenen Kontext rechnet TextRenderer trotz NoPadding einen Rand dazu
        static readonly Layer ruler = new Layer(1, 1);

        public static int Measure(string text, Font font)
        {
            return string.IsNullOrEmpty(text) ? 0 : TextRenderer.MeasureText(ruler.G, text, font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine).Width;
        }

        const TextFormatFlags Wrapped = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
        public static int WrapHeight(string text, Font font, int width) { return TextRenderer.MeasureText(ruler.G, text, font, new Size(width, 9999), Wrapped).Height; }
        public static void Wrap(Graphics g, string text, Font font, Rectangle r, Color c, TextFormatFlags align) { TextRenderer.DrawText(g, text, font, r, c, Wrapped | align); }

        public static void Middle(Graphics g, string text, Font font, Rectangle r, Color c, TextFormatFlags align) { Middle(g, text, font, r, c, align, font); }

        // Text senkrecht so ausrichten, dass die Großbuchstaben genau in der Mitte stehen.
        // VerticalCenter rechnet die Unterlängen mit, der Text säße dann etwa 1 px zu tief.
        // baseline: Texte verschiedener Größe in einer Zeile stehen auf der Grundlinie dieser Schrift.
        public static void Middle(Graphics g, string text, Font font, Rectangle r, Color c, TextFormatFlags align, Font baseline)
        {
            if (string.IsNullOrEmpty(text) || c.A == 0) return;
            var line = Ink(baseline);
            int bottom = (int)Math.Round(r.Y + (r.Height + line.Y - line.X) / 2.0, MidpointRounding.AwayFromZero);
            Text(g, text, font, new Rectangle(r.X, bottom - Ink(font).Y, r.Width, font.Height + Theme.S(2)), c, align | TextFormatFlags.SingleLine);
        }

        // Obere Kante, an der ein natives Feld genauso steht wie mit Middle gezeichneter Text
        public static int TopFor(Font font, int height)
        {
            var ink = Ink(font);
            return (int)Math.Round((height + ink.Y - ink.X) / 2.0, MidpointRounding.AwayFromZero) - ink.Y;
        }

        static readonly Dictionary<Font, Point> inks = new Dictionary<Font, Point>();

        // Oberste und unterste Pixelzeile eines H, einmal pro Schrift gemessen. Schriftmaße allein sind zu ungenau.
        static Point Ink(Font font)
        {
            Point ink;
            if (inks.TryGetValue(font, out ink)) return ink;
            using (var b = new Layer(font.Height * 2, font.Height * 2))
            {
                Text(b.G, "H", font, b.Bounds, Color.White, TextFormatFlags.Left);
                var p = b.Read();
                int top = -1, bottom = 0;
                for (int i = 0; i < p.Length; i++)
                    if (((p[i] >> 8) & 255) > 110) { if (top < 0) top = i / b.Width; bottom = i / b.Width + 1; }
                return inks[font] = new Point(Math.Max(0, top), bottom);
            }
        }

        // Ladekreis: leise Spur, darauf ein Viertel in voller Farbe
        public static void Spinner(Graphics g, RectangleF r, Color c, double turn)
        {
            float w = Theme.S(2);
            r.Inflate(-w / 2, -w / 2);
            using (var track = new Pen(Motion.Fade(c, .25), w)) g.DrawEllipse(track, r);
            using (var pen = new Pen(c, w) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(pen, r, (float)(turn * 360 - 135), 90);
        }
    }

    // Symbole im 16er-Raster, dieselben Formen wie in der Web-Vorschau. Neue Symbole kommen als SVG-Pfad dazu.
    public static class Icons
    {
        // rect x y w h r | circle x y r | dot x y r | sonst ein SVG-Pfad
        static readonly Dictionary<string, string> shapes = new Dictionary<string, string>
        {
            { "grid", "rect 2 2 5 5 1|rect 9 2 5 5 1|rect 2 9 5 5 1|rect 9 9 5 5 1" },
            { "layers", "M8 2 14 5 8 8 2 5Z|m2 8 6 3 6-3|m2 11 6 3 6-3" },
            { "device", "rect 4 4 8 8 1.5|M6 1.5V4M10 1.5V4M6 12v2.5M10 12v2.5M1.5 6H4M1.5 10H4M12 6h2.5M12 10h2.5" },
            { "blocks", "rect 2 2 12 4 1|rect 2 9 5 5 1|rect 9 9 5 5 1" },
            { "window", "rect 1.75 2.75 12.5 10.5 1.5|M2 6h12" },
            { "list", "M5.5 4h8M5.5 8h8M5.5 12h8|dot 2.5 4 1.1|dot 2.5 8 1.1|dot 2.5 12 1.1" },
            { "palette", "circle 8 8 6|dot 8 5 1.3|dot 5 8 1.3|dot 11 8 1.3" },
            { "image", "rect 2 3 12 10 1.5|m2.5 11 3.5-3.5 3 3 2-2 2.5 2.5" },
            { "motion", "M2 12c3 0 4-8 7-8s3 4 5 4" },
            { "settings", "circle 8 8 2.25|M8 1.5v2M8 12.5v2M1.5 8h2M12.5 8h2M3.4 3.4l1.4 1.4M11.2 11.2l1.4 1.4M3.4 12.6l1.4-1.4M11.2 4.8l1.4-1.4" },
            { "search", "circle 7 7 4.5|m10.5 10.5 3 3" },
            { "plus", "M8 3v10M3 8h10" },
            { "minus", "M3 8h10" },
            { "chevron", "m4 6 4 4 4-4" },
            { "check", "m3.5 8.5 3 3 6-7" },
            { "close", "m4 4 8 8M12 4l-8 8" },
            { "info", "circle 8 8 6|M8 7.5V11|dot 8 5 .9" },
            { "warn", "M8 2 14.5 13.5h-13Z|M8 6.5v3|dot 8 11.5 .85" },
            { "error", "circle 8 8 6|m6 6 4 4M10 6l-4 4" },
            { "ok", "circle 8 8 6|m5.5 8.2 1.8 1.8 3.2-3.6" },
            { "more", "dot 3.5 8 1.1|dot 8 8 1.1|dot 12.5 8 1.1" },
            { "download", "M8 2.5v8M4.5 7 8 10.5 11.5 7M3 13.5h10" },
            { "refresh", "M13 8a5 5 0 1 1-1.5-3.5|M13 2.5V5h-2.5" },
            { "copy", "rect 5 5 8.5 8.5 1.5|M11 5V3.5A1.5 1.5 0 0 0 9.5 2h-6A1.5 1.5 0 0 0 2 3.5v6A1.5 1.5 0 0 0 3.5 11H5" },
            { "edit", "M10.5 2.5 13.5 5.5 6 13H3v-3Z" },
            { "trash", "M2.5 4.5h11M6 4.5V3h4v1.5M4 4.5l.7 9h6.6l.7-9" },
            { "folder", "M2 4.5A1.5 1.5 0 0 1 3.5 3h3l1.5 1.5h4.5A1.5 1.5 0 0 1 14 6v5.5a1.5 1.5 0 0 1-1.5 1.5h-9A1.5 1.5 0 0 1 2 11.5Z" },
            { "cloud-off", "M4.5 12.5h7a3 3 0 0 0 .7-5.9A4.5 4.5 0 0 0 4 6.2a3.2 3.2 0 0 0 .5 6.3Z|m2 2 12 12" }
        };

        class Shape { public GraphicsPath Lines = new GraphicsPath(), Dots = new GraphicsPath(); }
        static readonly Dictionary<string, Shape> cache = new Dictionary<string, Shape>();

        public static void Add(string name, string shape) { shapes[name] = shape; cache.Remove(name); }

        static Shape Get(string name)
        {
            Shape s;
            if (cache.TryGetValue(name, out s)) return s;
            s = new Shape();
            foreach (var part in shapes[name].Split('|'))
            {
                int cut = part.IndexOf(' ');
                string kind = cut < 0 ? "" : part.Substring(0, cut);
                if (kind == "rect" || kind == "circle" || kind == "dot")
                {
                    var n = new Scanner(part.Substring(cut)).All();
                    if (kind == "rect") using (var r = Draw.Rounded(new RectangleF(n[0], n[1], n[2], n[3]), n[4])) s.Lines.AddPath(r, false);
                    else { var target = kind == "dot" ? s.Dots : s.Lines; target.StartFigure(); target.AddEllipse(n[0] - n[2], n[1] - n[2], 2 * n[2], 2 * n[2]); }
                }
                else Svg(part, s.Lines);
            }
            return cache[name] = s;
        }

        public static void Paint(Graphics g, string name, float x, float y, Color c) { Paint(g, name, x, y, c, 16, 0); }

        public static void Paint(Graphics g, string name, float x, float y, Color c, float size, float angle)
        {
            if (string.IsNullOrEmpty(name) || c.A == 0) return;
            var s = Get(name);
            var state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.TranslateTransform(x, y);
            g.ScaleTransform(Theme.Scale * size / 16, Theme.Scale * size / 16);
            if (angle != 0) { g.TranslateTransform(8, 8); g.RotateTransform(angle); g.TranslateTransform(-8, -8); }
            using (var pen = new Pen(c, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) g.DrawPath(pen, s.Lines);
            using (var b = new SolidBrush(c)) g.FillPath(b, s.Dots);
            g.Restore(state);
        }

        class Scanner
        {
            readonly string s; int i;
            public Scanner(string text) { s = text; }
            void Skip() { while (i < s.Length && (s[i] == ' ' || s[i] == ',')) i++; }
            public bool End { get { Skip(); return i >= s.Length; } }
            public bool Command(out char c) { Skip(); c = i < s.Length ? s[i] : ' '; if (!char.IsLetter(c)) return false; i++; return true; }
            public float Number()
            {
                Skip();
                int start = i; bool dot = false;
                if (s[i] == '-') i++;
                while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.' && !dot)) { if (s[i] == '.') dot = true; i++; }
                return float.Parse(s.Substring(start, i - start), CultureInfo.InvariantCulture);
            }
            public float Flag() { Skip(); return s[i++] - '0'; }
            public float[] All() { var n = new List<float>(); while (!End) n.Add(Number()); return n.ToArray(); }
        }

        static void Svg(string d, GraphicsPath p)
        {
            var s = new Scanner(d);
            PointF at = PointF.Empty, start = at, control = at;
            char cmd = 'M';
            while (!s.End)
            {
                char next;
                if (s.Command(out next)) cmd = next;
                bool rel = char.IsLower(cmd);
                float ox = rel ? at.X : 0, oy = rel ? at.Y : 0;
                var last = at;
                switch (char.ToUpperInvariant(cmd))
                {
                    case 'M': at = new PointF(ox + s.Number(), oy + s.Number()); start = at; p.StartFigure(); cmd = rel ? 'l' : 'L'; break;
                    case 'L': at = new PointF(ox + s.Number(), oy + s.Number()); p.AddLine(last, at); break;
                    case 'H': at = new PointF(ox + s.Number(), at.Y); p.AddLine(last, at); break;
                    case 'V': at = new PointF(at.X, oy + s.Number()); p.AddLine(last, at); break;
                    case 'Z': p.CloseFigure(); at = start; break;
                    case 'C':
                    case 'S':
                        var c1 = char.ToUpperInvariant(cmd) == 'S' ? new PointF(2 * at.X - control.X, 2 * at.Y - control.Y) : new PointF(ox + s.Number(), oy + s.Number());
                        control = new PointF(ox + s.Number(), oy + s.Number());
                        at = new PointF(ox + s.Number(), oy + s.Number());
                        p.AddBezier(last, c1, control, at);
                        break;
                    case 'A':
                        float r = s.Number(); s.Number(); s.Number();
                        bool large = s.Flag() == 1, sweep = s.Flag() == 1;
                        at = new PointF(ox + s.Number(), oy + s.Number());
                        Arc(p, last, at, r, large, sweep);
                        break;
                }
            }
        }

        // Kreisbogen aus Endpunkten, wie ihn SVG beschreibt
        static void Arc(GraphicsPath p, PointF a, PointF b, double r, bool large, bool sweep)
        {
            double dx = (a.X - b.X) / 2, dy = (a.Y - b.Y) / 2, d2 = dx * dx + dy * dy;
            r = Math.Max(r, Math.Sqrt(d2));
            double k = Math.Sqrt(Math.Max(0, (r * r - d2) / d2)) * (large == sweep ? -1 : 1);
            double cx = (a.X + b.X) / 2 + k * dy, cy = (a.Y + b.Y) / 2 - k * dx;
            double from = Math.Atan2(a.Y - cy, a.X - cx) * 180 / Math.PI, to = Math.Atan2(b.Y - cy, b.X - cx) * 180 / Math.PI, turn = to - from;
            if (sweep && turn < 0) turn += 360;
            if (!sweep && turn > 0) turn -= 360;
            p.AddArc((float)(cx - r), (float)(cy - r), (float)(2 * r), (float)(2 * r), (float)from, (float)turn);
        }
    }

    // Fenster und Flächen -------------------------------------------------------

    // Fenster mit drei ruhenden Lichtfeldern. Lage und Auslauf wie c3-lights in c3-ui.css.
    public class C3Window : Form
    {
        Layer lights;
        Color caption;

        public C3Window()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            AutoScaleMode = AutoScaleMode.None;   // die Maße sind schon skaliert
            SizeGripStyle = SizeGripStyle.Hide;
            BackColor = Theme.Canvas; ForeColor = Theme.Text; Font = Theme.Body;
            StartPosition = FormStartPosition.CenterScreen;
            if (Motion.Enabled) Opacity = 0;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            caption = Theme.Canvas;
            if (Theme.Lights)
            {
                // Mittlere Farbe der obersten Zeile, damit die native Titelleiste ohne Kante anschließt
                var p = Surface().Read();
                int w = lights.Width; long r = 0, g = 0, b = 0;
                for (int x = 0; x < w; x++) { r += p[x] >> 16 & 255; g += p[x] >> 8 & 255; b += p[x] & 255; }
                caption = Color.FromArgb((int)(r / w), (int)(g / w), (int)(b / w));
            }
            Dim(0);
        }

        // Titelleiste zusammen mit dem Inhalt abdunkeln, wenn ein Dialog offen ist
        internal void Dim(double amount) { Native.Caption(this, Motion.Lerp(caption, Theme.Over(Theme.Overlay, caption), amount)); }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && C3Toast.Dismiss(this)) return true;
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Weich einblenden
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (Opacity < 1) Motion.Run("Fenster" + Handle, Theme.Slow, Theme.EaseEnter, t => { if (!IsDisposed) Opacity = t; });
        }

        // Die Kurve (1 - r²) hoch 3,5 läuft innen und außen ohne Knick aus. Dieselbe wie in c3-ui.js.
        static double Strength(double x, double y, double cx, double cy, double rx, double ry)
        {
            double dx = (x - cx) / rx, dy = (y - cy) / ry, u = 1 - dx * dx - dy * dy;
            return u <= 0 ? 0 : u * u * u * Math.Sqrt(u);
        }

        const double Grain = 2.5;   // Farbstufen. Unter Glas bleibt davon nur ein Drittel übrig, das muss zum Glätten noch reichen
        static double Next(ref uint s) { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s / 4294967296.0; }
        static int Dither(double v, ref uint s) { return Math.Max(0, Math.Min(255, (int)Math.Round(v + (Next(ref s) - Next(ref s)) * Grain))); }

        static Layer Render(int w, int h)
        {
            var layer = new Layer(w, h);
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
                    // Feines Rauschen je Farbe vor dem Runden, sonst entstehen Ringe
                    row[x] = Dither(r, ref seed) << 16 | Dither(g, ref seed) << 8 | Dither(b, ref seed);
                }
                layer.WriteRow(y, row);
            });
            return layer;
        }

        static void Blend(ref double r, ref double g, ref double b, Color c, double strength)
        {
            double a = c.A / 255.0 * strength;
            r += (c.R - r) * a; g += (c.G - g) * a; b += (c.B - b) * a;
        }

        Layer Surface()
        {
            int w = Math.Max(1, ClientSize.Width), h = Math.Max(1, ClientSize.Height);
            if (lights == null || lights.Width != w || lights.Height != h)
            {
                if (lights != null) lights.Dispose();
                lights = Render(w, h);
            }
            return lights;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (!Theme.Lights || ClientSize.Width < 1 || ClientSize.Height < 1) { base.OnPaintBackground(e); return; }
            Surface().To(e.Graphics, e.ClipRectangle, e.ClipRectangle.X, e.ClipRectangle.Y);
        }

        internal void PaintBack(PaintEventArgs e) { OnPaintBackground(e); }

        protected override void Dispose(bool disposing) { if (disposing && lights != null) { lights.Dispose(); lights = null; } base.Dispose(disposing); }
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

    // Beschriftung. Die Mitte des Rechtecks ist die Mitte der Großbuchstaben. Mit Wrap bricht der Text um.
    public class C3Text : C3Page
    {
        public string Tone = "text";
        public bool Wrap, Center, End;   // End: rechtsbündig
        public C3Text() { AccessibleRole = AccessibleRole.StaticText; }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); AccessibleName = Text; Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var align = Center ? TextFormatFlags.HorizontalCenter : End ? TextFormatFlags.Right : TextFormatFlags.Left;
            if (Wrap) Draw.Wrap(e.Graphics, Text, Font, ClientRectangle, Theme.Tone(Tone), align);
            else Draw.Middle(e.Graphics, Text, Font, ClientRectangle, Theme.Tone(Tone), align);
        }
    }

    // Trennlinie in einer Karte
    public class C3Rule : C3Page
    {
        public C3Rule() { Height = Theme.S(1); }
        protected override void OnPaint(PaintEventArgs e) { Draw.Rule(e.Graphics, 0, 0, Width); }
    }

    // Liegt während einer Überblendung über dem Inhalt. Klicks gehen hindurch.
    public abstract class C3Veil : Control
    {
        protected C3Veil()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            TabStop = false;
        }
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0084) { m.Result = (IntPtr)(-1); return; }
            base.WndProc(ref m);
        }
    }

    // Seitenwechsel: Die alte Seite blendet aus, die Karten der neuen kommen nacheinander und rücken dabei hoch
    public class C3Fade : C3Veil
    {
        Layer back, from, to;
        readonly List<Rectangle> pieces = new List<Rectangle>();
        double ms;
        int distance;

        public static void Run(Control oldPage, Control newPage) { Run(oldPage, newPage, Theme.Enter); }

        public static void Run(Control oldPage, Control newPage, int distance)
        {
            var host = oldPage.Parent;
            // Läuft noch eine Blende, wird sie durch die neue ersetzt
            var running = new List<Control>();
            foreach (Control c in host.Controls) if (c is C3Fade && c.Bounds.IntersectsWith(oldPage.Bounds)) running.Add(c);
            if (!Motion.Enabled || oldPage.Width < 1 || oldPage.Height < 1 || !oldPage.IsHandleCreated)
            {
                newPage.Visible = true; oldPage.Visible = false;
                foreach (var c in running) c.Dispose();
                return;
            }
            var f = new C3Fade { Bounds = oldPage.Bounds, Anchor = oldPage.Anchor, from = Layer.Of(oldPage), distance = distance };
            host.Controls.Add(f);
            f.BringToFront();
            f.back = Layer.Of(f);      // noch leer, also nur der Hintergrund
            f.Update();
            foreach (var c in running) c.Dispose();
            newPage.Visible = true; oldPage.Visible = false;
            f.to = Layer.Of(newPage);
            // Seitentitel und Untertitel kommen gemeinsam zuerst
            var rest = new List<Control>();
            int head = int.MaxValue;
            foreach (Control c in newPage.Controls) if (c.Visible && !(c is C3Text)) head = Math.Min(head, c.Top);
            foreach (Control c in newPage.Controls) if (c.Visible && c.Bottom > head) rest.Add(c);
            rest.Sort((a, b) => a.Top != b.Top ? a.Top.CompareTo(b.Top) : a.Left.CompareTo(b.Left));
            if (rest.Count == 0) f.pieces.Add(f.ClientRectangle);
            else if (head > 0) f.pieces.Add(new Rectangle(0, 0, f.Width, head));
            foreach (var c in rest) f.pieces.Add(c.Bounds);
            int total = Theme.Glide + Theme.Stagger * Math.Min(6, f.pieces.Count);
            Motion.Run(f, total, Theme.Linear, t => { if (t >= 1) f.Dispose(); else { f.ms = t * total; f.Invalidate(); } });
        }

        protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); if (back != null && Size != back.Bounds.Size) Dispose(); }

        protected override void OnPaintBackground(PaintEventArgs e) { if (back == null) base.OnPaintBackground(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (back == null) return;
            IntPtr dc = e.Graphics.GetHdc();
            try
            {
                back.To(dc, back.Bounds, 0, 0, 1, false);
                double gone = Motion.Ease(ms / Theme.Fast, Theme.Standard);
                if (gone < 1) from.To(dc, from.Bounds, 0, 0, 1 - gone, false);
                if (to == null) return;
                for (int i = 0; i < pieces.Count; i++)
                {
                    double t = Motion.Ease((ms - Math.Max(1, Math.Min(6, i)) * Theme.Stagger) / Theme.Glide, Theme.EaseEnter);
                    if (t > .985) t = 1;   // unsichtbarer Rest, deckend kopieren ist viel schneller
                    to.To(dc, pieces[i], pieces[i].X, pieces[i].Y + (int)Math.Round((1 - t) * distance), t, false);
                }
            }
            finally { e.Graphics.ReleaseHdc(dc); }
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (!disposing) return;
            foreach (var l in new[] { back, from, to }) if (l != null) l.Dispose();
            back = from = to = null;
        }
    }

    public class C3Card : C3Page
    {
        string title = "", sub = "";
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Title { get { return title; } set { title = value; Invalidate(true); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Sub { get { return sub; } set { sub = value; Invalidate(true); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            Draw.Smooth(e.Graphics);
            Draw.Glass(e.Graphics, new RectangleF(0, 0, Width, Height), Theme.RadiusPanel);
            int x = Theme.Pad, w = Width - 2 * Theme.Pad;
            if (e.ClipRectangle.Top > Theme.S(48)) return;
            Draw.Middle(e.Graphics, title, Theme.Heading, new Rectangle(x, sub == "" ? 0 : Theme.S(8), w, Theme.S(sub == "" ? 48 : 24)), Theme.Text, TextFormatFlags.Left);
            Draw.Middle(e.Graphics, sub, Theme.Caption, new Rectangle(x, Theme.S(30), w, Theme.S(16)), Theme.TextMuted, TextFormatFlags.Left);
        }
    }

    // Kennzahlen in einer Karte, durch Linien getrennt
    public class C3Stats : C3Card
    {
        readonly List<string[]> stats = new List<string[]>();
        public void Add(string label, string value, string meta, string tone) { stats.Add(new[] { label, value, meta, tone }); Invalidate(); }
        public void Set(int index, string value) { stats[index][1] = value; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int pad = Theme.Pad, w = (Width - pad) / Math.Max(1, stats.Count);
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

    // Karte mit Titel und Zeilen: Name, Status mit Punkt, rechts ein Wert. Skeleton und Inhalt tauschen Zeile für Zeile.
    public class C3List : C3Card
    {
        readonly List<string[]> rows = new List<string[]>();
        readonly object swap = new object(), shimmer = new object();
        double glow, phase, handoff = 1;   // handoff: 0 Skeleton, 1 Inhalt
        bool loading;
        public int Limit = 6;

        public static int RowH { get { return Theme.S(40); } }
        public void Add(string name, string status, string tone, string value) { rows.Add(new[] { name, status, tone, value }); Invalidate(); }

        // Neue Zeile oben einfügen. Sie leuchtet kurz auf und klingt aus.
        public void Prepend(string name, string status, string tone, string value)
        {
            rows.Insert(0, new[] { name, status, tone, value });
            if (rows.Count > Limit) rows.RemoveRange(Limit, rows.Count - Limit);
            Motion.Run(this, Theme.Loop, Theme.Standard, t => { glow = 1 - t; Invalidate(); });
        }

        public void Remove(string name) { rows.RemoveAll(r => r[0] == name); Invalidate(); }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Loading
        {
            get { return loading; }
            set
            {
                if (loading == value) return;
                loading = value;
                double from = handoff, to = loading ? 0 : 1;
                Animate();
                Motion.Run(swap, Theme.Slow + Theme.Stagger * Math.Max(0, rows.Count - 1), Theme.Linear, t =>
                {
                    handoff = Motion.Mix(from, to, t);
                    if (t >= 1 && !loading) Motion.Stop(shimmer);
                    Invalidate();
                });
            }
        }

        void Animate()
        {
            if (!Visible) Motion.Stop(shimmer);
            else if (loading) Motion.Repeat(shimmer, Theme.Loop, t => { phase = t; Invalidate(); });
        }
        protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); if (loading) Animate(); }
        protected override void Dispose(bool disposing) { Motion.Stop(shimmer); Motion.Stop(swap); base.Dispose(disposing); }

        // Anteil des Inhalts in dieser Zeile
        double Shown(int row)
        {
            double total = Theme.Slow + Theme.Stagger * Math.Max(0, rows.Count - 1);
            double ms = (loading ? 1 - handoff : handoff) * total - row * Theme.Stagger;
            double t = Motion.Ease(ms / Theme.Slow, Theme.Standard);
            return loading ? 1 - t : t;
        }

        void Bar(Graphics g, int x, int y, int w, double alpha)
        {
            int h = Theme.S(10);
            var r = new RectangleF(x, y - h / 2, w, h);
            Draw.Fill(g, r, Theme.RadiusCheck, Motion.Fade(Theme.Skeleton, alpha));
            if (!Motion.Enabled) return;
            // Ein heller Streifen läuft über die ganze Breite der Karte
            float band = Width * .5f, at = (float)(Motion.Ease(phase, new[] { .42, 0, .58, 1 }) * (Width + band) - band);
            var state = g.Save();
            using (var p = Draw.Rounded(r, Theme.RadiusCheck))
            using (var b = new LinearGradientBrush(new RectangleF(at - 1, r.Y, band + 2, r.Height), Color.Empty, Color.Empty, 0f))
            {
                var c = Motion.Fade(Theme.BorderDefault, alpha);
                b.InterpolationColors = new ColorBlend { Colors = new[] { Color.FromArgb(0, c), c, Color.FromArgb(0, c) }, Positions = new[] { 0f, .5f, 1f } };
                g.SetClip(new RectangleF(at, r.Y, band, r.Height), CombineMode.Intersect);
                g.FillPath(b, p);
            }
            g.Restore(state);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            int pad = Theme.Pad, top = Theme.S(48), inner = Width - 2 * pad;
            int nameW = (int)(inner * .40), statusW = (int)(inner * .34);
            for (int i = 0; i < rows.Count; i++)
            {
                int y = top + i * RowH, mid = y + RowH / 2;
                if (y > e.ClipRectangle.Bottom) break;
                var r = rows[i];
                double on = handoff >= 1 ? 1 : handoff <= 0 ? 0 : Shown(i);
                if (i == 0 && glow > 0)
                    Draw.Fill(g, new RectangleF(Theme.S(8), y + Theme.S(1), Width - Theme.S(16), RowH - Theme.S(1)), Theme.RadiusItem, Motion.Fade(Theme.Active, glow));
                Draw.Rule(g, pad, y, inner);
                if (on < 1)
                {
                    double off = Math.Max(0, 1 - 2 * on);
                    Bar(g, pad, mid, (int)(nameW * (.72 - .1 * (i % 3))), off);
                    Draw.Fill(g, new RectangleF(pad + nameW, mid - Theme.S(4), Theme.S(8), Theme.S(8)), 99, Motion.Fade(Theme.Skeleton, off));
                    Bar(g, pad + nameW + Theme.S(16), mid, (int)(statusW * (.5 + .1 * (i % 2))), off);
                    Bar(g, pad + inner - Theme.S(48), mid, Theme.S(48), off);
                    if (on <= .5) continue;
                    on = 2 * on - 1;
                }
                // Text kann GDI nicht durchscheinend zeichnen, deshalb nähert sich die Farbe der Fläche an
                Func<Color, Color> ink = c => on >= 1 ? c : Motion.Lerp(Theme.Over(Theme.Panel, Theme.Canvas), c, on);
                // Lange Namen brechen um, statt abgeschnitten zu werden
                var nameBox = new Rectangle(pad, y, nameW - Theme.S(8), RowH);
                if (Draw.Measure(r[0], Theme.Label) <= nameBox.Width) Draw.Middle(g, r[0], Theme.Label, nameBox, ink(Theme.Text), TextFormatFlags.Left);
                else
                {
                    int h = Draw.WrapHeight(r[0], Theme.Label, nameBox.Width);
                    Draw.Wrap(g, r[0], Theme.Label, new Rectangle(pad, y + (RowH - h) / 2, nameBox.Width, h), ink(Theme.Text), TextFormatFlags.Left);
                }
                Draw.Dot(g, pad + nameW, mid, Motion.Fade(Theme.Dot(r[2]), on));
                Draw.Middle(g, r[1], Theme.Caption, new Rectangle(pad + nameW + Theme.S(16), y, statusW, RowH), ink(Theme.TextSecondary), TextFormatFlags.Left, Theme.Label);
                Draw.Middle(g, r[3], Theme.Caption, new Rectangle(pad, y, inner, RowH), ink(Theme.TextMuted), TextFormatFlags.Right, Theme.Label);
            }
        }
    }

    // Bedienelemente ------------------------------------------------------------

    // Basis für alles Bedienbare. Rundherum bleiben 4 px für den Fokusring mit 2 px Abstand.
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

        public RectangleF Face { get { return new RectangleF(Ring, Ring, Width - 2 * Ring, Height - 2 * Ring); } }
        // Sichtbare Fläche am Bildschirm, für Menüs und Tooltips
        public Rectangle ScreenFace { get { return RectangleToScreen(Rectangle.Round(Face)); } }

        protected void PaintRing(Graphics g, RectangleF r, float radius)
        {
            if (!Focused || !ShowFocusCues) return;
            radius = Math.Min(radius, Math.Min(r.Width, r.Height) / 2);
            r.Inflate(Ring, Ring);
            Draw.Stroke(g, r, radius + Ring, Theme.Focus, Theme.S(2));
        }

        protected virtual void StateChanged() { Invalidate(); }
        protected bool ByMouse(EventArgs e) { return e is MouseEventArgs; }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); Hovered = true; StateChanged(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); Hovered = false; StateChanged(); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            Focus(); Armed = true; StateChanged();
        }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); if (e.Button == MouseButtons.Left) { Armed = false; StateChanged(); } }
        protected virtual Cursor Pointer { get { return Cursors.Hand; } }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Armed = Hovered = false; Cursor = Enabled ? Pointer : Cursors.Default; StateChanged(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Armed = false; StateChanged(); Invalidate(); }
        protected override void OnChangeUICues(UICuesEventArgs e) { base.OnChangeUICues(e); Invalidate(); }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

        // Nur die linke Taste löst aus. Control meldet sonst auch Rechtsklicks als Click.
        protected sealed override void OnClick(EventArgs e)
        {
            var m = e as MouseEventArgs;
            if (m != null && m.Button != MouseButtons.Left) return;
            // Windows meldet den Klick vor dem Loslassen. Ein Dialog im Klick ließe den Button sonst gedrückt stehen.
            if (Armed) { Armed = false; StateChanged(); }
            Trigger(e);
        }
        protected virtual void Trigger(EventArgs e) { base.OnClick(e); }

        protected virtual bool IsTrigger(Keys k) { return k == Keys.Space || k == Keys.Enter; }
        protected override void OnKeyDown(KeyEventArgs e) { base.OnKeyDown(e); if (IsTrigger(e.KeyCode) && !Armed) { Armed = true; StateChanged(); } }
        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            if (!IsTrigger(e.KeyCode) || !Armed) return;
            Armed = false; StateChanged();
            OnClick(EventArgs.Empty);
        }
        public void PerformClick() { if (Enabled) OnClick(EventArgs.Empty); }

        // Für Bildschirmleser: Zustand und Standardaktion
        protected virtual AccessibleStates ExtraState { get { return AccessibleStates.None; } }
        protected virtual string ExtraValue { get { return null; } }
        protected override AccessibleObject CreateAccessibilityInstance() { return new Access(this); }
        class Access : ControlAccessibleObject
        {
            readonly C3Interactive c;
            public Access(C3Interactive owner) : base(owner) { c = owner; }
            public override AccessibleStates State { get { return base.State | c.ExtraState; } }
            public override string Value { get { return c.ExtraValue ?? base.Value; } }
            public override string DefaultAction { get { return "Drücken"; } }
            public override void DoDefaultAction() { c.PerformClick(); }
        }
    }

    public enum C3Kind { Secondary, Primary, Ghost, Danger }

    public class C3Button : C3Interactive
    {
        C3Kind kind; string icon = ""; bool busy, dropped, locked;
        Color current, target;
        double press, spin, angle;
        readonly object pressKey = new object(), spinKey = new object(), dropKey = new object();
        public bool Dropdown;      // Pfeil rechts, der Button öffnet ein Menü
        public string Tone = "";   // Farbe des Symbols, sonst wie der Text

        public C3Button() { AccessibleRole = AccessibleRole.PushButton; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public C3Kind Kind { get { return kind; } set { kind = value; current = target = Wanted; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Icon { get { return icon; } set { icon = value; Invalidate(); } }

        // Ladekreis links, der Button bleibt gesperrt
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Busy
        {
            get { return busy; }
            set { if (busy == value) return; busy = value; Cursor = busy ? Cursors.AppStarting : Cursors.Hand; Animate(); StateChanged(); Invalidate(); }
        }

        // Breite passend zum Inhalt
        public int FitWidth(int height)
        {
            if (Text == "") return height;
            int pad = height <= Theme.S(28) ? 12 : height >= Theme.S(40) ? 20 : 16;
            return Draw.Measure(Text, Theme.Label) + Theme.S(2 * pad) + (icon != "" || busy ? Theme.S(24) : 0) + (Dropdown ? Theme.S(22) : 0);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool Dropped
        {
            set
            {
                if (dropped == value) return;
                dropped = value;
                double from = angle, to = value ? 180 : 0;
                Motion.Run(dropKey, Theme.Normal, Theme.Standard, t => { angle = Motion.Mix(from, to, t); Invalidate(); });
                StateChanged();
            }
        }

        Color Wanted
        {
            get
            {
                bool down = Armed && !busy, over = (Hovered || dropped) && !busy;
                if (!Enabled) return Theme.Disabled;
                switch (kind)
                {
                    case C3Kind.Primary: return down ? Theme.AccentPressed : over ? Theme.AccentHover : Theme.Accent;
                    case C3Kind.Danger: return down || over ? Theme.DangerSolidHover : Theme.DangerSolid;
                    case C3Kind.Ghost: return down || over ? Theme.Line : Motion.Fade(Theme.Line, 0);
                    default: return down ? Theme.ControlPressed : over ? Theme.ControlHover : Theme.Control;
                }
            }
        }

        void Animate()
        {
            if (busy && Visible) Motion.Repeat(spinKey, Theme.Spin, true, t => { spin = t; Invalidate(); });
            else Motion.Stop(spinKey);
        }
        protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); Animate(); }
        protected override void Dispose(bool disposing) { Motion.Stop(spinKey); Motion.Stop(pressKey); Motion.Stop(dropKey); base.Dispose(disposing); }
        protected override void OnCreateControl() { base.OnCreateControl(); locked = !Enabled; current = target = Wanted; }
        protected override void Trigger(EventArgs e) { if (!busy) base.Trigger(e); }

        protected override void StateChanged()
        {
            double from = press, to = Armed && !busy ? 1 : 0;
            if (Math.Abs(from - to) > .001) Motion.Run(pressKey, Theme.Instant, Theme.Standard, t => { press = Motion.Mix(from, to, t); Invalidate(); });
            Color a = current, b = Wanted;
            if (b == target) return;
            target = b;
            bool switched = locked != !Enabled;   // Sperren und Freigeben wirkt sofort, sonst blitzt die Fläche nach
            locked = !Enabled;
            Motion.Run(this, switched ? 0 : Armed ? Theme.Instant : Theme.Fast, Theme.Standard, t => { current = Motion.Lerp(a, b, t); Invalidate(); });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            var f = Face;
            if (press > 0 && Motion.Enabled) f.Inflate((float)(-f.Width * (1 - Theme.Press) / 2 * press), (float)(-f.Height * (1 - Theme.Press) / 2 * press));
            Draw.Fill(g, f, f.Height, current);
            if (kind == C3Kind.Secondary && Enabled) Draw.Stroke(g, f, f.Height, Theme.Line, Theme.S(1));
            PaintRing(g, Face, Face.Height);

            var ink = !Enabled ? Theme.TextDisabled : kind == C3Kind.Primary ? Theme.OnAccent : kind == C3Kind.Danger ? Color.White :
                kind == C3Kind.Ghost ? Motion.Lerp(Theme.TextSecondary, Theme.Text, current.A / (double)Theme.Line.A) : Theme.Text;
            bool lead = icon != "" || busy;
            int size = Theme.S(16), gap = Text == "" ? 0 : Theme.S(8), text = Draw.Measure(Text, Theme.Label);
            int total = text + (lead ? size + gap : 0) + (Dropdown ? Theme.S(22) : 0);
            int x = (Width - total) / 2, y = (Height - size) / 2;
            if (busy) Draw.Spinner(g, new RectangleF(x + Theme.S(1), y + Theme.S(1), size - Theme.S(2), size - Theme.S(2)), ink, spin);
            else if (icon != "") Icons.Paint(g, icon, x, y, Enabled && Tone != "" ? Theme.Tone(Tone) : ink);
            if (lead) x += size + gap;
            Draw.Middle(g, Text, Theme.Label, new Rectangle(x, 0, text + Theme.S(4), Height), ink, TextFormatFlags.Left);
            if (Dropdown) Icons.Paint(g, "chevron", x + text + Theme.S(6), y, ink, 16, (float)angle);
        }
    }

    // Halten zum Bestätigen. Held nach voller Haltezeit, Click bei kurzem Klick für die Rückfrage.
    public class C3HoldButton : C3Interactive
    {
        double fill, press;
        Stopwatch held;
        bool done;
        public event EventHandler Held;
        readonly object pressKey = new object();

        public C3HoldButton() { AccessibleRole = AccessibleRole.PushButton; }
        public int FitWidth() { return Draw.Measure(Text, Theme.Label) + Theme.S(32 + 24); }

        protected override void StateChanged()
        {
            Invalidate();
            if (Armed && held == null)
            {
                held = Stopwatch.StartNew(); done = false;
                double from = fill;
                Motion.Run(this, (int)(Theme.Hold * (1 - from)), 0, Theme.Linear, t =>
                {
                    fill = Motion.Mix(from, 1, t); Invalidate();
                    if (t < 1) return;
                    done = true;
                    Motion.Post(delegate { if (Held != null && !IsDisposed) Held(this, EventArgs.Empty); });
                }, true);
                Press(1);
            }
            else if (!Armed && held != null)
            {
                double from = fill;
                Motion.Run(this, Theme.Normal, Theme.Standard, t => { fill = Motion.Mix(from, 0, t); Invalidate(); });
                Press(0);
                if (held.ElapsedMilliseconds > 350) done = true;   // länger gehalten und abgebrochen ist kein Klick
                held = null;
            }
        }
        void Press(double to) { double from = press; Motion.Run(pressKey, Theme.Instant, Theme.Standard, t => { press = Motion.Mix(from, to, t); Invalidate(); }); }
        protected override void Trigger(EventArgs e) { if (done) { done = false; return; } base.Trigger(e); }
        protected override void Dispose(bool disposing) { Motion.Stop(pressKey); base.Dispose(disposing); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            var f = Face;
            if (Motion.Enabled) f.Inflate((float)(-f.Width * (1 - Theme.Press) / 2 * press), (float)(-f.Height * (1 - Theme.Press) / 2 * press));
            Draw.Fill(g, f, f.Height, Theme.DangerSubtle);
            Draw.Stroke(g, f, f.Height, Hovered ? Theme.Danger : Theme.DangerBorder, Theme.S(1));
            PaintRing(g, Face, Face.Height);
            Content(g, Theme.Danger);
            if (fill <= 0) return;
            var state = g.Save();
            g.SetClip(new RectangleF(f.X, f.Y, (float)Math.Round(f.Width * fill), f.Height), CombineMode.Intersect);
            Draw.Fill(g, f, f.Height, Theme.DangerSolid);
            Content(g, Color.White);
            g.Restore(state);
        }
        void Content(Graphics g, Color ink)
        {
            int size = Theme.S(16), text = Draw.Measure(Text, Theme.Label), x = (Width - text - size - Theme.S(8)) / 2;
            Icons.Paint(g, "trash", x, (Height - size) / 2, ink);
            Draw.Middle(g, Text, Theme.Label, new Rectangle(x + size + Theme.S(8), 0, text + Theme.S(4), Height), ink, TextFormatFlags.Left | TextFormatFlags.PreserveGraphicsClipping);
        }
    }

    // Button wird Fortschritt: Die Fläche sinkt zum Balken zusammen und kommt als Ergebnis zurück
    public class C3ProgressButton : C3Interactive
    {
        public string DoneText = "Fertig", RetryText = "Erneut versuchen";
        public bool Primary;
        string state = "", shown;           // "", running, done, error
        double morph, value, target, heat, swap = 1;
        Color face;
        readonly object valueKey = new object(), heatKey = new object(), swapKey = new object(), faceKey = new object();
        System.Windows.Forms.Timer back, finish;

        public C3ProgressButton() { AccessibleRole = AccessibleRole.PushButton; }
        public string State { get { return state; } }
        protected override string ExtraValue { get { return state == "running" ? (int)Math.Round(target * 100) + " %" : null; } }

        Color Base { get { return state == "error" ? Theme.DangerSolid : Primary ? Theme.Accent : Theme.Over(Theme.Control, Theme.Over(Theme.Panel, Theme.Canvas)); } }
        protected override void OnCreateControl() { base.OnCreateControl(); face = Base; shown = Text; }

        void Halt() { foreach (var x in new[] { back, finish }) if (x != null) x.Dispose(); back = finish = null; }
        protected override void OnTextChanged(EventArgs e) { if (state == "") shown = Text; base.OnTextChanged(e); }
        public void Start() { Halt(); value = target = 0; Go("running", "0 %"); }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double Progress
        {
            get { return target; }
            set
            {
                if (state != "running") return;
                target = Math.Max(0, Math.Min(1, value));
                double from = this.value;
                Motion.Run(valueKey, Theme.Slow, Theme.Standard, t => { this.value = Motion.Mix(from, target, t); Invalidate(); });
            }
        }
        public void Finish()
        {
            Progress = 1;
            Halt();
            finish = Motion.Later(Motion.Enabled ? Theme.Slow : 1, delegate
            {
                finish = null;
                if (IsDisposed || state != "running") return;
                Go("done", DoneText);
                back = Motion.Later(2200, delegate { back = null; if (!IsDisposed && state == "done") Go("", Text); });
            });
        }
        public void Fail() { Halt(); Go("error", RetryText); }

        void Go(string next, string label)
        {
            bool wasRunning = state == "running";
            state = next;
            Cursor = state == "running" ? Cursors.AppStarting : Cursors.Hand;
            double from = morph, to = state == "running" ? 1 : 0;
            Motion.Run(this, Theme.Glide, Theme.Liquid, t => { morph = Motion.Mix(from, to, t); Invalidate(); });
            Color a = face, b = state == "running" ? Theme.Track : Base;
            if (wasRunning && state != "error") a = Theme.Accent;   // der volle Balken wird wieder zur Fläche
            Motion.Run(faceKey, Theme.Normal, Theme.Standard, t => { face = Motion.Lerp(a, b, t); Invalidate(); });
            shown = label;
            Motion.Run(swapKey, Theme.Normal, Theme.EaseEnter, t => { swap = t; Invalidate(); });
        }

        protected override void Trigger(EventArgs e) { if (state != "running") base.Trigger(e); }
        protected override void StateChanged()
        {
            double from = heat, to = state == "running" ? 0 : Armed ? -1 : Hovered ? 1 : 0;
            Motion.Run(heatKey, Theme.Fast, Theme.Standard, t => { heat = Motion.Mix(from, to, t); Invalidate(); });
        }
        protected override void Dispose(bool disposing)
        {
            foreach (var k in new[] { valueKey, heatKey, swapKey, faceKey }) Motion.Stop(k);
            Halt();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            var f = Face;
            float barH = Theme.S(8), top = f.Bottom - Theme.S(4) - barH;
            var bar = new RectangleF(f.X, (float)Motion.Mix(f.Y, top, morph), f.Width, (float)Motion.Mix(f.Height, barH, morph));
            var c = face;
            if (state == "error") c = Motion.Lerp(c, Theme.DangerSolidHover, Math.Abs(heat));
            else if (Primary) c = Motion.Lerp(c, heat < 0 ? Theme.AccentPressed : Theme.AccentHover, Math.Abs(heat));
            else c = Motion.Lerp(c, heat < 0 ? Theme.ControlPressed : Theme.ControlHover, Math.Abs(heat));
            Draw.Fill(g, bar, bar.Height, c);
            if (!Primary && state != "error") Draw.Stroke(g, bar, bar.Height, Motion.Fade(Theme.Line, 1 - morph), Theme.S(1));
            if (state == "running" && value > 0)
            {
                // Der Balken schiebt sich in der runden Spur vor
                var s = g.Save();
                using (var p = Draw.Rounded(bar, bar.Height))
                using (var b = new SolidBrush(Theme.Accent))
                {
                    float w = (float)Math.Max(bar.Height, bar.Width * value);
                    if (w >= bar.Width) g.FillPath(b, p); else Draw.Fill(g, new RectangleF(bar.X, bar.Y, w, bar.Height), bar.Height, Theme.Accent);
                }
                g.Restore(s);
            }
            PaintRing(g, Face, Face.Height);
            string text = state == "running" ? (int)Math.Round(value * 100) + " %" : shown;
            var under = Theme.Over(Theme.Panel, Theme.Canvas);
            var ink = state == "running" ? Theme.TextSecondary : state == "error" ? Color.White : Primary ? Theme.OnAccent : Theme.Text;
            ink = Motion.Lerp(morph > .5 ? under : c, ink, swap);
            bool tick = state == "done";
            int size = Theme.S(16), tw = Draw.Measure(text, Theme.Label), total = tw + (tick ? size + Theme.S(8) : 0), x = (Width - total) / 2;
            int shift = -(int)Math.Round(Theme.S(7) * morph);
            if (tick) { Icons.Paint(g, "check", x, (Height - size) / 2 + shift, ink); x += size + Theme.S(8); }
            Draw.Middle(g, text, Theme.Label, new Rectangle(x, shift, tw + Theme.S(4), Height), ink, TextFormatFlags.Left);
        }
    }

    // Schalter: Der Knopf wird beim Drücken breiter, streckt sich unterwegs und wird dabei etwas flacher
    public class C3Switch : C3Interactive
    {
        bool on;
        float left, right;       // Weg der beiden Kanten, 0 bis 1
        double squash, press, tint;
        readonly object squashKey = new object(), pressKey = new object(), tintKey = new object();
        public event EventHandler CheckedChanged;

        public C3Switch() { AccessibleRole = AccessibleRole.CheckButton; }
        protected override AccessibleStates ExtraState { get { return on ? AccessibleStates.Checked : AccessibleStates.None; } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Checked
        {
            get { return on; }
            set
            {
                if (on == value) return;
                on = value;
                float a = on ? 1 : 0;
                if (IsHandleCreated && Visible)
                {
                    Motion.Slide(this, left, right, a, a, (l, r) => { left = l; right = r; Invalidate(); });
                    Motion.Run(squashKey, Theme.Glide, Theme.Linear, t => { squash = Math.Sin(Math.PI * Math.Pow(t, .7)); Invalidate(); });
                    double from = tint;
                    Motion.Run(tintKey, Theme.Slow, Theme.Standard, t => { tint = Motion.Mix(from, a, t); Invalidate(); });
                }
                else { left = right = a; tint = a; Invalidate(); }
                if (IsHandleCreated) AccessibilityNotifyClients(AccessibleEvents.StateChange, -1);
                if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
            }
        }
        protected override void Trigger(EventArgs e) { Checked = !Checked; base.Trigger(e); }
        protected override void StateChanged()
        {
            double from = press, to = Armed ? 1 : 0;
            if (from != to) Motion.Run(pressKey, Theme.Normal, Theme.Liquid, t => { press = Motion.Mix(from, to, t); Invalidate(); });
            Invalidate();
        }
        protected override void Dispose(bool disposing) { Motion.Stop(squashKey); Motion.Stop(pressKey); Motion.Stop(tintKey); base.Dispose(disposing); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            var f = Face;
            Draw.Fill(g, f, f.Height, Enabled ? Motion.Lerp(Theme.Track, Theme.Accent, tint) : Theme.Disabled);
            Draw.Stroke(g, f, f.Height, Motion.Fade(Theme.Line, 1 - tint), Theme.S(1));
            float gap = Theme.S(3), d = f.Height - 2 * gap, travel = f.Width - 2 * gap - d, wide = Theme.S(3) * (float)press;
            float x0 = f.X + gap + travel * left - wide * (float)tint, x1 = f.X + gap + d + travel * right + wide * (float)(1 - tint);
            float h = d * (float)(1 - (1 - Theme.Squash) * squash * (Motion.Enabled ? 1 : 0));
            Draw.Fill(g, new RectangleF(x0, f.Y + f.Height / 2 - h / 2, Math.Max(d * .6f, x1 - x0), h), d,
                Enabled ? Motion.Lerp(Theme.TextSecondary, Theme.OnAccent, tint) : Theme.TextDisabled);
            PaintRing(g, f, f.Height);
        }
    }

    // Checkbox mit Beschriftung. Der Haken zeichnet sich.
    public class C3Check : C3Interactive
    {
        protected bool on; protected double amount; double heat;
        readonly object heatKey = new object();
        public event EventHandler CheckedChanged;
        public C3Check() { AccessibleRole = AccessibleRole.CheckButton; }
        protected override AccessibleStates ExtraState { get { return on ? AccessibleStates.Checked : AccessibleStates.None; } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual bool Checked
        {
            get { return on; }
            set
            {
                if (on == value) return;
                on = value;
                double from = amount, to = on ? 1 : 0;
                if (IsHandleCreated && Visible) Motion.Run(this, Theme.Fast, Theme.EaseEnter, t => { amount = Motion.Mix(from, to, t); Invalidate(); });
                else { amount = to; Invalidate(); }
                if (IsHandleCreated) AccessibilityNotifyClients(AccessibleEvents.StateChange, -1);
                if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
            }
        }
        public int FitWidth() { return Theme.S(26) + Draw.Measure(Text, Theme.Body) + Theme.S(2); }
        protected override bool IsTrigger(Keys k) { return k == Keys.Space; }
        protected override void Trigger(EventArgs e) { Checked = !Checked; base.Trigger(e); }
        protected override void StateChanged()
        {
            double from = heat, to = Hovered ? 1 : 0;
            if (from != to) Motion.Run(heatKey, Theme.Fast, Theme.Standard, t => { heat = Motion.Mix(from, to, t); Invalidate(); });
            Invalidate();
        }
        protected override void Dispose(bool disposing) { Motion.Stop(heatKey); base.Dispose(disposing); }

        protected RectangleF Box { get { float s = Theme.S(18); return new RectangleF(Ring, (Height - s) / 2f, s, s); } }
        protected virtual float Corner { get { return Theme.RadiusCheck; } }
        protected virtual void Mark(Graphics g, RectangleF b, Color c)
        {
            // Haken in zwei Strichen, so weit gezeichnet wie der Fortschritt
            float u = b.Width / 18f;
            var a = new PointF(b.X + 5 * u, b.Y + 9.4f * u); var m = new PointF(b.X + 7.9f * u, b.Y + 12.2f * u); var z = new PointF(b.X + 13.2f * u, b.Y + 6.2f * u);
            double t = amount * 3;
            using (var pen = new Pen(c, 2f * u) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                if (t <= 0.02) return;
                if (t < 1) { g.DrawLine(pen, a, new PointF(a.X + (m.X - a.X) * (float)t, a.Y + (m.Y - a.Y) * (float)t)); return; }
                float k = (float)Math.Min(1, (t - 1) / 2);
                g.DrawLines(pen, new[] { a, m, new PointF(m.X + (z.X - m.X) * k + .01f, m.Y + (z.Y - m.Y) * k) });
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            var b = Box;
            var full = Motion.Lerp(Theme.Accent, Theme.AccentHover, heat);
            Draw.Fill(g, b, Corner, Enabled ? Motion.Lerp(Theme.Field, full, amount) : Theme.Disabled);
            Draw.Stroke(g, b, Corner, !Enabled ? Theme.BorderSubtle : Motion.Lerp(Motion.Lerp(Theme.BorderControl, Theme.TextMuted, heat), full, amount), Theme.S(1));
            Mark(g, b, Enabled ? Theme.OnAccent : Theme.TextDisabled);
            PaintRing(g, b, Corner);
            Draw.Middle(g, Text, Theme.Body, new Rectangle((int)b.Right + Theme.S(8), 0, Width, Height), Enabled ? Theme.Text : Theme.TextDisabled, TextFormatFlags.Left);
        }
    }

    // Eine Wahl aus wenigen. Radios im selben Behälter gehören zusammen, Pfeiltasten wechseln.
    public class C3Radio : C3Check
    {
        public C3Radio() { AccessibleRole = AccessibleRole.RadioButton; TabStop = false; }
        public override bool Checked
        {
            get { return base.Checked; }
            set
            {
                if (value && Parent != null) foreach (Control c in Parent.Controls) { var r = c as C3Radio; if (r == null || r == this) continue; r.Checked = false; r.TabStop = false; }
                base.Checked = value; TabStop = value;
            }
        }
        protected override float Corner { get { return Theme.S(9); } }
        // Ist nichts gewählt, bleibt die Gruppe über ihr erstes Radio mit Tab erreichbar
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (Parent == null) return;
            C3Radio first = null;
            foreach (Control c in Parent.Controls) { var r = c as C3Radio; if (r == null) continue; if (r.Checked) return; if (first == null) first = r; }
            if (first != null) first.TabStop = true;
        }
        protected override void Mark(Graphics g, RectangleF b, Color c)
        {
            float d = Theme.S(8) * (float)amount;
            using (var brush = new SolidBrush(c)) if (d > 0) g.FillEllipse(brush, b.X + (b.Width - d) / 2, b.Y + (b.Height - d) / 2, d, d);
        }
        protected override void Trigger(EventArgs e) { if (!Checked) base.Trigger(e); }
        protected override bool IsInputKey(Keys k) { return k == Keys.Up || k == Keys.Down || k == Keys.Left || k == Keys.Right || base.IsInputKey(k); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            int step = e.KeyCode == Keys.Down || e.KeyCode == Keys.Right ? 1 : e.KeyCode == Keys.Up || e.KeyCode == Keys.Left ? -1 : 0;
            if (step == 0) return;
            var all = new List<C3Radio>();
            foreach (Control c in Parent.Controls) { var r = c as C3Radio; if (r != null && r.Enabled) all.Add(r); }
            var next = all[(all.IndexOf(this) + step + all.Count) % all.Count];
            next.Checked = true; next.Focus();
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

        public C3Nav() { AccessibleRole = AccessibleRole.PageTabList; AccessibleName = "Hauptnavigation"; }

        static int ItemH { get { return Theme.ControlMd; } }
        static int Step { get { return ItemH + Theme.S(2); } }
        public int Selected { get { return selected; } }
        public int FitHeight { get { return items.Count * Step - Theme.S(2); } }
        public void Add(string text, string icon) { items.Add(new Item { Text = text, Icon = icon }); top = 0; bottom = ItemH; }
        public void SetCount(int index, string count) { items[index].Count = count; Invalidate(); }

        protected override string ExtraValue { get { return items.Count == 0 ? "" : items[selected].Text; } }

        public void Select(int index)
        {
            if (index < 0 || index >= items.Count || index == selected) return;
            selected = index;
            if (IsHandleCreated) AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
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
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) Select(Hit(e.Location)); }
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
            Draw.Smooth(g);
            float w = Width - 2 * Ring;
            Draw.Marker(g, new RectangleF(Ring, Ring + top, w, bottom - top), Theme.RadiusItem, Theme.Active);
            for (int i = 0; i < items.Count; i++)
            {
                var r = new Rectangle(Ring, Ring + i * Step, (int)w, ItemH);
                var item = items[i];
                // Anteil der Markierung über diesem Eintrag, so wechselt die Farbe mit der gleitenden Fläche
                double on = Math.Max(0, Math.Min(bottom, i * Step + ItemH) - Math.Max(top, i * Step)) / ItemH;
                Draw.Fill(g, r, Theme.RadiusItem, Motion.Fade(Theme.Line, item.Heat * (1 - on)));
                Icons.Paint(g, item.Icon, r.X + Theme.S(12), r.Y + (ItemH - Theme.S(16)) / 2, Motion.Lerp(Theme.TextMuted, Theme.AccentText, on));
                Draw.Middle(g, item.Text, Theme.Body, new Rectangle(r.X + Theme.S(40), r.Y, r.Width - Theme.S(40), r.Height),
                    Motion.Lerp(Theme.TextSecondary, Theme.Text, Math.Max(on, item.Heat)), TextFormatFlags.Left);
                if (item.Count == "") continue;
                int h = Theme.S(18), cw = Math.Max(Theme.S(20), Draw.Measure(item.Count, Theme.Caption) + Theme.S(12));
                var c = new Rectangle(r.Right - Theme.S(12) - cw, r.Y + (ItemH - h) / 2, cw, h);
                Draw.Fill(g, c, c.Height, Theme.Line);
                Draw.Middle(g, item.Count, Theme.Caption, c, Theme.TextSecondary, TextFormatFlags.HorizontalCenter, Theme.Body);
            }
            PaintRing(g, new RectangleF(Ring, Ring + selected * Step, w, ItemH), Theme.RadiusItem);
        }
    }

    public enum C3TabStyle { Track, Segment, Line }

    // Tabs mit runder Spur, segmentierte Auswahl oder Tabs mit Linie. Die Markierung gleitet und streckt sich.
    public class C3Tabs : C3Interactive
    {
        readonly List<string> items = new List<string>();
        readonly List<object> keys = new List<object>();
        readonly List<double> heat = new List<double>();
        int selected, hover = -1;
        float x0 = -1, x1;
        public C3TabStyle Style = C3TabStyle.Track;
        public event EventHandler SelectedChanged;

        public C3Tabs() { AccessibleRole = AccessibleRole.PageTabList; }
        int Inset { get { return Style == C3TabStyle.Line ? 0 : Theme.S(3); } }
        int Pad { get { return Theme.S(Style == C3TabStyle.Segment ? 12 : 16); } }
        public int Selected { get { return selected; } }
        public void Add(string text) { items.Add(text); keys.Add(new object()); heat.Add(0); x0 = -1; }
        protected override string ExtraValue { get { return items.Count == 0 ? "" : items[selected]; } }
        public int FitWidth() { int w = 2 * Inset; foreach (var t in items) w += Draw.Measure(t, Theme.Label) + 2 * Pad; return w; }

        RectangleF Tab(int index)
        {
            float x = Ring + Inset;
            for (int i = 0; i < index; i++) x += Draw.Measure(items[i], Theme.Label) + 2 * Pad;
            return new RectangleF(x, Ring + Inset, Draw.Measure(items[index], Theme.Label) + 2 * Pad, Height - 2 * Ring - 2 * Inset);
        }

        public void Select(int index)
        {
            if (index < 0 || index >= items.Count || index == selected) return;
            if (x0 < 0) { var s = Tab(selected); x0 = s.X; x1 = s.Right; }
            selected = index;
            if (IsHandleCreated) AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
            var to = Tab(index);
            Motion.Slide(this, x0, x1, to.X, to.Right, (a, b) => { x0 = a; x1 = b; Invalidate(); });
            if (SelectedChanged != null) SelectedChanged(this, EventArgs.Empty);
        }

        int Hit(Point p) { for (int i = 0; i < items.Count; i++) if (Tab(i).Contains(p)) return i; return -1; }
        void Warm(int i, double to)
        {
            if (i < 0) return;
            double from = heat[i];
            Motion.Run(keys[i], Theme.Fast, Theme.Standard, t => { heat[i] = Motion.Mix(from, to, t); Invalidate(); });
        }
        void SetHover(int i) { if (i == hover) return; Warm(hover, 0); Warm(i, 1); hover = i; }
        protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); int h = Hit(e.Location); Cursor = h < 0 ? Cursors.Default : Cursors.Hand; SetHover(h); }
        protected override void OnMouseLeave(EventArgs e) { SetHover(-1); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) Select(Hit(e.Location)); }
        protected override bool IsInputKey(Keys k) { return k == Keys.Left || k == Keys.Right || base.IsInputKey(k); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Left) Select((selected - 1 + items.Count) % items.Count);
            if (e.KeyCode == Keys.Right) Select((selected + 1) % items.Count);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            if (items.Count == 0) return;
            if (x0 < 0) { var s = Tab(selected); x0 = s.X; x1 = s.Right; }
            var f = Face;
            if (Style == C3TabStyle.Line)
            {
                // Grundlinie über die ganze Breite des Controls, darauf die gleitende Linie
                Draw.Rule(g, (int)f.X, (int)f.Bottom - Theme.S(1), (int)f.Width);
                Draw.Fill(g, new RectangleF(x0, f.Bottom - Theme.S(2), x1 - x0, Theme.S(2)), 0, Theme.Accent);
            }
            else
            {
                Draw.Fill(g, f, f.Height, Theme.Field);
                Draw.Marker(g, new RectangleF(x0, f.Y + Inset, x1 - x0, f.Height - 2 * Inset), f.Height, Style == C3TabStyle.Track ? Theme.Active : Theme.Track);
            }
            for (int i = 0; i < items.Count; i++)
            {
                var r = Tab(i);
                double on = Math.Max(0, Math.Min(x1, r.Right) - Math.Max(x0, r.X)) / r.Width;
                var ink = Motion.Lerp(Theme.TextSecondary, Theme.Text, heat[i]);
                Draw.Middle(g, items[i], Theme.Label, Rectangle.Round(r), Motion.Lerp(ink, Style == C3TabStyle.Line ? Theme.AccentText : Theme.Text, Math.Min(1, on)), TextFormatFlags.HorizontalCenter);
            }
            PaintRing(g, Style == C3TabStyle.Line ? Tab(selected) : f, Style == C3TabStyle.Line ? Theme.RadiusCheck : f.Height);
        }
    }

    // Regler für Werte, die man nach Gefühl einstellt
    public class C3Slider : C3Interactive
    {
        public int Minimum = 0, Maximum = 100, Step = 1;
        int value; double shown, heat;
        readonly object heatKey = new object();
        public event EventHandler ValueChanged;
        public C3Slider() { AccessibleRole = AccessibleRole.Slider; }
        protected override string ExtraValue { get { return value.ToString(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Value { get { return value; } set { Set(value, false); } }

        void Set(int v, bool glide)
        {
            v = Math.Max(Minimum, Math.Min(Maximum, Minimum + (int)Math.Round((v - Minimum) / (double)Step) * Step));
            double from = shown, to = (v - Minimum) / (double)Math.Max(1, Maximum - Minimum);
            if (glide) Motion.Run(this, Theme.Normal, Theme.Liquid, t => { shown = Motion.Mix(from, to, t); Invalidate(); });
            else { Motion.Stop(this); shown = to; Invalidate(); }
            if (v == value) return;
            value = v;
            if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
        }
        float Knob { get { return Theme.S(16); } }
        int At(int x) { return Minimum + (int)Math.Round((x - Ring - Knob / 2) / (Width - 2 * Ring - Knob) * (Maximum - Minimum)); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) Set(At(e.X), true); }
        protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); if (Armed && e.Button == MouseButtons.Left) Set(At(e.X), false); }
        protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); if (Focused) Set(value + Math.Sign(e.Delta) * Step, true); }
        protected override bool IsInputKey(Keys k) { return k == Keys.Left || k == Keys.Right || k == Keys.Up || k == Keys.Down || base.IsInputKey(k); }
        protected override bool IsTrigger(Keys k) { return false; }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            switch (e.KeyCode)
            {
                case Keys.Left: case Keys.Down: Set(value - Step, true); break;
                case Keys.Right: case Keys.Up: Set(value + Step, true); break;
                case Keys.PageDown: Set(value - 10 * Step, true); break;
                case Keys.PageUp: Set(value + 10 * Step, true); break;
                case Keys.Home: Set(Minimum, true); break;
                case Keys.End: Set(Maximum, true); break;
            }
        }
        protected override void StateChanged()
        {
            double from = heat, to = Armed || Hovered ? 1 : 0;
            if (from != to) Motion.Run(heatKey, Theme.Fast, Theme.Standard, t => { heat = Motion.Mix(from, to, t); Invalidate(); });
        }
        protected override void Dispose(bool disposing) { Motion.Stop(heatKey); base.Dispose(disposing); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            float h = Theme.S(4), y = Height / 2f, k = Knob, x = Ring + k / 2 + (Width - 2 * Ring - k) * (float)shown;
            Draw.Fill(g, new RectangleF(Ring, y - h / 2, Width - 2 * Ring, h), h, Theme.Track);
            Draw.Fill(g, new RectangleF(Ring, y - h / 2, x - Ring, h), h, Enabled ? Theme.Accent : Theme.TextDisabled);
            float d = Theme.S(14) + Theme.S(2) * (float)heat;
            var knob = new RectangleF(x - d / 2, y - d / 2, d, d);
            using (var b = new SolidBrush(Enabled ? Theme.Text : Theme.TextDisabled)) g.FillEllipse(b, knob);
            PaintRing(g, new RectangleF(x - k / 2, y - k / 2, k, k), k);
        }
    }

    // Textlink
    public class C3Link : C3Interactive
    {
        double heat;
        public C3Link() { AccessibleRole = AccessibleRole.Link; }
        public int FitWidth() { return Draw.Measure(Text, Theme.Body) + Theme.S(2); }
        protected override void StateChanged() { double from = heat, to = Hovered ? 1 : 0; Motion.Run(this, Theme.Fast, Theme.Standard, t => { heat = Motion.Mix(from, to, t); Invalidate(); }); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Draw.Smooth(e.Graphics);
            Draw.Middle(e.Graphics, Text, Theme.Body, new Rectangle(Ring, 0, Width, Height), Enabled ? Theme.Link : Theme.TextDisabled, TextFormatFlags.Left);
            using (var b = new SolidBrush(Motion.Fade(Theme.Link, heat))) e.Graphics.FillRectangle(b, Ring, Height / 2 + Theme.S(8), Draw.Measure(Text, Theme.Body), Theme.S(1));
            PaintRing(e.Graphics, Face, Theme.RadiusCheck);
        }
    }

    // Aufklappbare Bereiche. Alles in einer Zeichenfläche, damit sich beim Öffnen kein Control verschiebt.
    public class C3Accordion : C3Interactive
    {
        class Part { public string Title, Text; public double Open; public bool Wanted; }
        readonly List<Part> parts = new List<Part>();
        int current;
        public C3Accordion() { AccessibleRole = AccessibleRole.Outline; }
        static int Head { get { return Theme.RowH; } }
        public void Add(string title, string text) { parts.Add(new Part { Title = title, Text = text }); }
        protected override string ExtraValue { get { return parts.Count == 0 ? "" : parts[current].Title; } }
        int TextH(Part p) { return Draw.WrapHeight(p.Text, Theme.Caption, Width - 2 * Ring - Theme.S(8)) + Theme.S(12); }

        public void Toggle(int i)
        {
            for (int k = 0; k < parts.Count; k++)
            {
                var p = parts[k];
                bool want = k == i && !p.Wanted;   // immer nur ein Bereich offen
                if (want == p.Wanted) continue;
                p.Wanted = want;
                double from = p.Open, to = want ? 1 : 0;
                Motion.Run(p, Theme.Slow, Theme.Standard, t => { p.Open = Motion.Mix(from, to, t); Invalidate(); });
            }
        }
        int HeadAt(int y)
        {
            int at = Ring;
            for (int i = 0; i < parts.Count; i++) { if (y >= at && y < at + Head) return i; at += Head + (int)Math.Round(TextH(parts[i]) * parts[i].Open); }
            return -1;
        }
        protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); Cursor = HeadAt(e.Y) < 0 ? Cursors.Default : Cursors.Hand; }
        protected override void Trigger(EventArgs e)
        {
            var m = e as MouseEventArgs;
            int i = m == null ? current : HeadAt(m.Y);
            if (i >= 0) { current = i; Toggle(i); }
            base.Trigger(e);
        }
        protected override bool IsInputKey(Keys k) { return k == Keys.Up || k == Keys.Down || base.IsInputKey(k); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Up && current > 0) current--;
            else if (e.KeyCode == Keys.Down && current < parts.Count - 1) current++;
            else return;
            if (IsHandleCreated) AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
            Invalidate();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            int y = Ring, w = Width - 2 * Ring;
            for (int i = 0; i < parts.Count; i++)
            {
                var p = parts[i];
                Draw.Middle(g, p.Title, Theme.Label, new Rectangle(Ring, y, w, Head), Theme.Text, TextFormatFlags.Left);
                Icons.Paint(g, "chevron", Width - Ring - Theme.S(16), y + (Head - Theme.S(16)) / 2, Theme.TextMuted, 16, (float)(180 * p.Open));
                int full = TextH(p), h = (int)Math.Round(full * p.Open), start = y;
                y += Head;
                if (h > 0)
                {
                    var state = g.Save();
                    g.SetClip(new Rectangle(0, y, Width, h), CombineMode.Intersect);
                    Draw.Wrap(g, p.Text, Theme.Caption, new Rectangle(Ring, y, w - Theme.S(8), full),
                        Motion.Lerp(Theme.Over(Theme.Panel, Theme.Canvas), Theme.TextSecondary, p.Open), TextFormatFlags.PreserveGraphicsClipping);
                    g.Restore(state);
                    y += h;
                }
                if (i < parts.Count - 1) Draw.Rule(g, Ring, y, w);
                if (i == current) PaintRing(g, new RectangleF(Ring, start + Theme.S(4), w, Head - Theme.S(8)), Theme.RadiusCheck);
            }
        }
    }

    // Eingaben ------------------------------------------------------------------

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
                    TextRenderer.DrawText(g, Placeholder, Font, new Point(0, 0), Theme.TextMuted, BackColor, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }
        }

        readonly Input box = new Input();
        bool error, hover;
        string icon = "";
        Color border = Theme.BorderControl, target = Theme.BorderControl;
        public bool Pill;   // runde Form für die Suche
        public TextBox Box { get { return box; } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Placeholder { get { return box.Placeholder; } set { box.Placeholder = value; box.Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Icon { get { return icon; } set { icon = value; PerformLayout(); Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Error { get { return error; } set { error = value; StateChanged(); } }
        // Ohne Rahmen, der Text bleibt markierbar und kopierbar
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ReadOnly { get { return box.ReadOnly; } set { box.ReadOnly = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Multiline { get { return box.Multiline; } set { box.Multiline = value; box.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None; box.AcceptsReturn = value; PerformLayout(); } }

        protected void StateChanged()
        {
            var from = border;
            var to = !Enabled ? Theme.BorderSubtle : error ? Theme.Danger : box.Focused ? Theme.Accent : hover ? Theme.TextMuted : Theme.BorderControl;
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
            box.TextChanged += delegate { if (box.TextLength < 2) box.Invalidate(); Native.Tidy(box); };
            box.MouseEnter += delegate { hover = true; StateChanged(); };
            box.MouseLeave += delegate { hover = false; StateChanged(); };
            box.HandleCreated += delegate { Native.DarkScrollbars(box); Native.Tidy(box); };
            Controls.Add(box);
        }

        // Deaktiviert zeichnet Windows den Text in eigenen Farben, deshalb übernimmt das dann der Rahmen
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); box.Visible = Enabled; Cursor = Enabled ? Cursors.IBeam : Cursors.Default; StateChanged(); }
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; StateChanged(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; StateChanged(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); box.Focus(); }
        protected virtual int RightInset { get { return Theme.S(12); } }
        int LeftInset { get { return Theme.S(icon == "" ? 12 : 34); } }
        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            int w = Width - LeftInset - RightInset;
            if (box.Multiline) { box.SetBounds(LeftInset, Theme.S(8), w + Theme.S(6), Height - Theme.S(16)); Native.Tidy(box); }
            else box.SetBounds(LeftInset, Draw.TopFor(box.Font, Height), w, box.Height);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            var r = new RectangleF(0, 0, Width, Height);
            float radius = Pill ? Height : Theme.RadiusItem;
            Draw.Fill(g, r, radius, Enabled ? Theme.Field : Theme.Disabled);
            if (!box.ReadOnly) Draw.Stroke(g, r, radius, border, Theme.S(box.Focused ? 2 : 1));
            if (icon != "") Icons.Paint(g, icon, Theme.S(11), (Height - Theme.S(16)) / 2, box.Focused ? Theme.AccentText : Theme.TextMuted);
            if (!Enabled) Draw.Middle(g, box.TextLength > 0 ? box.Text : Placeholder, Theme.Body, new Rectangle(LeftInset, 0, Width, Height), Theme.TextDisabled, TextFormatFlags.Left);
        }
    }

    // Zahlenfeld mit Plus und Minus. Pfeiltasten und Mausrad ändern den Wert, gehaltene Tasten laufen weiter.
    public class C3Number : C3Field
    {
        public int Minimum = 0, Maximum = 100, Step = 1;
        int value, hot = -1; double heat;
        readonly object heatKey = new object();
        System.Windows.Forms.Timer repeat;
        public event EventHandler ValueChanged;

        public C3Number()
        {
            Box.TextAlign = HorizontalAlignment.Left;
            Box.Text = "0";
            Box.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && !(e.KeyChar == '-' && Minimum < 0)) e.Handled = true; };
            Box.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Up) { Bump(Step); e.SuppressKeyPress = true; }
                if (e.KeyCode == Keys.Down) { Bump(-Step); e.SuppressKeyPress = true; }
                if (e.KeyCode == Keys.Enter) { Commit(); e.SuppressKeyPress = true; }
            };
            Box.MouseWheel += (s, e) => { Bump(Math.Sign(e.Delta) * Step); };
            Box.LostFocus += delegate { Halt(); Commit(); };
        }
        protected override int RightInset { get { return Theme.S(60); } }
        void Commit() { int v; Value = int.TryParse(Box.Text, out v) ? v : value; Box.Text = value.ToString(); }
        // Zählt vom getippten Wert aus weiter, nicht vom zuletzt übernommenen
        void Bump(int by) { int v; if (!ReadOnly) Value = (int.TryParse(Box.Text, out v) ? v : value) + by; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Value
        {
            get { return value; }
            set
            {
                int v = Math.Max(Minimum, Math.Min(Maximum, value));
                bool changed = v != this.value;
                this.value = v;
                if (Box.Text != v.ToString()) { Box.Text = v.ToString(); Box.SelectionStart = Box.TextLength; }
                Invalidate();
                if (changed && ValueChanged != null) ValueChanged(this, EventArgs.Empty);
            }
        }
        Rectangle Part(int i) { int s = Theme.S(24); return new Rectangle(Width - Theme.S(4) - (2 - i) * s, (Height - s) / 2, s, s); }
        int Hit(Point p) { return Part(0).Contains(p) ? 0 : Part(1).Contains(p) ? 1 : -1; }
        void SetHot(int i)
        {
            if (i == hot) return;
            hot = i; heat = 0;
            if (i >= 0) Motion.Run(heatKey, Theme.Fast, Theme.Standard, t => { heat = t; Invalidate(); });
            Invalidate();
        }
        protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); int h = Hit(e.Location); Cursor = h < 0 ? Cursors.IBeam : Cursors.Hand; SetHot(h); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); SetHot(-1); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            int h = Hit(e.Location);
            if (h < 0 || e.Button != MouseButtons.Left) return;
            Bump(h == 0 ? -Step : Step);
            Halt();
            repeat = new System.Windows.Forms.Timer { Interval = 400 };
            repeat.Tick += delegate { repeat.Interval = 50; Bump(h == 0 ? -Step : Step); };
            repeat.Start();
        }
        void Halt() { if (repeat != null) { repeat.Dispose(); repeat = null; } }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); Halt(); }
        protected override void OnMouseCaptureChanged(EventArgs e) { base.OnMouseCaptureChanged(e); if (!Capture) Halt(); }
        protected override void Dispose(bool disposing) { Halt(); Motion.Stop(heatKey); base.Dispose(disposing); }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            for (int i = 0; i < 2; i++)
            {
                var r = Part(i);
                bool end = i == 0 ? value <= Minimum : value >= Maximum;
                if (i == hot && !end && !ReadOnly) Draw.Fill(e.Graphics, r, Theme.RadiusCheck, Motion.Fade(Theme.Line, heat));
                Icons.Paint(e.Graphics, i == 0 ? "minus" : "plus", r.X + (r.Width - Theme.S(12)) / 2f, r.Y + (r.Height - Theme.S(12)) / 2f,
                    end || !Enabled || ReadOnly ? Theme.TextDisabled : i == hot ? Motion.Lerp(Theme.TextMuted, Theme.Text, heat) : Theme.TextMuted, 12, 0);
            }
        }
    }

    // Hilfetext, Fehler oder Erfolg unter einem Feld. Status immer mit Symbol.
    public class C3Hint : C3Page
    {
        string tone = "";
        double amount = 1;
        public void Show(string text, string newTone)
        {
            if (text == Text && newTone == tone) return;
            Text = text; tone = newTone; AccessibleName = text;
            Motion.Run(this, Theme.Fast, Theme.Standard, t => { amount = t; Invalidate(); });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            int x = tone == "" ? 0 : Theme.S(22);
            if (x > 0) Icons.Paint(g, tone, 0, (Height - Theme.S(16)) / 2, Motion.Fade(Theme.Tone(tone), amount));
            Draw.Middle(g, Text, Theme.Caption, new Rectangle(x, 0, Width - x, Height), Motion.Lerp(Theme.Over(Theme.Panel, Theme.Canvas), Theme.Tone(tone), amount), TextFormatFlags.Left);
        }
    }

    // Schwebendes ---------------------------------------------------------------

    // Fenster ohne Rahmen mit weichem Schatten und eigener Deckkraft pro Pixel. Nimmt nie den Fokus.
    public abstract class C3Float : Form
    {
        Layer image; float[] cover; int[] shade;
        Size body;
        double alpha;
        protected Point At;            // linke obere Ecke der sichtbaren Fläche am Bildschirm
        protected int Lift;            // Verschiebung während der Bewegung
        protected float Radius;
        protected bool Leaving;
        readonly object show = new object();

        protected C3Float(Form owner)
        {
            FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; StartPosition = FormStartPosition.Manual;
            AutoScaleMode = AutoScaleMode.None; Owner = owner; Font = Theme.Body;
            Radius = Theme.RadiusMenu;
        }
        protected override bool ShowWithoutActivation { get { return true; } }
        protected override CreateParams CreateParams
        {
            get
            {
                var p = base.CreateParams;
                p.ExStyle |= 0x00080000 | 0x08000000 | 0x00000080;                  // Layered, NoActivate, ToolWindow
                if (Owner != null && Owner.TopMost) p.ExStyle |= 0x00000008;        // sonst läge es hinter dem Fenster
                return p;
            }
        }

        static int Halo { get { return Theme.ShadowFloat.Blur + Theme.ShadowFloat.Y; } }
        protected Size Body { get { return body; } set { body = value; cover = null; } }
        protected Point Local(Point p) { return new Point(p.X - Halo, p.Y - Halo); }
        protected abstract void PaintBody(Graphics g, Rectangle r);

        // Abstand eines Pixels zur Rundung, daraus die Deckung an der Kante
        static float Coverage(float x, float y, float w, float h, float r)
        {
            float qx = Math.Abs(x - w / 2) - w / 2 + r, qy = Math.Abs(y - h / 2) - h / 2 + r;
            float d = (float)Math.Sqrt(Math.Max(qx, 0) * Math.Max(qx, 0) + Math.Max(qy, 0) * Math.Max(qy, 0)) + Math.Min(Math.Max(qx, qy), 0) - r;
            return Math.Max(0, Math.Min(1, .5f - d));
        }

        // Weicher Schatten eines Rechtecks: Gauß in beide Richtungen, wie box-shadow
        internal static double[] Blur(int length, int from, int to, double sigma)
        {
            var v = new double[length];
            for (int i = 0; i < length; i++) v[i] = (Erf((i + .5 - from) / (sigma * 1.41421)) - Erf((i + .5 - to) / (sigma * 1.41421))) / 2;
            return v;
        }
        static double Erf(double x)
        {
            double t = 1 / (1 + .3275911 * Math.Abs(x));
            double y = 1 - ((((1.061405429 * t - 1.453152027) * t + 1.421413741) * t - .284496736) * t + .254829592) * t * Math.Exp(-x * x);
            return x < 0 ? -y : y;
        }

        protected void Compose()
        {
            int m = Halo, w = body.Width + 2 * m, h = body.Height + 2 * m;
            if (cover == null)
            {
                cover = new float[w * h]; shade = new int[w * h];
                var s = Theme.ShadowFloat;
                var sx = Blur(w, m, m + body.Width, s.Blur / 2.0); var sy = Blur(h, m + s.Y, m + s.Y + body.Height, s.Blur / 2.0);
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    cover[y * w + x] = Coverage(x - m + .5f, y - m + .5f, body.Width, body.Height, Radius);
                    shade[y * w + x] = (int)Math.Round(s.Color.A * sx[x] * sy[y]);
                }
                if (image != null) image.Dispose();
                image = new Layer(w, h);
            }
            using (var flat = new Layer(w, h))
            {
                flat.G.Clear(Theme.Popover);
                var state = flat.G.Save();
                Draw.Smooth(flat.G);
                PaintBody(flat.G, new Rectangle(m, m, body.Width, body.Height));
                flat.G.Restore(state);
                Draw.Smooth(flat.G);
                Draw.Rim(flat.G, new RectangleF(m, m, body.Width, body.Height), Radius);
                var p = flat.Read();
                for (int i = 0; i < p.Length; i++)
                {
                    float c = cover[i];
                    if (c >= 1) { p[i] = p[i] | unchecked((int)0xFF000000); continue; }
                    int a = (int)Math.Round(255 * c + shade[i] * (1 - c)), v = p[i];
                    p[i] = a << 24 | (int)((v >> 16 & 255) * c) << 16 | (int)((v >> 8 & 255) * c) << 8 | (int)((v & 255) * c);
                }
                image.Write(p);
            }
        }

        // Aktuelles Bild mit Deckkraft und Lage an Windows geben
        protected void Push()
        {
            if (!IsHandleCreated || image == null || IsDisposed) return;
            var pos = new Point(At.X - Halo, At.Y - Halo + Lift); var size = image.Bounds.Size; var zero = Point.Empty;
            var blend = new Native.Blend { Alpha = (byte)Math.Round(255 * alpha), Format = 1 };
            Native.UpdateLayeredWindow(Handle, IntPtr.Zero, ref pos, ref size, image.Dc, ref zero, 0, ref blend, 2);
        }
        protected void Redraw() { if (Leaving && alpha <= 0) return; Compose(); Push(); }

        protected void FadeIn(int from, int ms, double[] easing)
        {
            Compose();
            Lift = Motion.Enabled ? from : 0; alpha = Motion.Enabled ? 0 : 1;
            var unused = Handle;
            Push();
            Show();
            Push();
            Motion.Run(show, ms, Theme.Linear, t =>
            {
                alpha = Motion.Ease(Math.Min(1, t * ms / Theme.Fast), Theme.EaseEnter);
                Lift = (int)Math.Round(from * (1 - Motion.Ease(t, easing)));
                Push();
            });
        }

        protected void FadeOut(int to)
        {
            if (Leaving) return;
            Leaving = true;
            double from = alpha; int lift = Lift;
            Motion.Run(show, Theme.Fast, Theme.Exit, t =>
            {
                alpha = from * (1 - t); Lift = (int)Math.Round(Motion.Mix(lift, to, t)); Push();
                if (t >= 1 && !IsDisposed) Dispose();
            });
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0021) { m.Result = (IntPtr)3; return; }   // WM_MOUSEACTIVATE: nicht aktivieren
            base.WndProc(ref m);
        }
        protected override void Dispose(bool disposing) { Motion.Stop(show); if (disposing && image != null) { image.Dispose(); image = null; } base.Dispose(disposing); }
    }

    // Menü für Dropdowns, Aktionen und Rechtsklick. Tastatur: Pfeile, Enter, Escape.
    public class C3Menu : IMessageFilter
    {
        class Entry { public string Text, Icon, Keys; public bool Danger, Rule, Chosen; public Action Run; public double Heat; public int Y, H; }
        readonly List<Entry> entries = new List<Entry>();
        Window window;
        C3Interactive trigger;
        Form host;
        public event EventHandler Closed;
        public bool IsOpen { get { return window != null; } }
        static C3Menu current;     // es ist immer höchstens eins offen
        internal static void CloseOpen() { if (current != null) current.Close(); }

        public void Add(string text, string icon, string keys, Action run) { entries.Add(new Entry { Text = text, Icon = icon ?? "", Keys = keys ?? "", Run = run }); }
        public void AddDanger(string text, string icon, Action run) { entries.Add(new Entry { Text = text, Icon = icon ?? "", Keys = "", Danger = true, Run = run }); }
        public void AddRule() { entries.Add(new Entry { Rule = true }); }
        public void Clear() { entries.Clear(); }
        internal void Choose(int index) { for (int i = 0; i < entries.Count; i++) entries[i].Chosen = i == index; }

        // Unter dem Auslöser öffnen, in der rechten Fensterhälfte bündig zur rechten Kante
        public void Toggle(C3Interactive from)
        {
            if (window != null) { Close(); return; }
            var r = from.ScreenFace;
            trigger = from; host = from.FindForm();
            Show(r, from.PointToScreen(Point.Empty).X - host.Left > host.Width / 2, from is C3Select ? r.Width : 0);
        }
        public void ShowAt(Control owner, Point screen) { Close(); trigger = null; host = owner.FindForm(); Show(new Rectangle(screen, Size.Empty), false, 0); }

        void Show(Rectangle near, bool right, int minimum)
        {
            int pad = Theme.S(4), w = Math.Max(Theme.S(180), minimum), y = pad, keys = 0, text = 0;
            bool icons = false, marks = false;
            foreach (var e in entries)
            {
                e.Heat = 0; e.Y = y; e.H = e.Rule ? Theme.S(9) : Theme.RowCompact; y += e.H;
                if (e.Rule) continue;
                icons |= e.Icon != ""; marks |= e.Chosen;
                text = Math.Max(text, Draw.Measure(e.Text, Theme.Body)); keys = Math.Max(keys, Draw.Measure(e.Keys, Theme.Caption));
            }
            if (minimum == 0) w = Math.Max(w, text + 2 * pad + Theme.S(24) + (icons ? Theme.S(24) : 0) + (keys > 0 ? keys + Theme.S(24) : 0));
            else w = Math.Max(w, text + 2 * pad + Theme.S(24 + 24));
            window = new Window(this, host, new Size(w, y + pad), icons);
            var screen = Screen.FromRectangle(near).WorkingArea;
            int x = right ? near.Right - w : near.Left, top = near.Bottom + Theme.S(4);
            bool up = top + window.Tall > screen.Bottom && near.Top - Theme.S(4) - window.Tall >= screen.Top;
            if (up) top = near.Top - Theme.S(4) - window.Tall;
            x = Math.Max(screen.Left, Math.Min(x, screen.Right - w));
            var button = trigger as C3Button; if (button != null) button.Dropped = true;
            var select = trigger as C3Select; if (select != null) select.Dropped = true;
            CloseOpen(); current = this;
            Application.AddMessageFilter(this);
            host.Deactivate += Gone; host.Move += Gone; host.Resize += Gone;
            window.OpenAt(new Point(x, top), up ? Theme.Shift : -Theme.Shift);
        }

        void Gone(object s, EventArgs e) { Close(); }
        public void Close()
        {
            if (window == null) return;
            if (current == this) current = null;
            Application.RemoveMessageFilter(this);
            host.Deactivate -= Gone; host.Move -= Gone; host.Resize -= Gone;
            var w = window; window = null;
            w.Away();
            var button = trigger as C3Button; if (button != null) button.Dropped = false;
            var select = trigger as C3Select; if (select != null) select.Dropped = false;
            if (Closed != null) Closed(this, EventArgs.Empty);
        }
        void Pick(Entry e) { Close(); if (e.Run != null) e.Run(); }

        public bool PreFilterMessage(ref Message m)
        {
            if (window == null) return false;
            if (m.Msg == 0x0104) { Close(); return false; }   // Alt und Alt+F4 gehören dem Fenster
            if (m.Msg == 0x0100)
            {
                switch ((Keys)(int)m.WParam)
                {
                    case Keys.Down: window.Step(1); return true;
                    case Keys.Up: window.Step(-1); return true;
                    case Keys.Home: window.Jump(false); return true;
                    case Keys.End: window.Jump(true); return true;
                    case Keys.Enter: case Keys.Space: if (window.Hot != null) Pick(window.Hot); return true;
                    case Keys.Escape: Close(); return true;
                    case Keys.Tab: Close(); return false;
                }
                return true;
            }
            if (m.Msg == 0x0101 || m.Msg == 0x0102) return true;
            bool press = m.Msg == 0x0201 || m.Msg == 0x0204 || m.Msg == 0x0207 || m.Msg == 0x00A1 || m.Msg == 0x00A4;
            if (m.Msg == 0x020A) { Close(); return false; }
            if (!press || m.HWnd == window.Handle) return false;
            bool own = trigger != null && trigger.IsHandleCreated && m.HWnd == trigger.Handle;
            Close();
            return own;   // Ein Klick auf den Auslöser schließt nur
        }

        class Window : C3Float
        {
            readonly C3Menu menu; readonly bool icons;
            public Entry Hot;
            public int Tall { get { return Body.Height; } }
            public Window(C3Menu menu, Form owner, Size size, bool icons) : base(owner) { this.menu = menu; this.icons = icons; Body = size; AccessibleRole = AccessibleRole.MenuPopup; }
            public void OpenAt(Point p, int from) { At = p; foreach (var e in menu.entries) if (e.Chosen) { Hot = e; e.Heat = 1; } FadeIn(from, Theme.Slow, Theme.Liquid); }
            public void Away() { FadeOut(0); }

            public void Step(int by)
            {
                int n = menu.entries.Count, i = Hot == null ? (by > 0 ? -1 : n) : menu.entries.IndexOf(Hot);
                for (int k = 0; k < n; k++) { i = (i + by + n) % n; if (!menu.entries[i].Rule) { Heat(menu.entries[i]); return; } }
            }
            public void Jump(bool last)
            {
                int n = menu.entries.Count;
                for (int k = 0; k < n; k++) { var e = menu.entries[last ? n - 1 - k : k]; if (!e.Rule) { Heat(e); return; } }
            }
            void Heat(Entry next)
            {
                if (next == Hot || Leaving) return;
                var old = Hot; Hot = next;
                if (next != null) AccessibleName = next.Text;
                double a = old == null ? 0 : old.Heat, b = next == null ? 0 : next.Heat;
                Motion.Run(this, Theme.Fast, Theme.Standard, t =>
                {
                    foreach (var e in menu.entries) if (e != old && e != next) e.Heat = 0;
                    if (old != null) old.Heat = Motion.Mix(a, 0, t);
                    if (next != null) next.Heat = Motion.Mix(b, 1, t);
                    Redraw();
                });
            }
            Entry Hit(Point p)
            {
                p = Local(p);
                if (p.X < 0 || p.X >= Body.Width) return null;
                foreach (var e in menu.entries) if (!e.Rule && p.Y >= e.Y && p.Y < e.Y + e.H) return e;
                return null;
            }
            protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); var h = Hit(e.Location); Cursor = h == null ? Cursors.Default : Cursors.Hand; Heat(h); }
            protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); Heat(null); }
            protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); var h = Hit(e.Location); if (h != null && !Leaving) menu.Pick(h); }

            protected override void PaintBody(Graphics g, Rectangle r)
            {
                int pad = Theme.S(4);
                foreach (var e in menu.entries)
                {
                    int y = r.Y + e.Y;
                    if (e.Rule) { Draw.Rule(g, r.X + pad, y + e.H / 2, r.Width - 2 * pad); continue; }
                    var row = new Rectangle(r.X + pad, y, r.Width - 2 * pad, e.H);
                    Draw.Fill(g, row, Theme.RadiusItem, Motion.Fade(Theme.Line, e.Heat));
                    var ink = e.Danger ? Theme.Danger : e.Chosen ? Theme.AccentText : Theme.Text;
                    int x = row.X + Theme.S(12), iy = y + (e.H - Theme.S(16)) / 2;
                    if (icons) { Icons.Paint(g, e.Icon, x, iy, e.Danger ? Theme.Danger : Motion.Lerp(Theme.TextMuted, Theme.TextSecondary, e.Heat)); x += Theme.S(24); }
                    Draw.Middle(g, e.Text, Theme.Body, new Rectangle(x, y, row.Width, e.H), ink, TextFormatFlags.Left);
                    Draw.Middle(g, e.Keys, Theme.Caption, new Rectangle(row.X, y, row.Width - Theme.S(12), e.H), Theme.TextMuted, TextFormatFlags.Right, Theme.Body);
                    if (e.Chosen) Icons.Paint(g, "check", row.Right - Theme.S(12 + 16), iy, Theme.AccentText);
                }
            }
        }
    }

    // Dropdown: sieht aus wie ein Feld, die Liste ist ein Menü
    public class C3Select : C3Interactive
    {
        readonly List<string> items = new List<string>();
        readonly C3Menu menu = new C3Menu();
        int selected; double angle; bool dropped; Color border = Theme.BorderControl, target = Theme.BorderControl;
        readonly object dropKey = new object();
        public event EventHandler SelectedChanged;
        public C3Select() { AccessibleRole = AccessibleRole.ComboBox; }
        protected override string ExtraValue { get { return Selected; } }

        public void Add(string text) { items.Add(text); Invalidate(); }
        public string Selected { get { return items.Count == 0 ? "" : items[selected]; } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex
        {
            get { return selected; }
            set
            {
                if (value < 0 || value >= items.Count || value == selected) return;
                selected = value; Invalidate();
                if (SelectedChanged != null) SelectedChanged(this, EventArgs.Empty);
            }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool Dropped
        {
            set
            {
                dropped = value;
                double from = angle, to = value ? 180 : 0;
                Motion.Run(dropKey, Theme.Normal, Theme.Standard, t => { angle = Motion.Mix(from, to, t); Invalidate(); });
                StateChanged();
            }
        }
        protected override void Trigger(EventArgs e)
        {
            if (!menu.IsOpen)
            {
                menu.Clear();
                for (int i = 0; i < items.Count; i++) { int n = i; menu.Add(items[i], "", "", delegate { SelectedIndex = n; }); }
                menu.Choose(selected);
            }
            menu.Toggle(this);
            base.Trigger(e);
        }
        protected override bool IsInputKey(Keys k) { return k == Keys.Up || k == Keys.Down || base.IsInputKey(k); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Up) SelectedIndex = selected - 1;
            if (e.KeyCode == Keys.Down) SelectedIndex = selected + 1;
        }
        protected override void StateChanged()
        {
            var from = border;
            var to = !Enabled ? Theme.BorderSubtle : dropped ? Theme.Accent : Hovered ? Theme.TextMuted : Theme.BorderControl;
            Invalidate();
            if (to == target) return;
            target = to;
            Motion.Run(this, Theme.Fast, Theme.Standard, t => { border = Motion.Lerp(from, to, t); Invalidate(); });
        }
        protected override void Dispose(bool disposing) { Motion.Stop(dropKey); menu.Close(); base.Dispose(disposing); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            var f = Face;
            Draw.Fill(g, f, Theme.RadiusItem, Enabled ? Theme.Field : Theme.Disabled);
            Draw.Stroke(g, f, Theme.RadiusItem, border, Theme.S(dropped ? 2 : 1));
            Draw.Middle(g, Selected, Theme.Body, new Rectangle((int)f.X + Theme.S(12), 0, (int)f.Width - Theme.S(40), Height), Enabled ? Theme.Text : Theme.TextDisabled, TextFormatFlags.Left);
            Icons.Paint(g, "chevron", f.Right - Theme.S(26), (Height - Theme.S(16)) / 2, Theme.TextMuted, 16, (float)angle);
            PaintRing(g, f, Theme.RadiusItem);
        }
    }

    // Tooltip für Symbole ohne Text. Erscheint nach 400 ms über dem Element.
    public static class C3Tip
    {
        class Bubble : C3Float
        {
            readonly string text;
            public Bubble(Form owner, string text, Rectangle near) : base(owner)
            {
                this.text = text; Radius = Theme.RadiusCheck;
                Body = new Size(Draw.Measure(text, Theme.Caption) + Theme.S(16), Theme.S(24));
                At = new Point(near.X + (near.Width - Body.Width) / 2, near.Y - Theme.S(6) - Body.Height);
                FadeIn(Theme.S(2), Theme.Fast, Theme.Standard);
            }
            public void Away() { FadeOut(0); }
            protected override void PaintBody(Graphics g, Rectangle r)
            {
                Draw.Stroke(g, r, Radius, Theme.BorderStrong, Theme.S(1));
                Draw.Middle(g, text, Theme.Caption, r, Theme.Text, TextFormatFlags.HorizontalCenter);
            }
            protected override void WndProc(ref Message m) { if (m.Msg == 0x0084) { m.Result = (IntPtr)(-1); return; } base.WndProc(ref m); }
        }

        public static void Set(C3Interactive c, string text)
        {
            c.AccessibleName = text;
            System.Windows.Forms.Timer wait = null; Bubble open = null;
            Action hide = delegate { if (wait != null) { wait.Dispose(); wait = null; } if (open != null) { open.Away(); open = null; } };
            Action show = delegate
            {
                hide();
                wait = Motion.Later(400, delegate { wait = null; if (c.Visible && c.FindForm() == Form.ActiveForm) open = new Bubble(c.FindForm(), text, c.ScreenFace); });
            };
            c.MouseEnter += delegate { show(); };
            c.MouseLeave += delegate { hide(); };
            c.GotFocus += delegate { if (Control.MouseButtons == MouseButtons.None) show(); };   // nicht beim Klick
            c.LostFocus += delegate { hide(); };
            c.KeyDown += delegate { hide(); };
            c.MouseDown += delegate { hide(); };
            c.VisibleChanged += delegate { hide(); };
            c.Disposed += delegate { hide(); };
        }
    }

    // Kurze Rückmeldung unten rechts. Höchstens drei, Fehler bleiben bis zum Schließen.
    public class C3Toast : C3Float
    {
        static readonly List<C3Toast> open = new List<C3Toast>();
        readonly string tone, title, text;
        readonly Form host;
        System.Windows.Forms.Timer timer;
        double heat; bool over;
        readonly object slide = new object();
        int offset, target;      // Abstand der Unterkante zum Fensterrand

        public static void Show(Form host, string tone, string title, string text)
        {
            var mine = open.FindAll(t => t.host == host && !t.Leaving);
            if (mine.Count >= 3) mine[0].Away();
            var toast = new C3Toast(host, tone, title, text);
            open.Add(toast);
            Arrange(host, toast);
            toast.Locate();
            toast.FadeIn(Theme.Enter, Theme.Slow, Theme.EaseEnter);
            toast.AccessibilityNotifyClients(AccessibleEvents.SystemAlert, -1);
            toast.Arm();
        }

        // Ein Dialog braucht die Fläche: Rückmeldungen, die ohnehin gleich gehen, machen sofort Platz. Fehler bleiben.
        internal static void MakeRoom(Form host)
        {
            foreach (var t in open.FindAll(x => x.host == host && !x.Leaving && x.tone != "error")) t.Away();
        }

        // Schließt den neuesten Toast, der von selbst nicht geht. Liefert false, wenn es keinen gibt.
        public static bool Dismiss(Form host)
        {
            foreach (Control c in host.Controls) if (c is C3Dialog) return false;
            var stay = open.FindLast(t => t.host == host && !t.Leaving && t.tone == "error");
            if (stay == null) return false;
            stay.Away();
            return true;
        }

        C3Toast(Form host, string tone, string title, string text) : base(host)
        {
            this.host = host; this.tone = tone; this.title = title; this.text = text;
            AccessibleRole = AccessibleRole.Alert; AccessibleName = title + ". " + text;
            int w = Theme.S(360);
            Body = new Size(w, Theme.S(12 + 18 + 2 + 12) + Draw.WrapHeight(text, Theme.Caption, w - Theme.S(44 + 44)));
            host.Move += Follow; host.Resize += Follow;
        }

        static void Arrange(Form host, C3Toast fresh)
        {
            int at = Theme.S(20);
            for (int i = open.Count - 1; i >= 0; i--)
            {
                var t = open[i];
                if (t.host != host || t.Leaving) continue;
                if (t == fresh) t.offset = t.target = at;
                else if (t.target != at)
                {
                    int from = t.offset, to = at; t.target = at;
                    Motion.Run(t.slide, Theme.Glide, Theme.Liquid, k => { t.offset = (int)Math.Round(Motion.Mix(from, to, k)); t.Locate(); t.Push(); });
                }
                at += t.Body.Height + Theme.S(8);
            }
        }
        void Locate()
        {
            var r = host.RectangleToScreen(host.ClientRectangle);
            At = new Point(r.Right - Theme.S(20) - Body.Width, r.Bottom - offset - Body.Height);
        }
        void Follow(object s, EventArgs e) { Locate(); Push(); }
        void Arm() { if (tone != "error") timer = Motion.Later(5000, delegate { timer = null; Away(); }); }
        void Away() { if (Leaving) return; FadeOut(Theme.Shift); Arrange(host, null); }

        // Unter dem Mauszeiger läuft die Zeit nicht ab
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); if (timer != null) { timer.Dispose(); timer = null; } }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); SetOver(false); if (timer == null && !Leaving) Arm(); }
        Rectangle Cross { get { return new Rectangle(Body.Width - Theme.S(8 + 28), Theme.S(8), Theme.S(28), Theme.S(28)); } }
        protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); SetOver(Cross.Contains(Local(e.Location))); }
        void SetOver(bool on)
        {
            if (on == over || Leaving) return;
            over = on; Cursor = on ? Cursors.Hand : Cursors.Default;
            double from = heat;
            Motion.Run(this, Theme.Fast, Theme.Standard, t => { heat = Motion.Mix(from, on ? 1 : 0, t); Redraw(); });
        }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); if (over) Away(); }
        protected override void Dispose(bool disposing)
        {
            open.Remove(this); Motion.Stop(slide);
            if (timer != null) timer.Dispose();
            host.Move -= Follow; host.Resize -= Follow;
            base.Dispose(disposing);
        }

        protected override void PaintBody(Graphics g, Rectangle r)
        {
            Icons.Paint(g, tone, r.X + Theme.S(16), r.Y + Theme.S(13), Theme.Tone(tone));
            Draw.Middle(g, title, Theme.Label, new Rectangle(r.X + Theme.S(44), r.Y + Theme.S(12), r.Width - Theme.S(88), Theme.S(18)), Theme.Text, TextFormatFlags.Left);
            Draw.Wrap(g, text, Theme.Caption, new Rectangle(r.X + Theme.S(44), r.Y + Theme.S(32), r.Width - Theme.S(88), r.Height), Theme.TextSecondary, TextFormatFlags.Left);
            var c = Cross; c.Offset(r.Location);
            Draw.Fill(g, c, c.Height, Motion.Fade(Theme.Line, heat));
            Icons.Paint(g, "close", c.X + Theme.S(6), c.Y + Theme.S(6), Motion.Lerp(Theme.TextMuted, Theme.Text, heat));
        }
    }

    // Dialog im Fenster. Abdunklung und Dialog blenden ein, der Dialog rückt dabei hoch.
    // Ersetzt MessageBox über Ask und Tell, beide warten auf die Antwort.
    public class C3Dialog : C3Page
    {
        readonly C3Window host;
        readonly Surface body;
        readonly Control before;
        Layer scene, dark, image;
        Veil veil;
        double shade, amount;
        bool closing, inner;       // inner: liegt über einem anderen Dialog, die Titelleiste ist schon dunkel
        readonly object shadeKey = new object();
        public bool Result;
        public bool KeepOpen;      // bei ungespeicherten Eingaben schließen Escape und ein Klick daneben nicht
        public event EventHandler Closed;
        public Control Body { get { return body; } }

        class Surface : C3Page
        {
            public string Title = "", Sub = "";
            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                Draw.Smooth(g);
                var r = new RectangleF(0, 0, Width, Height);
                Draw.Fill(g, r, Theme.RadiusDialog, Theme.Popover);
                if (Theme.Lights) Draw.Rim(g, r, Theme.RadiusDialog); else Draw.Stroke(g, r, Theme.RadiusDialog, Theme.BorderDefault, Theme.S(1));
                Draw.Middle(g, Title, Theme.Heading, new Rectangle(Theme.Pad, Theme.S(16), Width - 2 * Theme.Pad - Theme.S(32), Theme.S(24)), Theme.Text, TextFormatFlags.Left);
                Draw.Middle(g, Sub, Theme.Caption, new Rectangle(Theme.Pad, Theme.S(40), Width - 2 * Theme.Pad, Theme.S(16)), Theme.TextMuted, TextFormatFlags.Left);
            }
        }

        class Veil : C3Veil
        {
            readonly C3Dialog d;
            public Veil(C3Dialog owner) { d = owner; SetStyle(ControlStyles.Opaque, true); }
            protected override void OnPaint(PaintEventArgs e)
            {
                IntPtr dc = e.Graphics.GetHdc();
                try
                {
                    d.scene.To(dc, d.scene.Bounds, 0, 0, 1, false);
                    d.dark.To(dc, d.dark.Bounds, 0, 0, d.shade, false);
                    if (d.image != null) d.image.To(dc, d.image.Bounds, d.body.Left, d.body.Top + (int)Math.Round(Theme.Enter * (1 - d.amount)), Math.Min(1, d.amount * 1.6), true);
                }
                finally { e.Graphics.ReleaseHdc(dc); }
            }
        }

        // Höhe ohne Kopf und Fuß, Maße in 96 dpi
        public C3Dialog(C3Window host, string title, string sub, int width, int content)
        {
            this.host = host;
            before = Deep(host);
            body = new Surface { Title = title, Sub = sub ?? "", AccessibleRole = AccessibleRole.Dialog, AccessibleName = title };
            int top = body.Sub == "" ? 48 : 64;
            body.Size = new Size(Theme.S(width), Theme.S(top + content + 64));
            ContentTop = top;
            var x = new C3Button { Kind = C3Kind.Ghost, Icon = "close", AccessibleName = "Schließen" };
            x.Place(body.Width - Theme.S(12 + 28), Theme.S(14), Theme.S(28), Theme.S(28));
            x.Click += delegate { CloseDialog(false); };
            body.Controls.Add(x);
            close = x;
        }
        readonly C3Button close;
        public readonly int ContentTop;   // hier beginnt der Inhalt
        static Control Deep(ContainerControl c) { Control a = c.ActiveControl; while (a is ContainerControl && ((ContainerControl)a).ActiveControl != null) a = ((ContainerControl)a).ActiveControl; return a; }

        // Buttons im Fuß, von rechts nach links. Die Hauptaktion kommt zuerst.
        int right = Theme.Pad;
        public void AddAction(C3Button b)
        {
            int h = Theme.ControlMd, w = Math.Max(Theme.S(88), b.FitWidth(h));
            b.Place(body.Width - right - w, body.Height - Theme.Pad - h, w, h);
            right += w + Theme.S(8);
            body.Controls.Add(b);
        }

        void Scene()
        {
            foreach (var l in new[] { scene, dark }) if (l != null) l.Dispose();
            scene = new Layer(host.ClientSize.Width, host.ClientSize.Height);
            using (var e = new PaintEventArgs(scene.G, scene.Bounds)) host.PaintBack(e);
            for (int i = host.Controls.Count - 1; i >= 0; i--)
            {
                var c = host.Controls[i];
                if (c != this && c.Visible) scene.Print(c, c.Left, c.Top);
            }
            dark = new Layer(scene.Width, scene.Height);
            var p = scene.Read();
            var s = Theme.ShadowDialog;
            var sx = C3Float.Blur(scene.Width, body.Left, body.Right, s.Blur / 2.0); var sy = C3Float.Blur(scene.Height, body.Top + s.Y, body.Bottom + s.Y, s.Blur / 2.0);
            double oa = Theme.Overlay.A / 255.0, sa = s.Color.A / 255.0;
            int w = scene.Width;
            Parallel.For(0, scene.Height, y =>
            {
                var row = new int[w];
                for (int x = 0; x < w; x++)
                {
                    int v = p[y * w + x]; double k = 1 - sa * sx[x] * sy[y];
                    row[x] = (int)(((v >> 16 & 255) * (1 - oa) + Theme.Overlay.R * oa) * k + .5) << 16 |
                             (int)(((v >> 8 & 255) * (1 - oa) + Theme.Overlay.G * oa) * k + .5) << 8 | (int)(((v & 255) * (1 - oa) + Theme.Overlay.B * oa) * k + .5);
                }
                dark.WriteRow(y, row);
            });
        }

        // Dialog mit runden Ecken freigestellt, damit beim Verschieben nichts vom Hintergrund mitwandert
        void Snap()
        {
            if (image != null) image.Dispose();
            image = Layer.Of(body);
            var p = image.Read();
            using (var mask = new Layer(image.Width, image.Height))
            {
                Draw.Smooth(mask.G);
                Draw.Fill(mask.G, mask.Bounds, Theme.RadiusDialog, Color.White);
                var m = mask.Read();
                for (int i = 0; i < p.Length; i++)
                {
                    int a = m[i] & 255, v = p[i];
                    p[i] = a << 24 | (v >> 16 & 255) * a / 255 << 16 | (v >> 8 & 255) * a / 255 << 8 | (v & 255) * a / 255;
                }
            }
            image.Write(p);
        }

        void Center() { body.Location = new Point((host.ClientSize.Width - body.Width) / 2, Math.Max(Theme.S(8), (host.ClientSize.Height - body.Height) / 2)); }

        public new void Show()
        {
            Bounds = host.ClientRectangle; Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            foreach (Control c in host.Controls) if (c is C3Dialog && c != this) inner = true;
            C3Menu.CloseOpen();
            C3Toast.MakeRoom(host);
            Center(); Scene();
            veil = new Veil(this) { Bounds = ClientRectangle };
            Controls.Add(veil);
            host.Controls.Add(this); BringToFront();
            Update();
            Controls.Add(body); veil.BringToFront();
            Control first = null;
            foreach (Control c in body.Controls) if (c is C3Field) { first = c.Controls[0]; break; }
            if (first == null) foreach (Control c in body.Controls) { var b = c as C3Button; if (b != null && b != close && b.Kind == C3Kind.Secondary) first = b; }
            if (first == null) foreach (Control c in body.Controls) if (c is C3Button && c != close) first = c;
            (first ?? close).Focus();
            Snap();
            Shade(1);
            Motion.Run(this, Theme.Slow, Theme.EaseEnter, t => { amount = t; veil.Invalidate(); if (t >= 1) veil.Visible = false; });
        }

        void Shade(double to)
        {
            double from = shade;
            Motion.Run(shadeKey, to > 0 ? Theme.Slow : Theme.Fast, to > 0 ? Theme.EaseEnter : Theme.Exit, t => { shade = Motion.Mix(from, to, t); if (!inner) host.Dim(shade); veil.Invalidate(); });
        }

        public void CloseDialog(bool result)
        {
            if (closing) return;
            closing = true; Result = result;
            Snap();
            veil.Visible = true; veil.Update();
            if (before != null && !before.IsDisposed && before.CanFocus) before.Focus(); else host.ActiveControl = null;
            Shade(0);
            double from = amount;
            Motion.Run(this, Theme.Fast, Theme.Exit, t =>
            {
                amount = from * (1 - t); veil.Invalidate();
                if (t < 1) return;
                shade = 0; if (!inner) host.Dim(0);
                if (!IsDisposed) Dispose();
                Motion.Post(delegate { if (Closed != null) Closed(this, EventArgs.Empty); });
            });
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (scene == null || closing || Width < 1 || Height < 1 || scene.Bounds.Size == Size) return;
            Center(); Scene(); veil.Visible = false; veil.Bounds = ClientRectangle; Motion.Stop(this); amount = 1;
            Invalidate(true);
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnPaint(PaintEventArgs e) { if (dark != null) dark.To(e.Graphics, e.ClipRectangle, e.ClipRectangle.X, e.ClipRectangle.Y); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left && !KeepOpen) CloseDialog(false); }

        // Tab bleibt im Dialog, Escape schließt
        protected override bool ProcessDialogKey(Keys k)
        {
            if (k == Keys.Escape) { if (!KeepOpen) CloseDialog(false); return true; }
            if ((k & Keys.KeyCode) != Keys.Tab || (k & (Keys.Control | Keys.Alt)) != 0) return base.ProcessDialogKey(k);
            Control now = body;
            foreach (Control c in body.Controls) if (c.ContainsFocus) now = c;
            body.SelectNextControl(now, (k & Keys.Shift) == 0, true, true, true);
            return true;
        }

        protected override void Dispose(bool disposing)
        {
            Motion.Stop(shadeKey);
            base.Dispose(disposing);
            if (!disposing) return;
            foreach (var l in new[] { scene, dark, image }) if (l != null) l.Dispose();
            scene = dark = image = null;
        }

        // Wartet, bis der Dialog zu ist. Das Fenster zeichnet und animiert dabei weiter.
        public bool Wait()
        {
            bool open = true;
            Disposed += delegate { open = false; };
            Show();
            while (open && !host.IsDisposed)
            {
                Application.DoEvents();
                // Das Fenster soll schließen oder ist nicht mehr zu sehen: nicht länger auf eine Antwort warten
                if (open && (host.DialogResult != DialogResult.None || !host.Visible))
                {
                    Motion.Stop(this); Result = false;
                    if (!host.IsDisposed && !inner) host.Dim(0);
                    Dispose();
                    break;
                }
                if (open) Native.WaitMessage();
            }
            return Result;
        }

        static C3Dialog Message(C3Window host, string title, string text)
        {
            int w = 420, inner = Theme.S(w) - 2 * Theme.Pad, h = (int)Math.Ceiling(Draw.WrapHeight(text, Theme.Body, inner) / Theme.Scale);
            var d = new C3Dialog(host, title, "", w, h + 16);
            var t = new C3Text { Font = Theme.Body, Tone = "secondary", Wrap = true, Text = text };
            t.SetBounds(Theme.Pad, Theme.S(d.ContentTop), inner, Theme.S(h + 4));
            d.body.Controls.Add(t);
            d.close.Visible = false;   // eine Rückfrage beantwortet man über ihre Buttons
            return d;
        }

        // Rückfrage mit konkreter Aktion, zum Beispiel "Löschen"
        public static bool Ask(C3Window host, string title, string text, string action, bool danger)
        {
            var d = Message(host, title, text);
            var ok = new C3Button { Text = action, Kind = danger ? C3Kind.Danger : C3Kind.Primary };
            var no = new C3Button { Text = "Abbrechen" };
            ok.Click += delegate { d.CloseDialog(true); }; no.Click += delegate { d.CloseDialog(false); };
            d.AddAction(ok); d.AddAction(no);
            no.TabIndex = 0; ok.TabIndex = 1; d.close.TabIndex = 2;
            return d.Wait();
        }

        // Mitteilung, die man bestätigen muss
        public static void Tell(C3Window host, string title, string text)
        {
            var d = Message(host, title, text);
            var ok = new C3Button { Text = "Verstanden", Kind = C3Kind.Primary };
            ok.Click += delegate { d.CloseDialog(true); };
            d.AddAction(ok);
            d.Wait();
        }
    }

    // Rückmeldung ---------------------------------------------------------------

    // Statuspunkt mit Text. Beim Wechsel gehen die Farben über.
    public class C3Status : C3Page
    {
        string tone = "ok", info = "", ink = "secondary";
        Color dot = Color.Empty;
        double pulse = 1;
        readonly object pulseKey = new object();
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Tone
        {
            get { return tone; }
            set
            {
                Color from = dot.IsEmpty ? Theme.Dot(tone) : dot, to = Theme.Dot(value);
                bool changed = tone != value;
                tone = value;
                if (!IsHandleCreated) { dot = to; return; }
                Motion.Run(this, Theme.Normal, Theme.Standard, t => { dot = Motion.Lerp(from, to, t); Invalidate(); });
                // kurzer Einblendimpuls, damit der Wechsel auffällt
                if (changed) Motion.Run(pulseKey, Theme.Slow, Theme.EaseEnter, t => { pulse = Motion.Mix(.4, 1, t); Invalidate(); });
            }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Info { get { return info; } set { info = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Ink { get { return ink; } set { ink = value; Invalidate(); } }
        public int FitWidth() { return Theme.S(16) + Draw.Measure(Text, Theme.Caption) + Theme.S(2); }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); AccessibleName = Text; Invalidate(); }
        protected override void Dispose(bool disposing) { Motion.Stop(this); Motion.Stop(pulseKey); base.Dispose(disposing); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Draw.Smooth(e.Graphics);
            Draw.Dot(e.Graphics, 0, Height / 2f, Motion.Fade(dot.IsEmpty ? Theme.Dot(tone) : dot, pulse));
            Draw.Middle(e.Graphics, Text, Theme.Caption, new Rectangle(Theme.S(16), 0, Width, Height), Theme.Tone(ink), TextFormatFlags.Left);
            Draw.Middle(e.Graphics, info, Theme.Caption, ClientRectangle, Theme.TextMuted, TextFormatFlags.Right);
        }
    }

    // Hinweisbox, die stehen bleibt
    public class C3Alert : C3Page
    {
        public string Tone = "info", Title = "";
        public int FitHeight(int width) { return Theme.S(12 + 18 + 2 + 12) + Draw.WrapHeight(Text, Theme.Caption, width - Theme.S(60)); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            Draw.Fill(g, ClientRectangle, Theme.RadiusItem, Theme.Field);
            Icons.Paint(g, Tone, Theme.S(16), Theme.S(13), Theme.Tone(Tone));
            Draw.Middle(g, Title, Theme.Label, new Rectangle(Theme.S(44), Theme.S(12), Width - Theme.S(60), Theme.S(18)), Theme.Text, TextFormatFlags.Left);
            Draw.Wrap(g, Text, Theme.Caption, new Rectangle(Theme.S(44), Theme.S(32), Width - Theme.S(60), Height), Theme.TextSecondary, TextFormatFlags.Left);
        }
    }

    // Leerer oder fehlerhafter Zustand, mittig im Bereich
    public class C3Empty : C3Page
    {
        public string Icon = "layers", Tone = "", Title = "";
        public static void PaintState(Graphics g, Rectangle r, string icon, string tone, string title, string text)
        {
            int w = Math.Min(r.Width - Theme.S(32), Theme.S(260)), h = Draw.WrapHeight(text, Theme.Caption, w), y = r.Y + (r.Height - Theme.S(24 + 12 + 24 + 4) - h) / 2;
            Icons.Paint(g, icon, r.X + (r.Width - Theme.S(24)) / 2, y, Theme.Tone(tone), 24, 0);
            Draw.Middle(g, title, Theme.Heading, new Rectangle(r.X, y + Theme.S(36), r.Width, Theme.S(24)), Theme.Text, TextFormatFlags.HorizontalCenter);
            Draw.Wrap(g, text, Theme.Caption, new Rectangle(r.X + (r.Width - w) / 2, y + Theme.S(64), w, h), Theme.TextMuted, TextFormatFlags.HorizontalCenter);
        }
        protected override void OnPaint(PaintEventArgs e) { Draw.Smooth(e.Graphics); PaintState(e.Graphics, ClientRectangle, Icon, Tone, Title, Text); }
    }

    // Fortschrittsbalken, bestimmt oder unbestimmt
    public class C3Progress : C3Page
    {
        static readonly double[] Swing = { .65, 0, .35, 1 };
        double value, shown, phase; bool endless;
        readonly object loop = new object();
        public C3Progress() { AccessibleRole = AccessibleRole.ProgressBar; Height = Theme.S(4); }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double Value
        {
            get { return value; }
            set
            {
                double v = Math.Max(0, Math.Min(1, value)), from = shown;
                this.value = v;
                Motion.Run(this, Theme.Slow, Theme.Standard, t => { shown = Motion.Mix(from, v, t); Invalidate(); });
            }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Endless { get { return endless; } set { endless = value; Animate(); Invalidate(); } }
        void Animate() { if (endless && Visible) Motion.Repeat(loop, Theme.Loop, t => { phase = t; Invalidate(); }); else Motion.Stop(loop); }
        protected override AccessibleObject CreateAccessibilityInstance() { return new Access(this); }
        class Access : ControlAccessibleObject
        {
            readonly C3Progress c;
            public Access(C3Progress owner) : base(owner) { c = owner; }
            public override string Value { get { return c.endless ? "" : (int)Math.Round(c.value * 100) + " %"; } }
        }
        protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); Animate(); }
        protected override void Dispose(bool disposing) { Motion.Stop(loop); base.Dispose(disposing); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            Draw.Fill(g, ClientRectangle, Height, Theme.Track);
            float x0 = 0, x1 = (float)(Width * shown);
            if (endless) { float w = Width * .35f; x0 = (float)(-w + (Width + w) * Motion.Ease(phase, Swing)); x1 = x0 + w; }
            // Bei reduzierter Bewegung steht der unbestimmte Balken still: volle Breite, halbe Deckkraft
            bool still = endless && !Motion.Enabled;
            if (still) { x0 = 0; x1 = Width; }
            x0 = Math.Max(0, x0); x1 = Math.Min(Width, x1);
            if (x1 - x0 > .5f) Draw.Fill(g, new RectangleF(x0, 0, x1 - x0, Height), Height, Motion.Fade(Theme.Accent, still ? .5 : 1));
        }
    }

    // Ladekreis mit kurzem Text
    public class C3Spinner : C3Page
    {
        double turn;
        void Animate() { if (Visible) Motion.Repeat(this, Theme.Spin, true, t => { turn = t; Invalidate(); }); else Motion.Stop(this); }
        protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); Animate(); }
        protected override void OnCreateControl() { base.OnCreateControl(); Animate(); }
        protected override void Dispose(bool disposing) { Motion.Stop(this); base.Dispose(disposing); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Draw.Smooth(e.Graphics);
            float d = Theme.S(16);
            Draw.Spinner(e.Graphics, new RectangleF(0, (Height - d) / 2, d, d), Theme.AccentText, turn);
            Draw.Middle(e.Graphics, Text, Theme.Caption, new Rectangle(Theme.S(24), 0, Width, Height), Theme.AccentText, TextFormatFlags.Left);
        }
    }

    // Tabelle -------------------------------------------------------------------

    // Karte mit Tabelle: weiches Scrollen, Auswahl, Rechtsklick, eigener leerer Zustand
    public class C3Table : C3Interactive
    {
        class Row { public string[] Cells; public string Tone; public double Heat, Glow, Chosen; }
        class Column { public string Title; public double Width; public bool Badge, Number; }
        readonly List<Column> columns = new List<Column>();
        readonly List<Row> rows = new List<Row>();
        List<Row> view = new List<Row>();
        readonly object scrollKey = new object(), barKey = new object();
        Row selected, hover;
        double scroll, scrollTo, bar; bool dragging, overBar, overMore; int dragY; double dragFrom;
        string query = "", status = "";
        int sortBy = -1, hotHead = -1; bool sortDown;
        public bool Sortable = true;                  // Klick auf den Spaltenkopf sortiert, ein dritter Klick hebt es auf
        public string EmptyTitle = "Nichts gefunden", EmptyText = "Ändere die Suche oder den Filter.";
        public event EventHandler SelectedChanged, ViewChanged;     // SelectedChanged auch, wenn die Auswahl verloren geht
        protected override string ExtraValue { get { return selected == null ? "" : string.Join(", ", selected.Cells); } }
        public event Action<Point> MenuRequested;     // Rechtsklick oder Punkte am Zeilenende, Lage am Bildschirm

        public C3Table() { AccessibleRole = AccessibleRole.Table; SetStyle(ControlStyles.StandardDoubleClick, true); Cursor = Cursors.Default; }

        static int HeadH { get { return Theme.RowCompact; } }
        static int RowH { get { return Theme.RowH; } }
        protected override Cursor Pointer { get { return Cursors.Default; } }
        int[] widths; int widthsFor = -1;

        // Jede Spalte bekommt Platz für ihren längsten Inhalt, der Rest verteilt sich nach Gewicht.
        // Reicht der Platz nicht, geben nur die breitesten Spalten nach. Ihre langen Texte brechen dann um.
        int[] Widths(int inner)
        {
            if (widths != null && widthsFor == inner && widths.Length == columns.Count) return widths;
            var need = new int[columns.Count];
            double sum = 0; int total = 0;
            for (int c = 0; c < columns.Count; c++)
            {
                var font = columns[c].Badge ? Theme.Caption : Theme.Body;
                int m = Draw.Measure(columns[c].Title, Theme.CaptionStrong) + (Sortable ? Theme.S(14) : 0);
                foreach (var row in rows) if (c < row.Cells.Length) m = Math.Max(m, Draw.Measure(row.Cells[c], font) + (columns[c].Badge ? Theme.S(16) : 0));
                need[c] = m + Theme.S(12); total += need[c]; sum += columns[c].Width;
            }
            int limit = int.MaxValue;
            if (total > inner)
            {
                int low = 0, high = inner;
                while (low < high)
                {
                    int mid = (low + high + 1) / 2, used = 0;
                    foreach (int n in need) used += Math.Min(n, mid);
                    if (used <= inner) low = mid; else high = mid - 1;
                }
                limit = low;
            }
            widths = new int[columns.Count];
            for (int c = 0; c < columns.Count; c++)
                widths[c] = total >= inner ? Math.Min(need[c], limit) : need[c] + (int)((inner - total) * columns[c].Width / sum);
            widthsFor = inner;
            return widths;
        }
        protected override void Dispose(bool disposing)
        {
            Motion.Stop(this); Motion.Stop(scrollKey); Motion.Stop(barKey);
            foreach (var row in rows) { Motion.Stop(row); Motion.Stop(row.Cells); }
            base.Dispose(disposing);
        }
        int TopY { get { return Ring + Theme.S(8); } }
        int BodyY { get { return TopY + HeadH; } }
        int BodyH { get { return Height - BodyY - Ring - Theme.S(8); } }
        double Max { get { return Math.Max(0, view.Count * RowH - BodyH); } }

        public void AddColumn(string title, double width, bool badge, bool number) { columns.Add(new Column { Title = title, Width = width, Badge = badge, Number = number }); }
        public void AddRow(string tone, params string[] cells) { rows.Add(new Row { Tone = tone, Cells = cells }); widths = null; Apply(); }
        public int Count { get { return view.Count; } }
        public string SelectedName { get { return selected == null ? "" : selected.Cells[0]; } }

        // Neue Zeile oben, sie leuchtet kurz auf
        public void Prepend(string tone, params string[] cells)
        {
            var r = new Row { Tone = tone, Cells = cells };
            sortBy = -1;   // sonst stünde die neue Zeile nicht oben
            rows.Insert(0, r); widths = null; Apply(); ScrollTo(0);
            Motion.Run(r, Theme.Loop, Theme.Standard, t => { r.Glow = 1 - t; Invalidate(); });
        }
        // Zeile mit diesem Namen (erste Zelle) ersetzen, die Auswahl bleibt
        public bool UpdateRow(string name, string tone, params string[] cells)
        {
            var r = rows.Find(x => x.Cells[0] == name);
            if (r == null) return false;
            Motion.Stop(r.Cells); r.Heat = 0;
            r.Tone = tone; r.Cells = cells; widths = null; Apply();
            return true;
        }
        public void Clear()
        {
            foreach (var r in rows) { Motion.Stop(r); Motion.Stop(r.Cells); }
            rows.Clear(); widths = null; scroll = scrollTo = 0; Apply();
        }
        public void RemoveSelected()
        {
            if (selected == null) return;
            int i = view.IndexOf(selected);
            rows.Remove(selected); selected = null; widths = null; Apply();
            if (view.Count > 0) Choose(view[Math.Min(i, view.Count - 1)]);
            else if (SelectedChanged != null) SelectedChanged(this, EventArgs.Empty);
        }
        // Text in einer beliebigen Spalte und Status in einer Spalte mit Punkt
        public void Filter(string text, string state) { query = text ?? ""; status = state ?? ""; Apply(); }

        void Apply()
        {
            view = rows.FindAll(r =>
            {
                if (status != "" && Array.IndexOf(r.Cells, status) < 0) return false;
                return query == "" || Array.Exists(r.Cells, c => CultureInfo.CurrentCulture.CompareInfo.IndexOf(c, query, CompareOptions.IgnoreCase) >= 0);
            });
            if (sortBy >= 0)
            {
                // Zahlen nach Wert, Datum nach Zeit, alles andere nach Alphabet. Bei Gleichstand bleibt die Reihenfolge.
                var order = new Dictionary<Row, int>();
                for (int i = 0; i < view.Count; i++) order[view[i]] = i;
                view.Sort((a, b) =>
                {
                    string x = sortBy < a.Cells.Length ? a.Cells[sortBy] : "", y = sortBy < b.Cells.Length ? b.Cells[sortBy] : "";
                    double p, q; DateTime d, e; int n;
                    // Ohne Tausenderpunkte, sonst gälte 12.11.2026 als Zahl
                    if (double.TryParse(x, NumberStyles.Float, CultureInfo.CurrentCulture, out p) && double.TryParse(y, NumberStyles.Float, CultureInfo.CurrentCulture, out q)) n = p.CompareTo(q);
                    else if (DateTime.TryParse(x, out d) && DateTime.TryParse(y, out e)) n = d.CompareTo(e);
                    else n = string.Compare(x, y, StringComparison.CurrentCultureIgnoreCase);
                    return n == 0 ? order[a].CompareTo(order[b]) : sortDown ? -n : n;
                });
            }
            bool lost = selected != null && !view.Contains(selected);
            if (lost) { selected.Chosen = 0; selected = null; }
            Warm(hover, 0); hover = null;
            scroll = Math.Min(scroll, Max); scrollTo = Math.Min(scrollTo, Max);
            Invalidate();
            if (ViewChanged != null) ViewChanged(this, EventArgs.Empty);
            if (lost && SelectedChanged != null) SelectedChanged(this, EventArgs.Empty);
        }

        public void SortBy(int column, bool descending) { sortBy = column; sortDown = descending; Apply(); }
        int HeadAt(Point p)
        {
            if (!Sortable || view.Count == 0 || p.Y < TopY || p.Y >= BodyY) return -1;
            int left = Ring + Theme.Pad, x = left;
            var cols = Widths(Width - 2 * left - Theme.S(28));
            for (int c = 0; c < cols.Length; c++) { if (p.X >= x && p.X < x + cols[c] - Theme.S(12)) return c; x += cols[c]; }
            return -1;
        }

        void Choose(Row r)
        {
            if (r == null || r == selected) return;
            var old = selected; selected = r;
            if (IsHandleCreated) AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
            // Alle anderen Zeilen klingen mit aus, sonst bliebe bei schnellen Wechseln eine Markierung stehen
            Motion.Run(this, Theme.Fast, Theme.Standard, t =>
            {
                foreach (var x in rows) if (x != r) x.Chosen = Math.Min(x.Chosen, 1 - t);
                r.Chosen = Math.Max(r.Chosen, t);
                Invalidate();
            });
            if (SelectedChanged != null) SelectedChanged(this, EventArgs.Empty);
        }
        // Lage in der gerade sichtbaren Reihenfolge, -1 hebt die Auswahl auf
        public void SelectRow(int index)
        {
            if (index >= 0 && index < view.Count) { Choose(view[index]); Reveal(index); return; }
            if (index != -1 || selected == null) return;
            Motion.Stop(this); selected = null;
            foreach (var r in rows) r.Chosen = 0;
            Invalidate();
            if (SelectedChanged != null) SelectedChanged(this, EventArgs.Empty);
        }
        void Reveal(int i)
        {
            if (i * RowH < scrollTo) ScrollTo(i * RowH);
            else if ((i + 1) * RowH > scrollTo + BodyH) ScrollTo((i + 1) * RowH - BodyH);
        }

        public void ScrollTo(double y)
        {
            scrollTo = Math.Max(0, Math.Min(Max, y));
            double from = scroll;
            Motion.Run(scrollKey, Theme.Slow, Theme.EaseEnter, t => { scroll = Motion.Mix(from, scrollTo, t); HoverAt(Hovered ? PointToClient(MousePosition) : new Point(-1, -1)); Invalidate(); });
        }
        protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); if (Max > 0) ScrollTo(scrollTo - e.Delta / 120.0 * SystemInformation.MouseWheelScrollLines * RowH * .6); var h = e as HandledMouseEventArgs; if (h != null) h.Handled = true; }
        protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); scroll = Math.Min(scroll, Max); scrollTo = Math.Min(scrollTo, Max); }

        RectangleF Thumb
        {
            get
            {
                if (Max <= 0) return RectangleF.Empty;
                float h = Math.Max(Theme.S(32), BodyH * BodyH / (float)(view.Count * RowH)), y = BodyY + (float)(scroll / Max * (BodyH - h)), w = Theme.S(4) + Theme.S(3) * (float)bar;
                return new RectangleF(Width - Ring - Theme.S(4) - w, y, w, h);
            }
        }
        void Bar(bool on)
        {
            if (on == overBar) return;
            overBar = on; double from = bar;
            Motion.Run(barKey, Theme.Fast, Theme.Standard, t => { bar = Motion.Mix(from, on ? 1 : 0, t); Invalidate(); });
        }

        Row RowAt(Point p)
        {
            if (p.Y < BodyY || p.Y >= BodyY + BodyH || p.X < Ring || p.X >= Width - Ring - (Max > 0 ? Theme.S(12) : 0)) return null;
            int i = (int)((p.Y - BodyY + scroll) / RowH);
            return i >= 0 && i < view.Count ? view[i] : null;
        }
        int MoreX { get { return Width - Ring - Theme.S(16 + 24); } }
        void HoverAt(Point p)
        {
            var r = dragging ? null : RowAt(p);
            bool more = r != null && p.X >= MoreX && MenuRequested != null;
            int head = dragging ? -1 : HeadAt(p);
            if (more != overMore || head != hotHead) { overMore = more; hotHead = head; Cursor = more || head >= 0 ? Cursors.Hand : Cursors.Default; Invalidate(); }
            if (r == hover) return;
            Warm(hover, 0); Warm(r, 1); hover = r;
        }
        // Eigener Schlüssel, damit Hover das Aufleuchten neuer Zeilen nicht abbricht
        void Warm(Row r, double to)
        {
            if (r == null) return;
            double from = r.Heat;
            Motion.Run(r.Cells, Theme.Fast, Theme.Standard, t => { r.Heat = Motion.Mix(from, to, t); Invalidate(); });
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (dragging)
            {
                float room = BodyH - Thumb.Height;
                if (room > 0) scroll = scrollTo = Math.Max(0, Math.Min(Max, dragFrom + (e.Y - dragY) / room * Max));
                Invalidate(); return;
            }
            Bar(Max > 0 && e.X >= Width - Ring - Theme.S(14) && e.Y >= BodyY);
            HoverAt(e.Location);
        }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); if (!dragging) Bar(false); HoverAt(new Point(-1, -1)); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Right) Focus();
            if (overBar && e.Button == MouseButtons.Left)
            {
                var t = Thumb;
                if (e.Y < t.Top || e.Y > t.Bottom) { ScrollTo(scroll + Math.Sign(e.Y - t.Top) * BodyH * .9); return; }
                Motion.Stop(scrollKey); dragging = true; dragY = e.Y; dragFrom = scroll; return;
            }
            int head = HeadAt(e.Location);
            if (head >= 0 && e.Button == MouseButtons.Left)
            {
                if (sortBy != head) SortBy(head, false); else if (!sortDown) SortBy(head, true); else SortBy(-1, false);
                return;
            }
            Choose(RowAt(e.Location));
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (dragging) { dragging = false; if (e.X < Width - Ring - Theme.S(14)) Bar(false); return; }
            var r = RowAt(e.Location);
            if (r == null || MenuRequested == null) return;
            if (e.Button == MouseButtons.Right || e.Button == MouseButtons.Left && e.X >= MoreX) MenuRequested(PointToScreen(e.Location));
        }
        protected override void OnMouseCaptureChanged(EventArgs e) { base.OnMouseCaptureChanged(e); if (!Capture && dragging) { dragging = false; Bar(false); } }
        protected override bool IsTrigger(Keys k) { return false; }
        protected override bool IsInputKey(Keys k) { return k == Keys.Up || k == Keys.Down || base.IsInputKey(k); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            int i = selected == null ? -1 : view.IndexOf(selected), page = Math.Max(1, BodyH / RowH - 1);
            switch (e.KeyCode)
            {
                case Keys.Down: SelectRow(Math.Min(view.Count - 1, i + 1)); break;
                case Keys.Up: SelectRow(Math.Max(0, i - 1)); break;
                case Keys.PageDown: SelectRow(Math.Min(view.Count - 1, i + page)); break;
                case Keys.PageUp: SelectRow(Math.Max(0, i - page)); break;
                case Keys.Home: SelectRow(0); break;
                case Keys.End: SelectRow(view.Count - 1); break;
                case Keys.Apps: if (i >= 0 && MenuRequested != null) MenuRequested(PointToScreen(new Point(MoreX, BodyY + (int)((i + 1) * RowH - scroll)))); break;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            var f = Face;
            Draw.Glass(g, f, Theme.RadiusPanel);
            int pad = Theme.Pad, left = Ring + pad, inner = Width - 2 * left - Theme.S(28);
            var cols = Widths(inner);
            if (view.Count == 0) { C3Empty.PaintState(g, Rectangle.Round(f), "search", "", EmptyTitle, EmptyText); PaintRing(g, f, Theme.RadiusPanel); return; }

            int x = left;
            foreach (var c in columns)
            {
                int w = cols[columns.IndexOf(c)];
                int n = columns.IndexOf(c);
                var tint = n == sortBy || n == hotHead ? Theme.TextSecondary : Theme.TextMuted;
                Draw.Middle(g, c.Title, Theme.CaptionStrong, new Rectangle(x, TopY, w - Theme.S(12), HeadH), tint, c.Number ? TextFormatFlags.Right : TextFormatFlags.Left);
                if (n == sortBy)
                {
                    int t0 = Draw.Measure(c.Title, Theme.CaptionStrong), at = c.Number ? x + w - Theme.S(12) - t0 - Theme.S(14) : x + t0 + Theme.S(4);
                    Icons.Paint(g, "chevron", at, TopY + (HeadH - Theme.S(10)) / 2, tint, 10, sortDown ? 0 : 180);
                }
                x += w;
            }
            Draw.Rule(g, left, BodyY - Theme.S(1), Width - 2 * left);

            var state = g.Save();
            g.SetClip(new Rectangle(0, BodyY, Width, BodyH), CombineMode.Intersect);
            int first = Math.Max(0, (int)(scroll / RowH));
            for (int i = first; i < view.Count; i++)
            {
                int y = BodyY + (int)Math.Round(i * RowH - scroll);
                if (y > BodyY + BodyH) break;
                var r = view[i];
                var face = new RectangleF(Ring + Theme.S(8), y, Width - 2 * Ring - Theme.S(16) - (Max > 0 ? Theme.S(6) : 0), RowH);
                Draw.Fill(g, face, Theme.RadiusItem, Motion.Fade(Theme.Active, Math.Max(r.Chosen, r.Glow)));
                Draw.Fill(g, face, Theme.RadiusItem, Motion.Fade(Theme.EdgeLow, r.Heat * (1 - r.Chosen)));
                bool next = i + 1 < view.Count;
                double quiet = Math.Max(r.Chosen, next ? view[i + 1].Chosen : 1);
                if (quiet < 1) using (var b = new SolidBrush(Motion.Fade(Theme.Line, 1 - quiet))) g.FillRectangle(b, left, y + RowH - Theme.S(1), Width - 2 * left, Theme.S(1));
                x = left;
                for (int c = 0; c < columns.Count && c < r.Cells.Length; c++)
                {
                    int w = cols[c];
                    var ink = c == 0 ? Motion.Lerp(Theme.Text, Theme.AccentText, r.Chosen) : Theme.TextSecondary;
                    int shift = 0;
                    if (columns[c].Badge) { Draw.Dot(g, x, y + RowH / 2f, Theme.Dot(r.Tone)); shift = Theme.S(16); }
                    var font = columns[c].Badge ? Theme.Caption : Theme.Body;
                    var align = (columns[c].Number ? TextFormatFlags.Right : TextFormatFlags.Left) | TextFormatFlags.PreserveGraphicsClipping;
                    int room = w - Theme.S(12) - shift;
                    if (Draw.Measure(r.Cells[c], font) <= room) Draw.Middle(g, r.Cells[c], font, new Rectangle(x + shift, y, room, RowH), ink, align, Theme.Body);
                    else
                    {
                        // Zwei kleinere Zeilen statt eines abgeschnittenen Textes
                        int h = Math.Min(RowH, Draw.WrapHeight(r.Cells[c], Theme.Caption, room));
                        Draw.Wrap(g, r.Cells[c], Theme.Caption, new Rectangle(x + shift, y + (RowH - h) / 2, room, h), ink, align);
                    }
                    x += w;
                }
                if (MenuRequested != null) Icons.Paint(g, "more", MoreX + Theme.S(4), y + (RowH - Theme.S(16)) / 2, overMore && r == hover ? Theme.Text : Motion.Fade(Theme.TextMuted, .55 + .45 * Math.Max(r.Heat, r.Chosen)));
            }
            g.Restore(state);
            var t = Thumb;
            if (!t.IsEmpty) Draw.Fill(g, t, t.Width, Motion.Lerp(Theme.BorderStrong, Theme.TextDisabled, dragging ? 1 : bar));
            PaintRing(g, f, Theme.RadiusPanel);
        }
    }
}
