// Hängt das Bild hinter die Desktopsymbole und gibt den Takt vor.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using C3Ui;

static class Win
{
    [StructLayout(LayoutKind.Sequential)] public struct Rect { public int L, T, R, B; }
    [StructLayout(LayoutKind.Sequential)] public struct Power { public byte Ac, Battery, Percent, Saver; public int Life, Full; }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct MonitorInfo { public int Size; public Rect Area, Work; public int Flags; }
    public delegate bool Each(IntPtr h, IntPtr l);
    public delegate bool EachMonitor(IntPtr m, IntPtr dc, IntPtr r, IntPtr l);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string type, string title);
    [DllImport("user32.dll")] public static extern IntPtr SendMessageTimeout(IntPtr h, int msg, IntPtr w, IntPtr l, int flags, int ms, out IntPtr result);
    [DllImport("user32.dll")] public static extern bool EnumWindows(Each f, IntPtr l);
    [DllImport("user32.dll")] public static extern bool EnumDisplayMonitors(IntPtr dc, IntPtr clip, EachMonitor f, IntPtr l);
    [DllImport("user32.dll")] public static extern bool GetMonitorInfo(IntPtr m, ref MonitorInfo i);
    [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int ht, int flags);
    [DllImport("user32.dll")] public static extern bool SetLayeredWindowAttributes(IntPtr h, int key, byte alpha, int flags);
    [DllImport("user32.dll")] public static extern bool GetLayeredWindowAttributes(IntPtr h, out int key, out byte alpha, out int flags);
    [DllImport("user32.dll")] public static extern int MapWindowPoints(IntPtr from, IntPtr to, ref Rect r, int n);
    [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] public static extern bool GetCursorPos(out Point p);
    [DllImport("user32.dll")] public static extern IntPtr SetThreadDpiAwarenessContext(IntPtr c);
    [DllImport("user32.dll")] public static extern int MsgWaitForMultipleObjectsEx(int n, IntPtr h, int ms, int mask, int flags);
    [DllImport("dwmapi.dll")] public static extern int DwmFlush();
    [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int a, out int v, int size);
    [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int a, out Rect v, int size);
    [DllImport("kernel32.dll")] public static extern bool GetSystemPowerStatus(out Power p);
}

sealed class Desktop
{
    // Bilder je Sekunde am Netz und im Akkubetrieb. Mehr sieht man bei so langsamer Bewegung nicht.
    const double FastRate = 45, SlowRate = 30;

