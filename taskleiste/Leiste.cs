// Macht aus der Windows-Taskleiste schwebendes Glas, samt Karte für die Einstellungen. Ändert nur Form und Deckkraft des Fensters
// und legt eine Lichtkante darüber. Am Desktop schweben Inseln, an maximierten Fenstern schließt die Leiste ohne Lücke an. Es wird kein Code in den Explorer geladen.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.IO;
using System.Threading;
using System.Windows.Automation;
using System.Windows.Forms;
using C3Ui;
using Microsoft.Win32;

namespace C3Leiste
{
    static class Win
    {
        [StructLayout(LayoutKind.Sequential)] public struct Rect { public int L, T, R, B; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)] public struct Blend { public byte Op, Flags, Alpha, Format; }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindow(string cls, string title);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string cls, string title);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr SendMessageTimeout(IntPtr h, int msg, IntPtr w, string l, int flags, int ms, out IntPtr result);
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out Rect r);
        [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] public static extern int SetWindowRgn(IntPtr h, IntPtr region, bool redraw);
        [DllImport("user32.dll")] public static extern int GetWindowRgnBox(IntPtr h, out Rect r);
        public delegate void Event(IntPtr hook, int what, IntPtr h, int id, int child, int thread, int time);
        [DllImport("user32.dll")] public static extern IntPtr SetWinEventHook(int first, int last, IntPtr module, Event f, int process, int thread, int flags);
        [DllImport("user32.dll")] public static extern bool UnhookWinEvent(IntPtr hook);
        public delegate bool Each(IntPtr h, IntPtr l);
        [DllImport("user32.dll")] public static extern bool EnumWindows(Each f, IntPtr l);
        [DllImport("user32.dll")] public static extern bool IsZoomed(IntPtr h);
        [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
        [DllImport("user32.dll")] public static extern IntPtr MonitorFromWindow(IntPtr h, int flags);
        [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int what, out int value, int size);
        [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int what, out Rect value, int size);
        [DllImport("gdi32.dll")] public static extern IntPtr CreateRoundRectRgn(int l, int t, int r, int b, int w, int h);
        [DllImport("gdi32.dll")] public static extern IntPtr CreateRectRgn(int l, int t, int r, int b);
        [DllImport("gdi32.dll")] public static extern int CombineRgn(IntPtr target, IntPtr a, IntPtr b, int mode);
        [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr o);
        [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int index);
        [DllImport("user32.dll")] public static extern int SetWindowLong(IntPtr h, int index, int value);
        [DllImport("user32.dll")] public static extern bool SetLayeredWindowAttributes(IntPtr h, int key, byte alpha, int flags);
        [DllImport("user32.dll")] public static extern bool GetLayeredWindowAttributes(IntPtr h, out int key, out byte alpha, out int flags);
        [DllImport("user32.dll")] public static extern int GetWindowThreadProcessId(IntPtr h, out int process);
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr h, System.Text.StringBuilder s, int n);
        [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr h);
        [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr h, IntPtr dc);
        [DllImport("gdi32.dll")] public static extern int GetPixel(IntPtr dc, int x, int y);
        [DllImport("user32.dll")] public static extern IntPtr GetWindow(IntPtr h, int cmd);
        [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hh, int flags);
        [DllImport("user32.dll")] public static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dst, ref Point pos, ref Size size, IntPtr src, ref Point srcPos, int key, ref Blend blend, int flags);
        [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr dc);
        [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr dc);
        [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr dc, IntPtr o);

        public const int ExStyle = -20, Layered = 0x80000;
    }

    // Durchscheinendes Fenster über der Taskleiste. Lässt jeden Klick durch.
    class Ghost : Form
    {
        public Ghost() { FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; StartPosition = FormStartPosition.Manual; Text = "C3-Taskleiste"; }

        protected override bool ShowWithoutActivation { get { return true; } }
        protected override CreateParams CreateParams
        {
            get { var p = base.CreateParams; p.ExStyle |= 0x80000 | 0x20 | 0x80 | 0x08000000 | 8; return p; }   // durchscheinend, klickdurchlässig, nicht in Alt+Tab, nie aktiv, oben
        }

        protected void Push(Bitmap bmp, Point pos)
        {
            IntPtr dc = Win.CreateCompatibleDC(IntPtr.Zero), hb = bmp.GetHbitmap(Color.FromArgb(0)), old = Win.SelectObject(dc, hb);
            Point zero = Point.Empty; Size size = bmp.Size;
            var blend = new Win.Blend { Alpha = 255, Format = 1 };
            Win.UpdateLayeredWindow(Handle, IntPtr.Zero, ref pos, ref size, dc, ref zero, 0, ref blend, 2);
            Win.SelectObject(dc, old); Win.DeleteObject(hb); Win.DeleteDC(dc);
        }

        // Direkt über dem anderen Fenster bleiben, damit Vollbild und Menüs davor liegen
        public void Above(IntPtr h)
        {
            IntPtr above = Win.GetWindow(h, 3);
            if (above != Handle) Win.SetWindowPos(Handle, above, 0, 0, 0, 0, 1 | 2 | 0x10);
        }
    }

    // Das kleine Windows-Symbol. Windows kennt nur eine Größe für Startknopf und Programme zugleich,
    // deshalb verdeckt es das große mit der Farbe des Glases. Zeigt man darauf, wächst es bis zum echten.
    class Logo : Ghost
    {
        // Farben des Windows-Symbols, am Bildschirm gemessen. Gehören Microsoft und sind deshalb keine Tokens.
        static readonly Color Light = Color.FromArgb(123, 219, 255), Deep = Color.FromArgb(20, 164, 255);
        public const int Small = 15, Full = 23;

        public void Render(Point center, double size, double alpha, Color glass)
        {
            int side = Theme.S(Full) + 2;
            using (var bmp = new Bitmap(side, side, PixelFormat.Format32bppPArgb))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(glass); Draw.Smooth(g);
                    float full = (float)size * Theme.Scale, gap = Math.Max(1, (float)Math.Round(Theme.Scale)), tile = (full - gap) / 2, at = (side - full) / 2;
                    var box = new RectangleF(at, at, full, full);
                    using (var b = new LinearGradientBrush(RectangleF.Inflate(box, 1, 1), Color.FromArgb((int)alpha, Light), Color.FromArgb((int)alpha, Deep), 45f))
                        for (int i = 0; i < 4; i++) g.FillRectangle(b, at + i % 2 * (tile + gap), at + i / 2 * (tile + gap), tile, tile);
                }
                Push(bmp, new Point(center.X - side / 2, center.Y - side / 2));
            }
        }
    }

    // Die Lichtkante, genau über der Taskleiste
    class Edge : Ghost
    {
        public void Render(Rectangle bar, List<RectangleF> islands, double dock)
        {
            using (var bmp = new Bitmap(bar.Width, bar.Height, PixelFormat.Format32bppPArgb))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    Draw.Smooth(g);
                    float round = Theme.RadiusMenu * (float)(1 - dock);
                    if (dock < 1) foreach (var r in islands)
                    {
                        // Deckender Saum: glättet die harte Kante des Fensterausschnitts und hält die Hover-Flächen von Windows vom Rand fern.
                        // Breiter als 3 px würde er die Striche unter offenen Programmen verdecken.
                        Draw.Stroke(g, r, round, Motion.Fade(Theme.Popover, 1 - dock), Theme.S(3));
                        Draw.Stroke(g, r, round, Motion.Fade(Theme.EdgeLow, 1 - dock), Theme.S(1));
                        using (var path = Draw.Rounded(RectangleF.Inflate(r, -.5f * Theme.Scale, -.5f * Theme.Scale), round))
                        using (var light = new LinearGradientBrush(RectangleF.Inflate(r, 1, 1), Motion.Fade(Theme.Edge, 1 - dock), Color.FromArgb(0, Theme.Edge), 90f))
                        using (var pen = new Pen(light, Theme.S(1))) g.DrawPath(pen, path);
                    }
                    // Angedockt trennt nur eine feine Linie die Leiste vom Fenster darüber
                    using (var b = new SolidBrush(Motion.Fade(Theme.Line, dock))) g.FillRectangle(b, 0, 0, bar.Width, Theme.S(1));
                }
                Push(bmp, bar.Location);
            }
        }
    }

    // Wird im UI-Thread angelegt. Stop setzt die Windows-Taskleiste zurück.
    public sealed class Taskbar
    {
        // Vom Nutzer einstellbar. Maße bei 96 dpi. Deckkraft in Prozent, sie gilt auch für Symbole und Text.
        bool on = true, split = true;
        int gap = 2, pad = 4, opacity = 82;
        bool dirty, reset;
        static readonly string Options = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "taskleiste.txt");

        readonly Edge edge = new Edge();
        readonly Logo logo = new Logo();
        readonly System.Diagnostics.Stopwatch time = System.Diagnostics.Stopwatch.StartNew();
        double size = Logo.Full, sizeTo = Logo.Full; long calm, sampled = -9999; int startAt; Point center; Color glass;
        readonly System.Windows.Forms.Timer tick = new System.Windows.Forms.Timer { Interval = Rest };
        const int Rest = 250;                              // Grundtakt, Ereignisse von Windows wecken früher
        readonly object gate = new object();
        readonly AutoResetEvent look = new AutoResetEvent(false);
        readonly Win.Event wake; IntPtr hook, hookBar;
        List<Span> spans;
        List<RectangleF> target = new List<RectangleF>(), now = new List<RectangleF>();
        bool docked, shown;                                // docked: an einem Fenster anliegend, shown: die Leiste ist gerade verändert
        double dock, alpha = 255, goal = 255;              // aktueller Stand: 0 Inseln bis 1 angedockt, Deckkraft und ihr Ziel
        readonly byte dense = ((Color)((Hashtable)((Hashtable)C3Theme.Create()["Color"])["Glass"])["Float"]).A;   // angedockt mindestens so deckend
        volatile IntPtr bar; volatile bool running, idle;
        Rectangle bounds;

        struct Span { public float L, R; }

        public Taskbar()
        {
            Load();
            // Ein Fehler hier beendet nur die Leiste, nicht das Programm
            tick.Tick += delegate { try { Step(); } catch (Exception) { Stop(); } };
            wake = delegate { if (running) { tick.Stop(); tick.Interval = 15; tick.Start(); } };
            AppDomain.CurrentDomain.UnhandledException += delegate { Restore(); };
        }

        public void Start()
        {
            if (running) return;
            IntPtr h = edge.Handle;
            running = true;
            new Thread(Watch) { IsBackground = true, Name = "C3 Taskleiste" }.Start();
            hook = Win.SetWinEventHook(3, 0x17, IntPtr.Zero, wake, 0, 0, 0);   // Fensterwechsel, Verschieben, Minimieren
            tick.Start();
        }

        public void Stop()
        {
            if (!running) return;
            running = false; look.Set(); tick.Stop(); Motion.Stop(this); Motion.Stop(logo); Win.UnhookWinEvent(hook); Win.UnhookWinEvent(hookBar); hookBar = IntPtr.Zero; edge.Hide(); logo.Hide(); size = sizeTo = Logo.Full; bar = IntPtr.Zero; shown = false;
            if (dirty) Save();
            Restore();
        }

        void Load()
        {
            if (!File.Exists(Options)) return;
            foreach (string line in File.ReadAllLines(Options))
            {
                string[] p = line.Split('='); int v;
                if (p.Length != 2 || !int.TryParse(p[1], out v)) continue;
                if (p[0] == "an") on = v != 0;
                if (p[0] == "inseln") split = v != 0;
                if (p[0] == "rand") gap = Math.Max(2, Math.Min(6, v));
                if (p[0] == "innen") pad = Math.Max(0, Math.Min(12, v));
                if (p[0] == "deckkraft") opacity = Math.Max(65, Math.Min(100, v));
            }
        }

        void Save()
        {
            dirty = false;
            try { File.WriteAllLines(Options, new[] { "an=" + (on ? 1 : 0), "inseln=" + (split ? 1 : 0), "rand=" + gap, "innen=" + pad, "deckkraft=" + opacity }); }
            catch (IOException) { dirty = true; }
            catch (UnauthorizedAccessException) { dirty = true; }
        }

        // Fertige Karte für ein Einstellungsfenster. Änderungen gelten sofort. Maße bei 96 dpi, card.Height ist schon skaliert.
        public C3Card Card(int x, int y, int width)
        {
            var card = new C3Card { Title = "Taskleiste" };
            int at = 48, inner = width - 32;
            Action<string, bool, Action<bool>> toggle = (text, value, set) =>
            {
                Line(card, at, inner); Label(card, text, at, inner, 32);
                var sw = new C3Switch { AccessibleName = text, Checked = value };
                sw.Place(Theme.S(width - 56), Theme.S(at + 5), Theme.S(40), Theme.S(22));
                sw.CheckedChanged += delegate { set(sw.Checked); Changed(); };
                card.Controls.Add(sw); at += 40;
            };
            Action<string, int, int, int, string, Action<int>> slide = (text, min, max, value, unit, set) =>
            {
                Line(card, at, inner); Label(card, text, at, inner, 26);
                var shown = new C3Text { Text = value + unit, Font = Theme.Label, Tone = "text", End = true };
                shown.SetBounds(Theme.S(width - 96), Theme.S(at), Theme.S(80), Theme.S(26));
                var bar = new C3Slider { AccessibleName = text, Minimum = min, Maximum = max, Value = value };
                bar.Place(Theme.S(16), Theme.S(at + 27), Theme.S(inner), Theme.S(20));
                bar.ValueChanged += delegate { shown.Text = bar.Value + unit; set(bar.Value); Changed(); };
                card.Controls.Add(shown); shown.BringToFront(); card.Controls.Add(bar); at += 56;
            };
            toggle("Schwebendes Glas", on, v => { on = v; look.Set(); });
            toggle("Kleine Programmsymbole", Small, v => Small = v);
            toggle("In Inseln teilen", split, v => split = v);
            slide("Abstand zum Rand", 2, 6, gap, " px", v => gap = v);
            slide("Innenabstand", 0, 12, pad, " px", v => pad = v);
            slide("Deckkraft", 65, 100, opacity, " %", v => opacity = v);
            card.SetBounds(Theme.S(x), Theme.S(y), Theme.S(width), Theme.S(at + 4));
            return card;
        }

        // Einstellung von Windows: Personalisierung, Taskleiste, kleinere Schaltflächen.
        static bool Small
        {
            get { using (var k = Registry.CurrentUser.OpenSubKey(Explorer)) return k != null && k.GetValue("IconSizePreference") is int && (int)k.GetValue("IconSizePreference") == 0; }
            set
            {
                using (var k = Registry.CurrentUser.CreateSubKey(Explorer))
                    k.SetValue("IconSizePreference", value ? 0 : 1, RegistryValueKind.DWord);   // 0 immer klein, 1 nie
                IntPtr done; Win.SendMessageTimeout((IntPtr)0xffff, 0x1A, IntPtr.Zero, "TraySettings", 2, 200, out done);
            }
        }
        const string Explorer = @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced";

        static void Line(C3Card card, int y, int width)
        {
            if (y == 48) return;
            var line = new C3Rule(); line.SetBounds(Theme.S(16), Theme.S(y - 4), Theme.S(width), Theme.S(1)); card.Controls.Add(line);
        }

        static void Label(C3Card card, string text, int y, int width, int height)
        {
            var label = new C3Text { Text = text, Font = Theme.Body, Tone = "text" };
            label.SetBounds(Theme.S(16), Theme.S(y), Theme.S(width - 88), Theme.S(height)); card.Controls.Add(label);
        }

        void Changed() { dirty = true; reset = true; if (running) Step(); }

        static IntPtr Find() { return Win.FindWindow("Shell_TrayWnd", null); }

        public static void Restore()
        {
            IntPtr h = Find(); if (h == IntPtr.Zero) return;
            Win.SetLayeredWindowAttributes(h, 0, 255, 2);
            Win.SetWindowLong(h, Win.ExStyle, Win.GetWindowLong(h, Win.ExStyle) & ~Win.Layered);
            Win.SetWindowRgn(h, IntPtr.Zero, true);
        }

        // Fragt, wo Symbole liegen, sobald sich die Leiste ändert, sonst nur alle zehn Sekunden. Angedockt oder aus ruht die Suche.
        // Eigener Thread, weil der Explorer langsam antworten kann.
        void Watch()
        {
            var buttons = new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button);
            var cache = new CacheRequest { AutomationElementMode = AutomationElementMode.None };
            cache.Add(AutomationElement.BoundingRectangleProperty); cache.Add(AutomationElement.ClassNameProperty); cache.Add(AutomationElement.AutomationIdProperty);
            long last = 0; int rounds = 0, soon = 0;
            while (running)
            {
                if (look.WaitOne(idle ? 5000 : 200)) soon = 3;
                if (idle || !running) continue;
                long mark = Mark(bar);
                if (mark != last) { last = mark; soon = 4; }
                if (soon > 0) soon--; else if (++rounds < 50) continue;
                rounds = 0;
                try
                {
                    IntPtr h = bar; Win.Rect w;
                    if (h != IntPtr.Zero && Win.GetWindowRect(h, out w))
                    {
                        var list = new List<Span>();
                        var root = AutomationElement.FromHandle(h);   // außerhalb des Caches, sonst fehlt der Verweis
                        using (cache.Activate())
                            foreach (AutomationElement e in root.FindAll(TreeScope.Descendants, buttons))
                            {
                                var r = e.Cached.BoundingRectangle;
                                if (r.IsEmpty || r.Width < 1 || r.Height < 1 || e.Cached.ClassName == "SystemTray.ShowDesktopButton") continue;
                                float l, a; Air(e.Cached.ClassName, e.Cached.AutomationId, r.Width / Theme.Scale, out l, out a);
                                list.Add(new Span { L = (float)r.Left - w.L + l, R = (float)r.Right - w.L - a });
                            }
                        if (list.Count > 0)
                        {
                            list.Sort((a, b) => a.L.CompareTo(b.L));
                            lock (gate) spans = list;
                        }
                    }
                }
                catch (Exception) { }   // Explorer startet neu oder antwortet nicht, beim nächsten Mal wieder
            }
        }

        // Luft zwischen Schaltfläche und sichtbarem Symbol, am Bildschirm gemessen. So zählt für die Abstände, was man sieht.
        static void Air(string type, string id, double width, out float left, out float right)
        {
            float a = width < 40 ? 8 : 10, b = a - 3;                   // kleine und große Symbole, rechts so viel Luft wie links am kleinen Windows-Symbol
            if (id == "StartButton") a = b = width < 40 ? 8 : 11;
            else if (type == "SystemTray.NormalButton") a = b = 8;      // 3 px weniger als gemessen, sonst reicht die Hover-Fläche bis an die Kante
            else if (id == "SearchButton") a = b = 0;
            else if (type == "SystemTray.OmniButton") { a = 4; b = 0; }
            else if (type.StartsWith("SystemTray.")) a = b = 4;
            left = a * Theme.Scale; right = b * Theme.Scale;
        }

        // Billiger Vergleichswert aus den Fenstern der Leiste. Ihre Lage ändert sich mit jedem neuen Symbol.
        static long Mark(IntPtr h)
        {
            long sum = 17; Win.Rect r;
            foreach (string name in new[] { "Start", "ReBarWindow32", "TrayNotifyWnd" })
                if (Win.GetWindowRect(Win.FindWindowEx(h, IntPtr.Zero, name, null), out r)) sum = sum * 31 + r.L * 7919L + r.R;
            return sum;
        }

        // Benachbarte Symbole bilden eine Insel, größere Lücken trennen
        List<RectangleF> Islands(List<Span> all, int width, int height)
        {
            var list = new List<RectangleF>();
            int edge = Theme.S(gap), inside = Theme.S(8 + pad);
            if (!split) { list.Add(RectangleF.FromLTRB(edge, edge, width - edge, height - edge)); return list; }
            float l = all[0].L, r = all[0].R;
            Action add = delegate { list.Add(RectangleF.FromLTRB(Math.Max(edge, l - inside), edge, Math.Min(width - edge, r + inside), height - edge)); };
            foreach (var s in all)
            {
                if (s.L - r > Theme.S(56)) { add(); l = s.L; r = s.R; }
                r = Math.Max(r, s.R);
            }
            add();
            return list;
        }

        // Angedockt: dieselben Inseln, bis zum Rand und bis zur Mitte der Lücken gedehnt
        static List<RectangleF> Join(List<RectangleF> list, int width, int height)
        {
            var full = new List<RectangleF>();
            for (int i = 0; i < list.Count; i++)
                full.Add(RectangleF.FromLTRB(i == 0 ? 0 : (float)Math.Round((list[i - 1].Right + list[i].X) / 2), 0,
                    i == list.Count - 1 ? width : (float)Math.Round((list[i].Right + list[i + 1].X) / 2), height));
            return full;
        }

        // Liegt ein Fenster an der Leiste an, maximiert oder unten eingerastet?
        static bool Touched(IntPtr bar, int top)
        {
            IntPtr monitor = Win.MonitorFromWindow(bar, 2); bool hit = false;
            Win.EnumWindows((h, l) =>
            {
                if (!Win.IsWindowVisible(h) || Win.IsIconic(h) || (Win.GetWindowLong(h, -16) & 0x40000) == 0 && !Win.IsZoomed(h)) return true;
                int cloaked; Win.Rect r;
                if (Win.DwmGetWindowAttribute(h, 14, out cloaked, 4) == 0 && cloaked != 0) return true;   // anderer virtueller Desktop
                if (Win.MonitorFromWindow(h, 2) != monitor) return true;
                hit = Win.IsZoomed(h) || Win.DwmGetWindowAttribute(h, 9, out r, 16) == 0 && r.R > r.L && Math.Abs(r.B - top) <= 2;
                return !hit;
            }, IntPtr.Zero);
            return hit;
        }

        static bool Same(List<RectangleF> a, List<RectangleF> b)
        {
            if (a.Count != b.Count) return false;
            for (int i = 0; i < a.Count; i++) if (Math.Abs(a[i].X - b[i].X) > .5f || Math.Abs(a[i].Y - b[i].Y) > .5f || Math.Abs(a[i].Right - b[i].Right) > .5f || Math.Abs(a[i].Height - b[i].Height) > .5f) return false;
            return true;
        }

        void Step()
        {
            tick.Interval = Rest;
            if (dirty && Control.MouseButtons == MouseButtons.None) Save();   // beim Ziehen erst am Ende
            IntPtr h = Find(); Win.Rect w;
            if (h != bar) { bar = h; shown = false; now.Clear(); target.Clear(); Motion.Stop(this); lock (gate) spans = null; Follow(h); }   // auch nach einem Neustart des Explorers
            idle = !on || docked && shown;
            if (!on && !shown) return;
            if (h == IntPtr.Zero || !Win.GetWindowRect(h, out w)) { edge.Hide(); logo.Hide(); return; }

            // Beim Ziehen eines Fensters abwarten, bis es liegt
            if (Control.MouseButtons == MouseButtons.None)
            {
                bool touch = Touched(h, w.T);
                if (docked && !touch) look.Set();   // Symbole können sich inzwischen geändert haben
                docked = touch;
            }
            List<Span> all; lock (gate) all = spans;
            if (all == null) return;
            var place = Rectangle.FromLTRB(w.L, w.T, w.R, w.B);
            bool moved = place != bounds; bounds = place;
            bool full = docked || !on;             // auch das Ausschalten fließt erst zur ganzen Leiste
            var next = Islands(all, place.Width, place.Height);
            if (full) next = Join(next, place.Width, place.Height);
            double want = !on || !Theme.Lights ? 255 : Math.Round(docked ? Math.Max(opacity * 2.55, dense) : opacity * 2.55);

            if (!shown) { shown = true; now = Join(next, place.Width, place.Height); dock = 1; alpha = 255; }   // Start aus der normalen Leiste
            if (moved || want != goal || !Same(next, target) || (full ? 1 : 0) != dock && !Motion.Busy(this)) Flow(h, next, full ? 1 : 0, want, moved || reset && on && dock == 0 && !full);
            else if (!Motion.Busy(this)) Keep(h);
            reset = false;
            if (!shown) return;

            if (!Win.IsWindowVisible(h)) { edge.Hide(); logo.Hide(); return; }
            if (!edge.Visible) { edge.Show(); edge.Render(bounds, now, dock); }
            edge.Above(h);
            Start(h);
        }

        // Meldet, wenn sich Teile der Leiste verschieben, etwa durch ein neues Symbol
        void Follow(IntPtr h)
        {
            if (hookBar != IntPtr.Zero) Win.UnhookWinEvent(hookBar);
            int process, thread = h == IntPtr.Zero ? 0 : Win.GetWindowThreadProcessId(h, out process);
            hookBar = thread == 0 ? IntPtr.Zero : Win.SetWinEventHook(0x800B, 0x800B, IntPtr.Zero, wake, 0, thread, 0);
        }

        // Hält das Windows-Symbol klein, solange niemand darauf zeigt und nichts wandert
        void Start(IntPtr h)
        {
            Win.Rect r; IntPtr start = Win.FindWindowEx(h, IntPtr.Zero, "Start", null);
            if (!on || start == IntPtr.Zero || !Win.GetWindowRect(start, out r) || r.R - r.L < Theme.S(40)) { Motion.Stop(logo); logo.Hide(); size = sizeTo = Logo.Full; return; }
            long ms = time.ElapsedMilliseconds;
            if (r.L != startAt) { startAt = r.L; calm = ms + 450; }   // Windows schiebt die Symbole gerade
            Point m = Cursor.Position;
            bool near = m.Y > r.T - Theme.S(80) && m.X > r.L - Theme.S(120) && m.X < r.R + Theme.S(120);
            bool hover = m.X >= r.L && m.X < r.R && m.Y >= r.T && m.Y < r.B;
            var type = new System.Text.StringBuilder(64); Win.GetClassName(Win.GetForegroundWindow(), type, 64);
            bool open = type.ToString() == "Windows.UI.Core.CoreWindow";   // Startmenü oder Suche, die Schaltfläche leuchtet dann
            if (hover || open) calm = ms + 200;                            // danach blendet Windows die Hover-Fläche aus
            bool grow = ms < calm;
            if (near || grow) tick.Interval = 30;

            center = new Point(r.L + (r.R - r.L + 1) / 2, (r.T + r.B) / 2);
            if (!grow && ms - sampled > 1000)
            {
                sampled = ms;
                IntPtr dc = Win.GetDC(IntPtr.Zero); int c = Win.GetPixel(dc, center.X - Theme.S(15), center.Y); Win.ReleaseDC(IntPtr.Zero, dc);
                var seen = Color.FromArgb(c & 255, c >> 8 & 255, c >> 16 & 255);
                if (c != -1 && seen.GetBrightness() < .25f && seen != glass) { glass = seen; if (logo.Visible) logo.Render(center, size, alpha, glass); }
            }
            double to = grow ? Logo.Full : Logo.Small;
            if (to != sizeTo)
            {
                double from = size; sizeTo = to;
                if (!grow) logo.Show();
                Motion.Run(logo, grow ? Theme.Fast : Theme.Normal, Theme.Standard, k =>
                {
                    size = from + (to - from) * k;
                    if (k >= 1 && to == Logo.Full) logo.Hide(); else logo.Render(center, size, alpha, glass);
                });
            }
            if (logo.Visible) logo.Above(edge.Handle);
        }

        // Fließt vom aktuellen Stand zum neuen. Unterbrochene Bewegungen gehen von dort weiter, wo sie gerade sind.
        void Flow(IntPtr h, List<RectangleF> next, double dockTo, double alphaTo, bool jump)
        {
            target = next; goal = alphaTo;
            var from = now.Count == next.Count ? new List<RectangleF>(now) : dock == 1 && dockTo == 0 ? Join(next, bounds.Width, bounds.Height) : next;
            double dockFrom = dock, alphaFrom = alpha;
            Action<double> step = k =>
            {
                now = new List<RectangleF>();
                for (int i = 0; i < next.Count; i++)
                    now.Add(RectangleF.FromLTRB(Mix(from[i].X, next[i].X, k), Mix(from[i].Y, next[i].Y, k), Mix(from[i].Right, next[i].Right, k), Mix(from[i].Bottom, next[i].Bottom, k)));
                dock = k >= 1 ? dockTo : dockFrom + (dockTo - dockFrom) * k; alpha = k >= 1 ? alphaTo : alphaFrom + (alphaTo - alphaFrom) * k;
                if (k >= 1 && !on) { shown = false; edge.Hide(); logo.Hide(); size = sizeTo = Logo.Full; Restore(); return; }
                Shape(h); Glass(h); edge.Render(bounds, now, dock);
                if (logo.Visible && !Motion.Busy(logo)) logo.Render(center, size, alpha, glass);
            };
            if (jump) { Motion.Stop(this); step(1); } else Motion.Run(this, Theme.Glide, Theme.Liquid, step);
        }

        // Windows setzt die Form gelegentlich zurück
        void Keep(IntPtr h)
        {
            Win.Rect box;
            if (Win.GetWindowRgnBox(h, out box) == 0) Shape(h);
            Glass(h);
        }

        static float Mix(float a, float b, double k) { return (float)(a + (b - a) * k); }

        void Shape(IntPtr h)
        {
            IntPtr all = Win.CreateRectRgn(0, 0, 0, 0);
            foreach (var f in now)
            {
                var r = Rectangle.Round(f);
                int round = (int)Math.Round(2 * Theme.RadiusMenu * (1 - dock));
                IntPtr one = round < 2 ? Win.CreateRectRgn(r.Left, r.Top, r.Right, r.Bottom) : Win.CreateRoundRectRgn(r.Left, r.Top, r.Right + 1, r.Bottom + 1, round, round);
                Win.CombineRgn(all, all, one, 2); Win.DeleteObject(one);
            }
            if (Win.SetWindowRgn(h, all, true) == 0) Win.DeleteObject(all);   // sonst gehört der Ausschnitt jetzt Windows
        }

        void Glass(IntPtr h)
        {
            byte want = (byte)Math.Round(alpha), have; int key, flags;
            int style = Win.GetWindowLong(h, Win.ExStyle);
            if ((style & Win.Layered) != 0 && Win.GetLayeredWindowAttributes(h, out key, out have, out flags) && have == want) return;
            Win.SetWindowLong(h, Win.ExStyle, style | Win.Layered);
            Win.SetLayeredWindowAttributes(h, 0, want, 2);
        }
    }
}