    sealed class Surface : NativeWindow
    {
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0084) { m.Result = (IntPtr)(-1); return; }    // Mausklicks gehen an den Desktop
            if (m.Msg == 0x0014) { m.Result = (IntPtr)1; return; }       // Hintergrund nicht löschen
            base.WndProc(ref m);
        }
    }

    readonly Thread thread;
    volatile bool quit, changed;
    public volatile bool Moving = true, Word = true, Code, Tidy, Away;         // Away: gesperrt oder Bildschirm aus
    public volatile string Error;
    List<Rectangle> groups = new List<Rectangle>();
    float shown = 1;                                                     // Einblenden nach einem Umzug der Symbole
    double time;                                                         // läuft nur, solange sich etwas bewegt

    public Desktop() { thread = new Thread(Work) { IsBackground = true, Name = "C3 Wallpaper" }; thread.SetApartmentState(ApartmentState.STA); }
    public void Start() { thread.Start(); }
    public void Stop() { quit = true; thread.Join(3000); }
    public void Change() { changed = true; }

    void Work()
    {
        Win.SetThreadDpiAwarenessContext((IntPtr)(-4));                  // echte Pixel auf jedem Monitor
        while (!quit)
        {
            try { Attach(); Error = null; }
            catch (Exception e) { Error = e.Message; }
            // Nach einem Neustart des Explorers oder des Grafiktreibers neu anhängen
            if (!quit && !changed) Rest(1000);
        }
    }

    // Warten, ohne Nachrichten liegen zu lassen. Sonst würde der Explorer mit uns warten.
    static void Rest(int ms)
    {
        var w = Stopwatch.StartNew();
        do { Win.MsgWaitForMultipleObjectsEx(0, IntPtr.Zero, Math.Max(1, ms - (int)w.ElapsedMilliseconds), 0x04FF, 4); Application.DoEvents(); }
        while (w.ElapsedMilliseconds < ms);
    }

    static List<Win.MonitorInfo> Monitors()
    {
        var list = new List<Win.MonitorInfo>();
        Win.EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (m, dc, r, l) =>
        {
            var i = new Win.MonitorInfo { Size = Marshal.SizeOf(typeof(Win.MonitorInfo)) };
            if (Win.GetMonitorInfo(m, ref i)) list.Add(i);
            return true;
        }, IntPtr.Zero);
        return list;
    }

    static string Key(List<Win.MonitorInfo> list) { return string.Join(";", list.Select(m => m.Area.L + "," + m.Area.T + "," + m.Area.R + "," + m.Area.B)); }

    // Elternfenster und das Fenster, unter dem das Bild liegen muss
    static IntPtr Host(out IntPtr above)
    {
        IntPtr progman = Win.FindWindowEx(IntPtr.Zero, IntPtr.Zero, "Progman", null), done, worker = IntPtr.Zero;
        above = IntPtr.Zero;
        if (progman == IntPtr.Zero) return IntPtr.Zero;
        // Damit legt der Explorer eine eigene Ebene hinter den Symbolen an
        Win.SendMessageTimeout(progman, 0x052C, (IntPtr)0xD, (IntPtr)1, 0, 1000, out done);
        IntPtr icons = Win.FindWindowEx(progman, IntPtr.Zero, "SHELLDLL_DefView", null);
        if (icons != IntPtr.Zero && (Win.GetWindowLong(progman, -20) & 0x00200000) != 0) { above = icons; return progman; }   // Windows 11 ab 24H2
        Win.EnumWindows((h, l) =>
        {
            if (Win.FindWindowEx(h, IntPtr.Zero, "SHELLDLL_DefView", null) != IntPtr.Zero) worker = Win.FindWindowEx(IntPtr.Zero, h, "WorkerW", null);
            return true;
        }, IntPtr.Zero);
        return worker;
    }

    void Attach()
    {
        IntPtr above, host = Host(out above);
        if (host == IntPtr.Zero) return;
        changed = false;
        var monitors = Monitors();
        if (monitors.Count == 0) return;
        string key = Key(monitors);
        int left = monitors.Min(m => m.Area.L), top = monitors.Min(m => m.Area.T);
        int width = monitors.Max(m => m.Area.R) - left, height = monitors.Max(m => m.Area.B) - top;
        var place = new Win.Rect { L = left, T = top };
        Win.MapWindowPoints(IntPtr.Zero, host, ref place, 1);

        var areas = monitors.Select(m => new Rectangle(m.Work.L - left, m.Work.T - top, m.Work.R - m.Work.L, m.Work.B - m.Work.T)).ToList();
        if (Tidy) DesktopIcons.Tidy(areas, true);
        groups = DesktopIcons.Groups(); shown = 1;
        var surface = new Surface();
        surface.CreateHandle(new CreateParams
        {
            Caption = "C3-Wallpaper", ClassStyle = 0x20, Parent = host, X = place.L, Y = place.T, Width = width, Height = height,
            Style = 0x40000000 | 0x04000000 | 0x02000000, ExStyle = 0x00080000 | 0x08000000 | 0x00000020
        });
        try
        {
            Win.SetLayeredWindowAttributes(surface.Handle, 0, 255, 2);
            using (var scene = new Scene(surface.Handle))
            {
                scene.Layout(monitors.Select(m => new Rectangle(m.Area.L - left, m.Area.T - top, m.Area.R - m.Area.L, m.Area.B - m.Area.T)).ToList(), height, Word, Code, groups);
                Paint(scene, PointF.Empty, 0);
                Win.SetWindowPos(surface.Handle, above, 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010 | 0x0040);
                if (above != IntPtr.Zero)
                {
                    // Die Ebene mit dem Standbild bleibt ganz unten
                    IntPtr still = Win.FindWindowEx(host, IntPtr.Zero, "WorkerW", null);
                    if (still != IntPtr.Zero) Win.SetWindowPos(still, (IntPtr)1, 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010);
                }
                Paint(scene, PointF.Empty, 0);
                Animate(scene, surface.Handle, monitors, key, new Point(left, top));
            }
        }
        finally { surface.DestroyHandle(); }
    }

    void Paint(Scene scene, PointF mouse, float light) { scene.Draw(0, time, mouse, light, shown); scene.Show(); }

    void Animate(Scene scene, IntPtr window, List<Win.MonitorInfo> monitors, string key, Point origin)
    {
        var clock = Stopwatch.StartNew();
        double last = 0, check = 0, look = 0, speed = 0, light = 0, mx = 0, my = 0, rate = FastRate;
        bool run = false, seen = false, first = true;
        while (!quit && !changed)
        {
            Application.DoEvents();
            double now = clock.Elapsed.TotalSeconds;
            if (now >= check)
            {
                check = now + .5;
                if (!Win.IsWindow(window)) return;
                if (Key(Monitors()) != key) return;
                Win.Power p; Win.GetSystemPowerStatus(out p);
                rate = p.Ac == 0 ? SlowRate : FastRate;
                seen = !Away && Visible(monitors);
                run = seen && Moving && p.Saver == 0 && Native.SystemAnimations();
            }
            if (seen && now >= look)
            {
                // Verschobene Symbole nehmen ihr Glas und ihre Leiterbahnen mit
                look = now + 1;
                if (Tidy) DesktopIcons.Tidy(monitors.Select(m => new Rectangle(m.Work.L - origin.X, m.Work.T - origin.Y, m.Work.R - m.Work.L, m.Work.B - m.Work.T)).ToList(), false);
                var moved = DesktopIcons.Groups();
                if (!moved.SequenceEqual(groups)) { groups = moved; scene.Groups(groups); shown = run ? 0 : 1; if (!run) Paint(scene, PointF.Empty, 0); }
            }
            if (!run) { speed = light = 0; first = true; Rest(500); last = clock.Elapsed.TotalSeconds; continue; }

            // Bilder des Monitors abwarten, bis das nächste fällig ist
            do
            {
                double before = clock.Elapsed.TotalSeconds;
                if (Win.DwmFlush() != 0 || clock.Elapsed.TotalSeconds - before < .001) Thread.Sleep(4);
                now = clock.Elapsed.TotalSeconds;
            } while (now - last < 1 / rate - .004);

            double step = Math.Min(now - last, .1);
            last = now;
            shown = (float)Math.Min(1, shown + step / .6);
            speed += (1 - speed) * (1 - Math.Exp(-step / .8));           // sanft anlaufen
            time += step * speed;

            // Das Mauslicht folgt träge und bleibt weich
            Point c;
            bool found = Win.GetCursorPos(out c);
            double follow = first ? 1 : 1 - Math.Exp(-step / .28);
            if (found) { mx += (c.X - origin.X - mx) * follow; my += (c.Y - origin.Y - my) * follow; }
            light += ((found ? 1 : 0) - light) * (1 - Math.Exp(-step / .6));
            first = false;
            Paint(scene, new PointF((float)mx, (float)my), (float)light);
        }
    }

    // Ist auf mindestens einem Monitor etwas vom Desktop zu sehen?
    static bool Visible(List<Win.MonitorInfo> monitors)
    {
        var open = new List<Win.MonitorInfo>(monitors);
        var name = new StringBuilder(64);
        Win.EnumWindows((h, l) =>
        {
            int hidden, key, flags; byte alpha; Win.Rect r;
            if (!Win.IsWindowVisible(h) || Win.IsIconic(h)) return true;
            if (Win.DwmGetWindowAttribute(h, 14, out hidden, 4) == 0 && hidden != 0) return true;
            int ex = Win.GetWindowLong(h, -20);
            if ((ex & 0x20) != 0) return true;
            if ((ex & 0x00080000) != 0 && (!Win.GetLayeredWindowAttributes(h, out key, out alpha, out flags) || (flags & 1) != 0 || ((flags & 2) != 0 && alpha < 255))) return true;
            Win.GetClassName(h, name, name.Capacity);
            string type = name.ToString();
            if (type == "Progman" || type == "WorkerW") return true;
            if (Win.DwmGetWindowAttribute(h, 9, out r, 16) != 0) return true;
            open.RemoveAll(m => r.L <= m.Work.L && r.T <= m.Work.T && r.R >= m.Work.R && r.B >= m.Work.B);
            return open.Count > 0;
        }, IntPtr.Zero);
        return open.Count > 0;
    }
}
