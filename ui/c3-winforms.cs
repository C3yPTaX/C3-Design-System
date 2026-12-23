// C3yPTaX Design System: Bausteine für Windows-Programme (WinForms)
//
// Das Gegenstück zu c3-ui.css und c3-ui.js. Darf übernommen, gekürzt und angepasst werden.
// Läuft in Windows PowerShell 5.1 über Add-Type und in jedem C#-Projekt ab .NET Framework 4.8.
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
        public static bool Loaded;             // schon geladen, auch mit eigener Skalierung. Die Ladedatei lässt es dann dabei
        public static bool Lights = true;
        public static Color Canvas, LightAccent, LightSecondary, LightBase;
        public static Color Panel, Control, Active, Line, Edge, EdgeLow, Field, Popover, Overlay, Track;
        public static Color Text, TextSecondary, TextMuted, TextDisabled, OnAccent, Link;
        public static Color Accent, AccentHover, AccentPressed, AccentText, Focus;
        public static Color BorderControl, BorderSubtle, BorderDefault, BorderStrong;
        public static Color ControlHover, ControlPressed, Disabled, Skeleton;
        public static Color Success, Warning, Danger, DangerSolid, DangerSolidHover, DangerSubtle, DangerBorder, SuccessBorder;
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
            Loaded = true;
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
            DangerSubtle = c("Status.DangerSubtle"); DangerBorder = c("Status.DangerBorder"); SuccessBorder = c("Status.SuccessBorder");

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

    // Texte ---------------------------------------------------------------------

    // Alle Wörter, die die Bausteine selbst mitbringen. Voreinstellung Deutsch.
    // Texts.Use("en") schaltet zur Laufzeit um, Texts.Set("cancel", "Zurück") ändert einen Text der aktuellen Sprache.
    public static class Texts
    {
        static readonly Dictionary<string, Dictionary<string, string>> all = new Dictionary<string, Dictionary<string, string>>
        {
            { "de", new Dictionary<string, string> {
                { "cancel", "Abbrechen" }, { "close", "Schließen" }, { "ok", "Verstanden" }, { "done", "Fertig" }, { "retry", "Erneut versuchen" },
                { "loading", "Wird geladen" }, { "locked", "Gesperrt" }, { "show", "Anzeigen" }, { "hide", "Verbergen" },
                { "copy", "Kopieren" }, { "selectAll", "Alles markieren" }, { "ctrl", "Strg" },
                { "emptyTitle", "Nichts gefunden" }, { "emptyText", "Ändere die Suche oder den Filter." }, { "logEmpty", "Noch keine Einträge" }, { "log", "Protokoll" }, { "toEnd", "Zum Ende" },
                { "nav", "Hauptnavigation" }, { "press", "Drücken" }, { "percent", "{0} %" },
                { "stepOpen", "Offen" }, { "stepActive", "Aktiv" }, { "stepDone", "Erledigt" }, { "stepError", "Fehler" } } },
            { "en", new Dictionary<string, string> {
                { "cancel", "Cancel" }, { "close", "Close" }, { "ok", "Got it" }, { "done", "Done" }, { "retry", "Try again" },
                { "loading", "Loading" }, { "locked", "Locked" }, { "show", "Show" }, { "hide", "Hide" },
                { "copy", "Copy" }, { "selectAll", "Select all" }, { "ctrl", "Ctrl" },
                { "emptyTitle", "Nothing found" }, { "emptyText", "Change the search or the filter." }, { "logEmpty", "No entries yet" }, { "log", "Log" }, { "toEnd", "Jump to end" },
                { "nav", "Main navigation" }, { "press", "Press" }, { "percent", "{0}%" },
                { "stepOpen", "Not started" }, { "stepActive", "In progress" }, { "stepDone", "Done" }, { "stepError", "Error" } } },
            { "el", new Dictionary<string, string> {
                { "cancel", "Ακύρωση" }, { "close", "Κλείσιμο" }, { "ok", "Εντάξει" }, { "done", "Έτοιμο" }, { "retry", "Δοκιμή ξανά" },
                { "loading", "Φόρτωση" }, { "locked", "Κλειδωμένο" }, { "show", "Εμφάνιση" }, { "hide", "Απόκρυψη" },
                { "copy", "Αντιγραφή" }, { "selectAll", "Επιλογή όλων" }, { "ctrl", "Ctrl" },
                { "emptyTitle", "Δεν βρέθηκε τίποτα" }, { "emptyText", "Άλλαξε την αναζήτηση ή το φίλτρο." }, { "logEmpty", "Δεν υπάρχουν ακόμη εγγραφές" }, { "log", "Αρχείο καταγραφής" }, { "toEnd", "Στο τέλος" },
                { "nav", "Κύρια πλοήγηση" }, { "press", "Πάτημα" }, { "percent", "{0}%" },
                { "stepOpen", "Εκκρεμεί" }, { "stepActive", "Σε εξέλιξη" }, { "stepDone", "Ολοκληρώθηκε" }, { "stepError", "Σφάλμα" } } }
        };
        static string language = "de";

        public static event EventHandler Changed;
        public static string Language { get { return language; } }

        // Kürzel wie "de" oder "en-US". Eine unbekannte Sprache zeigt Englisch.
        public static void Use(string code)
        {
            code = (code ?? "").Split('-', '_')[0].ToLowerInvariant();
            if (!all.ContainsKey(code)) code = "en";
            if (code == language) return;
            language = code;
            Refresh();
        }

        public static string Get(string key)
        {
            string text;
            return all[language].TryGetValue(key, out text) || all["en"].TryGetValue(key, out text) ? text : key;
        }

        // Unbekannte Namen sind ein Tippfehler und werden gemeldet
        public static void Set(string key, string text) { Set(language, key, text); }
        public static void Set(string code, string key, string text)
        {
            if (!all["en"].ContainsKey(key)) throw new ArgumentException("Unbekannter Text: " + key + ". Vorhanden: " + string.Join(", ", new List<string>(all["en"].Keys).ToArray()));
            if (!all.ContainsKey(code)) all[code] = new Dictionary<string, string>();
            all[code][key] = text;
            if (code == language) Refresh();
        }

        static void Refresh()
        {
            foreach (Form f in Application.OpenForms) f.Invalidate(true);
            if (Changed != null) Changed(null, EventArgs.Empty);
        }

        internal static string Percent(double part) { return Get("percent").Replace("{0}", Math.Round(part * 100).ToString("0")); }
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
        [DllImport("user32.dll")] internal static extern bool EnableWindow(IntPtr h, bool on);
        [DllImport("user32.dll")] internal static extern bool IsWindowEnabled(IntPtr h);
        [DllImport("user32.dll")] internal static extern bool ShowWindow(IntPtr h, int how);
        [DllImport("user32.dll")] static extern int GetWindowThreadProcessId(IntPtr h, out int process);
        [DllImport("user32.dll")] static extern bool FlashWindowEx(ref FlashInfo info);
        [DllImport("kernel32.dll")] static extern bool QueryUnbiasedInterruptTime(out long time);
        [StructLayout(LayoutKind.Sequential)]
        struct FlashInfo { public int Size; public IntPtr Window; public int Flags, Count, Timeout; }
        [DllImport("user32.dll")] internal static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dst, ref Point pos, ref Size size, IntPtr src, ref Point srcPos, int key, ref Blend blend, int flags);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string app, string ids);
        [DllImport("gdi32.dll")] internal static extern IntPtr CreateCompatibleDC(IntPtr dc);
        [DllImport("gdi32.dll")] internal static extern bool DeleteDC(IntPtr dc);
        [DllImport("gdi32.dll")] internal static extern IntPtr SelectObject(IntPtr dc, IntPtr o);
        [DllImport("gdi32.dll")] internal static extern bool DeleteObject(IntPtr o);
        [DllImport("gdi32.dll")] internal static extern IntPtr CreateDIBSection(IntPtr dc, ref BitmapInfo info, int usage, out IntPtr bits, IntPtr section, int offset);
        [DllImport("gdi32.dll")] internal static extern bool BitBlt(IntPtr dst, int x, int y, int w, int h, IntPtr src, int sx, int sy, int op);
        [DllImport("gdi32.dll")] internal static extern bool GdiFlush();
        [DllImport("gdi32.dll")] internal static extern int SaveDC(IntPtr dc);
        [DllImport("gdi32.dll")] internal static extern bool RestoreDC(IntPtr dc, int state);
        [DllImport("gdi32.dll")] internal static extern int IntersectClipRect(IntPtr dc, int l, int t, int r, int b);
        [DllImport("gdi32.dll")] internal static extern int SetBkMode(IntPtr dc, int mode);
        [DllImport("gdi32.dll")] internal static extern int SetTextColor(IntPtr dc, int color);
        [DllImport("gdi32.dll", CharSet = CharSet.Unicode)] internal static extern bool TextOut(IntPtr dc, int x, int y, string text, int length);
        [DllImport("gdi32.dll", CharSet = CharSet.Unicode)] internal static extern bool GetTextExtentExPoint(IntPtr dc, string text, int length, int width, out int fits, [Out] int[] ends, out Size size);
        [DllImport("user32.dll")] internal static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hh, int flags);
        [DllImport("user32.dll")] internal static extern IntPtr GetDCEx(IntPtr h, IntPtr region, int flags);
        [DllImport("user32.dll")] internal static extern int ReleaseDC(IntPtr h, IntPtr dc);
        [DllImport("user32.dll")] internal static extern bool HideCaret(IntPtr h);
        [DllImport("user32.dll")] internal static extern bool ShowCaret(IntPtr h);
        [DllImport("user32.dll")] internal static extern bool InSendMessage();
        [DllImport("gdi32.dll")] internal static extern bool SetViewportOrgEx(IntPtr dc, int x, int y, IntPtr old);
        [DllImport("msimg32.dll")] internal static extern bool AlphaBlend(IntPtr dst, int x, int y, int w, int h, IntPtr src, int sx, int sy, int sw, int sh, Blend blend);

        [StructLayout(LayoutKind.Sequential)]
        internal struct BitmapInfo { public int Size, Width, Height; public short Planes, Bits; public int Compression, ImageSize, Xppm, Yppm, Used, Important, Colors; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        internal struct Blend { public byte Op, Flags, Alpha, Format; }

        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] static extern short GetKeyState(int key);
        // Geht der Nutzer gerade mit Tab oder den Pfeiltasten durch das Fenster?
        internal static bool Walking() { foreach (int k in new[] { 9, 37, 38, 39, 40 }) if (GetKeyState(k) < 0) return true; return false; }
        [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
        [DllImport("user32.dll")] static extern IntPtr GetTopWindow(IntPtr h);
        [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h, int which);
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int index);
        [DllImport("user32.dll")] static extern int GetWindowRgnBox(IntPtr h, out Box box);
        [DllImport("user32.dll")] static extern bool GetLayeredWindowAttributes(IntPtr h, out int key, out byte alpha, out int flags);
        [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int attr, out int value, int size);
        [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int attr, out Box value, int size);
        [StructLayout(LayoutKind.Sequential)]
        struct Box { public int L, T, R, B; }

        // Sekunden seit dem Start von Windows, ohne die Zeit in Standby und Ruhezustand
        internal static double Awake() { long t; QueryUnbiasedInterruptTime(out t); return t / 1e7; }

        // Liegt gerade ein Fenster dieses Programms vorne?
        internal static bool InFront() { int id; GetWindowThreadProcessId(GetForegroundWindow(), out id); using (var me = Process.GetCurrentProcess()) return id == me.Id; }

        // Eintrag in der Taskleiste blinken lassen, bis das Fenster nach vorne kommt
        internal static void Flash(IntPtr h)
        {
            var info = new FlashInfo { Window = h, Flags = 2 | 12, Count = 3 };
            info.Size = Marshal.SizeOf(info);
            FlashWindowEx(ref info);
        }

        // Runde Ecken und Rahmenfarbe für ein Fenster ohne Titelleiste. Windows 10 kennt beides nicht.
        internal static bool Round(IntPtr h, Color border)
        {
            int round = 2, color = border.R | (border.G << 8) | (border.B << 16);
            DwmSetWindowAttribute(h, 33, ref round, 4);
            return DwmSetWindowAttribute(h, 34, ref color, 4) == 0;
        }

        internal static bool OnShow(IntPtr h) { return IsWindowVisible(h) && !IsIconic(h); }

        static bool Cloaked(IntPtr h) { int on; return DwmGetWindowAttribute(h, 14, out on, 4) == 0 && on != 0; }
        static Rectangle Frame(IntPtr h) { Box b; return DwmGetWindowAttribute(h, 9, out b, 16) == 0 ? Rectangle.FromLTRB(b.L, b.T, b.R, b.B) : Rectangle.Empty; }

        // Ist vom Fenster kein Stück zu sehen? Im Zweifel nein. Durchscheinende Fenster verdecken nichts.
        internal static bool Covered(IntPtr h)
        {
            if (Cloaked(h)) return true;                        // anderer virtueller Desktop
            var frame = Frame(h);
            if (frame.IsEmpty) return false;
            var free = new List<Rectangle>();
            foreach (var screen in Screen.AllScreens) { var part = Rectangle.Intersect(screen.Bounds, frame); if (part.Width > 0 && part.Height > 0) free.Add(part); }
            if (free.Count == 0) return true;
            if (GetForegroundWindow() == h) return false;
            int guard = 0;
            for (var w = GetTopWindow(IntPtr.Zero); w != h && free.Count > 0; w = GetWindow(w, 2))
            {
                if (w == IntPtr.Zero || ++guard > 4000 || free.Count > 64) return false;
                if (!OnShow(w)) continue;
                int style = GetWindowLong(w, -20), key, flags; byte alpha; Box shape;
                if ((style & 0x00200020) != 0) continue;        // klickdurchlässig oder ohne eigene Fläche
                if ((style & 0x00080000) != 0 && (!GetLayeredWindowAttributes(w, out key, out alpha, out flags) || flags != 2 || alpha != 255)) continue;
                if (GetWindowRgnBox(w, out shape) != 0 || Cloaked(w)) continue;
                var top = Frame(w);
                var left = new List<Rectangle>();
                foreach (var f in free)
                {
                    var c = Rectangle.Intersect(f, top);
                    if (c.Width <= 0 || c.Height <= 0) { left.Add(f); continue; }
                    if (c.Top > f.Top) left.Add(Rectangle.FromLTRB(f.Left, f.Top, f.Right, c.Top));
                    if (c.Bottom < f.Bottom) left.Add(Rectangle.FromLTRB(f.Left, c.Bottom, f.Right, f.Bottom));
                    if (c.Left > f.Left) left.Add(Rectangle.FromLTRB(f.Left, c.Top, c.Left, c.Bottom));
                    if (c.Right < f.Right) left.Add(Rectangle.FromLTRB(c.Right, c.Top, f.Right, c.Bottom));
                }
                free = left;
            }
            return free.Count == 0;
        }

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
            // Samt allen Kindern jetzt zeichnen. Von Fenstern außerhalb des Bildschirms holt Windows den neuen Inhalt
            // erst beim Auslesen nach, deshalb zählt das zweite Bild.
            RedrawWindow(f.Handle, IntPtr.Zero, IntPtr.Zero, 0x0001 | 0x0080 | 0x0100);
            GdiFlush();
            using (var b = new Bitmap(f.Width, f.Height))
            {
                for (int i = 0; i < 2; i++)
                {
                    using (var g = Graphics.FromImage(b))
                    {
                        IntPtr dc = g.GetHdc();
                        try { PrintWindow(f.Handle, dc, 2); } finally { g.ReleaseHdc(dc); }
                    }
                    if (i == 0) { DwmFlush(); Thread.Sleep(60); }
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
        public void Print(Control c, int x, int y) { Print(c, x, y, true); }
        internal void Print(Control c, int x, int y, bool children)
        {
            G.Flush();
            int saved = Native.SaveDC(Dc);
            Native.SetViewportOrgEx(Dc, x, y, IntPtr.Zero);
            Native.IntersectClipRect(Dc, 0, 0, c.Width, c.Height);
            Native.SendMessage(c.Handle, 0x0317, Dc, (IntPtr)(4 | 8 | (children ? 16 : 0)));   // WM_PRINT: Inhalt, Hintergrund, Kinder
            Native.RestoreDC(Dc, saved);
        }

        public static Layer Of(Control c) { var l = new Layer(c.Width, c.Height); l.Print(c, 0, 0); return l; }

        public void Dispose() { G.Dispose(); Native.SelectObject(Dc, old); Native.DeleteObject(bitmap); Native.DeleteDC(Dc); }
    }

    // Bewegung ------------------------------------------------------------------

    // Alle Animationen laufen über einen gemeinsamen Takt. Er folgt der Bildfrequenz des Monitors
    // und steht still, wenn sich nichts bewegt oder niemand das Fenster sieht: minimiert, unsichtbar,
    // ganz verdeckt. Übergänge springen dann ans Ziel. In einem Schritt nie einen Dialog öffnen oder sonst
    // auf Eingaben warten: Ereignisse für den Aufrufer gehen über Post.
    public static class Motion
    {
        static bool enabled = Native.SystemAnimations(), quiet;

        // Aus bedeutet reduzierte Bewegung. Laufende Schleifen ruhen dann, der Ladekreis dreht halb so schnell.
        public static bool Enabled { get { return enabled; } set { if (enabled == value) return; enabled = value; Changed(); } }

        // Sparsam: Übergänge springen, Schleifen ruhen, der Ladekreis rückt einmal pro Sekunde weiter.
        // Für die Zeit, in der ein anderes Programm die Leistung braucht.
        public static bool Quiet { get { return quiet; } set { if (quiet == value) return; quiet = value; Changed(); } }

        public static bool Moves { get { return enabled && !quiet; } }
        public static bool Runs(Control c) { return Moves && Look(c) == Sight.Shown; }

        public static bool Unseen;         // nur zum Prüfen: auch unsichtbare und verdeckte Fenster laufen weiter
        public static int Frames;          // nur zum Messen

        class Item
        {
            public Control Owner; public object Key; public int Ms, Delay; public double[] Easing; public Action<double> Step;
            public bool Endless, Half, Always;
            public double Start, Last, Phase;
        }
        enum Sight { Shown, Covered, Hidden }
        enum Pace { Frames, Slow, None }
        static readonly List<Item> items = new List<Item>();
        static readonly Stopwatch clock = Stopwatch.StartNew();
        static readonly AutoResetEvent wake = new AutoResetEvent(false);
        static volatile bool running;
        static volatile int queued;
        static long rest;                  // vor diesem Zeitpunkt kein neues Bild
        static Control pump;
        static System.Windows.Forms.Timer nap;
        static Thread napper;

        // Der Schlüssel ist meist das Control selbst. Sonst steht das Control davor, damit der Takt weiß, ob es zu sehen ist.
        public static void Run(object key, int ms, double[] easing, Action<double> step) { Run(key as Control, key, ms, 0, easing, step, false); }
        public static void Run(Control owner, object key, int ms, double[] easing, Action<double> step) { Run(owner, key, ms, 0, easing, step, false); }
        public static void Run(object key, int ms, int delay, double[] easing, Action<double> step, bool always) { Run(key as Control, key, ms, delay, easing, step, always); }

        // always: läuft auch bei reduzierter Bewegung, zum Beispiel die Haltezeit
        public static void Run(Control owner, object key, int ms, int delay, double[] easing, Action<double> step, bool always)
        {
            Stop(key);
            if (ms <= 0 || !always && !Runs(owner)) { step(1); return; }
            Add(new Item { Owner = owner, Key = key, Ms = ms, Delay = delay, Easing = easing, Step = step, Always = always });
        }

        // Endlos von 0 bis 1, bis Stop aufgerufen wird. Bei reduzierter Bewegung ruht die Schleife.
        public static void Repeat(object key, int ms, Action<double> step) { Repeat(key as Control, key, ms, false, step); }

        // half: läuft bei reduzierter Bewegung halb so schnell weiter, für den Ladekreis
        public static void Repeat(object key, int ms, bool half, Action<double> step) { Repeat(key as Control, key, ms, half, step); }

        public static void Repeat(Control owner, object key, int ms, bool half, Action<double> step)
        {
            Stop(key);
            Add(new Item { Owner = owner, Key = key, Ms = ms, Step = step, Endless = true, Half = half });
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

        static void Changed()
        {
            foreach (var f in Forms()) f.Invalidate(true);
            Check();
        }

        // Fenster dieses Threads
        static List<Form> Forms()
        {
            var open = new Form[Application.OpenForms.Count];
            ((ICollection)Application.OpenForms).CopyTo(open, 0);
            var mine = new List<Form>();
            foreach (var f in open) if (f != null && f.IsHandleCreated && !f.InvokeRequired) mine.Add(f);
            return mine;
        }

        // Ein Fenster ist wieder zu sehen oder verschwunden
        internal static void Check() { sights.Clear(); if (items.Count > 0) Wake(); }

        class Glance { public double At; public bool Covered; }
        static readonly Dictionary<IntPtr, Glance> sights = new Dictionary<IntPtr, Glance>();

        static Sight Look(Control c)
        {
            if (Unseen || c == null) return Sight.Shown;
            var f = c as Form ?? c.FindForm();
            if (f is C3Float) { f = f.Owner; if (f == null) return Sight.Shown; }
            else if (!c.Visible) return Sight.Hidden;
            if (f == null || !f.IsHandleCreated || !Native.OnShow(f.Handle)) return Sight.Hidden;
            // Welche Fenster davor liegen, muss man nachsehen, Windows meldet es nicht. Zweimal pro Sekunde reicht.
            Glance g;
            double ms = clock.Elapsed.TotalMilliseconds;
            if (!sights.TryGetValue(f.Handle, out g) || ms - g.At > 500)
            {
                if (sights.Count > 16) sights.Clear();
                sights[f.Handle] = g = new Glance { At = ms, Covered = Native.Covered(f.Handle) };
            }
            return g.Covered ? Sight.Covered : Sight.Shown;
        }

        // Volle Bildfrequenz, einmal pro Sekunde nachsehen oder gar nichts tun
        static Pace PaceOf(Item i)
        {
            if (!i.Endless) return Pace.Frames;
            var sight = Look(i.Owner);
            if (sight == Sight.Hidden) return i.Owner.FindForm() is C3Window ? Pace.None : Pace.Slow;   // C3Window meldet sich über Check
            if (sight == Sight.Covered) return Pace.Slow;
            if (Moves) return Pace.Frames;
            return !i.Half ? Pace.None : quiet ? Pace.Slow : Pace.Frames;
        }

        static void Add(Item i)
        {
            i.Start = -1;                  // die Zeit läuft erst ab dem ersten gezeigten Bild
            items.Add(i);
            Wake();
        }

        static void Wake()
        {
            bool frames = false, slow = false;
            foreach (var i in items) { var p = PaceOf(i); frames |= p == Pace.Frames; slow |= p == Pace.Slow; }
            Nap(slow);
            if (!frames) return;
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

        // Ruhiger Takt für Schleifen, die gerade nicht laufen, aber weiterlaufen wollen
        static void Nap(bool on)
        {
            if (!on) { if (nap != null && napper == Thread.CurrentThread) nap.Stop(); return; }
            if (nap == null || napper != Thread.CurrentThread)
            {
                napper = Thread.CurrentThread;
                nap = new System.Windows.Forms.Timer { Interval = 1000 };
                nap.Tick += delegate
                {
                    foreach (var i in items.ToArray())
                        if (i.Endless && quiet && PaceOf(i) == Pace.Slow && Look(i.Owner) == Sight.Shown) { i.Phase += .125; i.Step(i.Phase - Math.Floor(i.Phase)); }
                    Wake();
                };
            }
            if (!nap.Enabled) nap.Start();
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

        // Ein Schritt mit Ausnahme läuft nicht weiter, sonst käme sie bei jedem Bild erneut
        static void Take(Item i, double t) { try { i.Step(t); } catch { items.Remove(i); throw; } }

        static void Advance()
        {
            // Nach einem Aussetzer geht es an derselben Stelle weiter, statt zu springen
            double real = clock.Elapsed.TotalMilliseconds;
            now += Math.Min(real - last, 34);
            last = real;
            bool busy = false, slow = false;
            foreach (var i in items.ToArray())
            {
                if (!items.Contains(i)) continue;   // ein anderer Schritt hat sie beendet
                if (i.Owner != null && i.Owner.IsDisposed) { items.Remove(i); continue; }
                if (i.Start < 0) i.Start = i.Last = now;
                if (i.Endless)
                {
                    var pace = PaceOf(i);
                    double passed = now - i.Last;
                    i.Last = now;
                    slow |= pace == Pace.Slow;
                    if (pace != Pace.Frames) continue;
                    i.Phase += passed / i.Ms * (enabled ? 1 : .5);
                    busy = true;
                    Take(i, i.Phase - Math.Floor(i.Phase));
                    continue;
                }
                busy = true;
                double t = (now - i.Start - i.Delay) / i.Ms;
                if (!i.Always && !Runs(i.Owner)) t = 1;   // inzwischen verdeckt oder sparsam
                if (t < 0) continue;
                if (t >= 1) items.Remove(i);
                Take(i, Ease(t, i.Easing));
            }
            if (!busy) { running = false; Nap(slow); }
            // Sofort zeichnen, damit jedes Bild den Stand dieses Takts zeigt
            foreach (var f in Forms()) if (f.Visible) Native.RedrawWindow(f.Handle, IntPtr.Zero, IntPtr.Zero, 0x0100 | 0x0080);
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
            { "cloud-off", "M4.5 12.5h7a3 3 0 0 0 .7-5.9A4.5 4.5 0 0 0 4 6.2a3.2 3.2 0 0 0 .5 6.3Z|m2 2 12 12" },
            { "play", "M5 3 12.5 8 5 13Z" },
            { "stop", "rect 3.5 3.5 9 9 1.5" },
            { "pause", "M5.5 3.5v9M10.5 3.5v9" },
            { "lock", "rect 3 7 10 6.5 1.5|M5.5 7V5a2.5 2.5 0 0 1 5 0v2" },
            { "key", "circle 5 11 2.75|m7 9 6-6M10.5 5.5l2 2" },
            { "user", "circle 8 5.25 2.75|M2.75 13.5a5.25 5.25 0 0 1 10.5 0" },
            { "eye", "M1.5 8C3 5 5.3 3.5 8 3.5s5 1.5 6.5 4.5c-1.5 3-3.8 4.5-6.5 4.5S3 11 1.5 8Z|circle 8 8 2" },
            { "eye-off", "M1.5 8C3 5 5.3 3.5 8 3.5s5 1.5 6.5 4.5c-1.5 3-3.8 4.5-6.5 4.5S3 11 1.5 8Z|m2.5 2.5 11 11" },
            { "bell", "M4 7a4 4 0 0 1 8 0c0 3 1 4 1.5 4.5h-11C3 11 4 10 4 7Z|M6.5 14h3" },
            { "upload", "M8 10.5v-8M4.5 6 8 2.5 11.5 6M3 13.5h10" },
            { "globe", "circle 8 8 6|M2 8h12M8 2c2 1.7 3 3.7 3 6s-1 4.3-3 6M8 2c-2 1.7-3 3.7-3 6s1 4.3 3 6" },
            { "external", "M9.5 2.5h4v4M13.5 2.5 7.5 8.5M6.5 3.5h-2A1.5 1.5 0 0 0 3 5v6.5A1.5 1.5 0 0 0 4.5 13H11a1.5 1.5 0 0 0 1.5-1.5v-2" },
            { "record", "circle 8 8 6|dot 8 8 2.5" },
            { "camera", "M2 5.5A1.5 1.5 0 0 1 3.5 4h1.75L6.5 2.5h3L10.75 4h1.75A1.5 1.5 0 0 1 14 5.5V11a1.5 1.5 0 0 1-1.5 1.5h-9A1.5 1.5 0 0 1 2 11Z|circle 8 8 2.25" },
            { "clock", "circle 8 8 6|M8 4.5V8l2.5 1.5" },
            { "power", "M8 2v5.5M4.5 4.2a5.25 5.25 0 1 0 7 0" },
            { "log", "rect 3 2 10 12 1.5|M5.5 5.5h5M5.5 8h5M5.5 10.5h3" },
            { "mouse", "rect 4 2 8 12 4|M8 4.75v2" },
            { "keyboard", "rect 1.5 4 13 8.5 1.5|M4.25 6.75h.01M6.75 6.75h.01M9.25 6.75h.01M11.75 6.75h.01M5.5 9.75h5" }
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
        readonly object opening = new object();

        public C3Window()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            AutoScaleMode = AutoScaleMode.None;   // die Maße sind schon skaliert
            SizeGripStyle = SizeGripStyle.Hide;
            BackColor = Theme.Canvas; ForeColor = Theme.Text; Font = Theme.Body;
            StartPosition = FormStartPosition.CenterScreen;
            if (Motion.Moves) Opacity = 0;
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

        // Liegt ein Dialog im Fenster, gelten Schließen-Knopf, Alt+F4 und Taskleiste ihm, wie bei ShowDialog.
        // Close aus dem Programm schließt das Fenster wie immer.
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0112 && ((long)m.WParam & 0xFFF0) == 0xF060)
            {
                var top = C3Dialog.Upper(this);
                if (top != null) { top.Dismiss(); return; }
            }
            base.WndProc(ref m);
        }

        // Wieder sichtbar oder minimiert: Schleifen laufen weiter oder ruhen
        protected override void OnActivated(EventArgs e) { base.OnActivated(e); Motion.Check(); }
        protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); Motion.Check(); }
        protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); Motion.Check(); }

        // Weich einblenden
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (Opacity < 1) Motion.Run(this, opening, Theme.Slow, Theme.EaseEnter, t => { if (!IsDisposed) Opacity = t; });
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
        string tone = "text";
        bool wrap, center, end;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Tone { get { return tone; } set { if (tone == value) return; tone = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Wrap { get { return wrap; } set { if (wrap == value) return; wrap = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Center { get { return center; } set { if (center == value) return; center = value; Invalidate(); } }
        // Rechtsbündig
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool End { get { return end; } set { if (end == value) return; end = value; Invalidate(); } }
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
            if (!Motion.Runs(oldPage) || oldPage.Width < 1 || oldPage.Height < 1 || !oldPage.IsHandleCreated)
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
        public string Title { get { return title; } set { if (title == value) return; title = value; Head(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Sub { get { return sub; } set { if (sub == value) return; sub = value; Head(); } }
        void Head() { Invalidate(new Rectangle(0, 0, Width, Theme.S(48)), true); }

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
        public void Set(int index, string value) { if (stats[index][1] == value) return; stats[index][1] = value; Invalidate(); }
        // Beschriftung, Wert, Zusatz und Ton zugleich ändern
        public void Set(int index, string label, string value, string meta, string tone)
        {
            var now = new[] { label, value, meta, tone };
            bool same = true;
            for (int i = 0; i < 4; i++) same &= stats[index][i] == now[i];
            if (same) return;
            stats[index] = now; Invalidate();
        }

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
                Motion.Run(this, swap, Theme.Slow + Theme.Stagger * Math.Max(0, rows.Count - 1), Theme.Linear, t =>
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
            else if (loading) Motion.Repeat(this, shimmer, Theme.Loop, false, t => { phase = t; Invalidate(); });
        }
        protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); if (loading) Animate(); }
        protected override void Dispose(bool disposing) { if (disposing) { Motion.Stop(shimmer); Motion.Stop(swap); } base.Dispose(disposing); }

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
            if (!Motion.Moves) return;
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
        // Gesperrt und eingeschaltet: gedämpfte Akzentfläche, damit der Zustand lesbar bleibt
        protected static Color LockedFill(double on) { return Motion.Lerp(Theme.Disabled, Theme.Accent, .35 * on); }
        protected static Color LockedMark(double on) { return Motion.Lerp(Theme.TextDisabled, Theme.TextSecondary, on); }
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
        protected virtual string DefaultName { get { return null; } }   // Bezeichnung, solange keine gesetzt ist
        protected override AccessibleObject CreateAccessibilityInstance() { return new Access(this); }
        class Access : ControlAccessibleObject
        {
            readonly C3Interactive c;
            public Access(C3Interactive owner) : base(owner) { c = owner; }
            public override AccessibleStates State { get { return base.State | c.ExtraState; } }
            public override string Value { get { return c.ExtraValue ?? base.Value; } }
            public override string Name { get { return string.IsNullOrEmpty(c.AccessibleName) ? c.DefaultName ?? base.Name : base.Name; } set { base.Name = value; } }
            public override string DefaultAction { get { return Texts.Get("press"); } }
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
        bool dropdown; string tone = "";
        // Pfeil rechts, der Button öffnet ein Menü
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Dropdown { get { return dropdown; } set { if (dropdown == value) return; dropdown = value; Invalidate(); } }
        // Farbe des Symbols, sonst wie der Text
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Tone { get { return tone; } set { if (tone == value) return; tone = value; Invalidate(); } }

        public C3Button() { AccessibleRole = AccessibleRole.PushButton; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public C3Kind Kind { get { return kind; } set { if (kind == value) return; Motion.Stop(this); kind = value; current = target = Wanted; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Icon { get { return icon; } set { value = value ?? ""; if (icon == value) return; icon = value; Invalidate(); } }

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
                Motion.Run(this, dropKey, Theme.Normal, Theme.Standard, t => { angle = Motion.Mix(from, to, t); Invalidate(); });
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
            if (busy && Visible) Motion.Repeat(this, spinKey, Theme.Spin, true, t => { spin = t; Invalidate(); });
            else Motion.Stop(spinKey);
        }
        protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); Animate(); }
        protected override void Dispose(bool disposing) { if (disposing) { Motion.Stop(spinKey); Motion.Stop(pressKey); Motion.Stop(dropKey); } base.Dispose(disposing); }
        protected override void OnCreateControl() { base.OnCreateControl(); locked = !Enabled; current = target = Wanted; }
        protected override void Trigger(EventArgs e) { if (!busy) base.Trigger(e); }

        protected override void StateChanged()
        {
            double from = press, to = Armed && !busy ? 1 : 0;
            if (Math.Abs(from - to) > .001) Motion.Run(this, pressKey, Theme.Instant, Theme.Standard, t => { press = Motion.Mix(from, to, t); Invalidate(); });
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
            if (press > 0 && Motion.Moves) f.Inflate((float)(-f.Width * (1 - Theme.Press) / 2 * press), (float)(-f.Height * (1 - Theme.Press) / 2 * press));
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
        void Press(double to) { double from = press; Motion.Run(this, pressKey, Theme.Instant, Theme.Standard, t => { press = Motion.Mix(from, to, t); Invalidate(); }); }
        protected override void Trigger(EventArgs e) { if (done) { done = false; return; } base.Trigger(e); }
        protected override void Dispose(bool disposing) { if (disposing) Motion.Stop(pressKey); base.Dispose(disposing); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            var f = Face;
            if (Motion.Moves) f.Inflate((float)(-f.Width * (1 - Theme.Press) / 2 * press), (float)(-f.Height * (1 - Theme.Press) / 2 * press));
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
        string doneText, retryText;
        // Ohne eigene Angabe aus Texts
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DoneText { get { return doneText ?? Texts.Get("done"); } set { doneText = value; } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string RetryText { get { return retryText ?? Texts.Get("retry"); } set { retryText = value; } }
        public bool Primary;
        string state = "", shown;           // "", running, done, error
        double morph, value, target, heat, swap = 1;
        Color face;
        readonly object valueKey = new object(), heatKey = new object(), swapKey = new object(), faceKey = new object();
        System.Windows.Forms.Timer back, finish;

        public C3ProgressButton() { AccessibleRole = AccessibleRole.PushButton; }
        public string State { get { return state; } }
        protected override string ExtraValue { get { return state == "running" ? Texts.Percent(target) : null; } }

        Color Base { get { return state == "error" ? Theme.DangerSolid : Primary ? Theme.Accent : Theme.Over(Theme.Control, Theme.Over(Theme.Panel, Theme.Canvas)); } }
        protected override void OnCreateControl() { base.OnCreateControl(); face = Base; shown = Text; }

        void Halt() { foreach (var x in new[] { back, finish }) if (x != null) x.Dispose(); back = finish = null; }
        protected override void OnTextChanged(EventArgs e) { if (state == "") shown = Text; base.OnTextChanged(e); }
        public void Start() { Halt(); value = target = 0; Go("running", ""); }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double Progress
        {
            get { return target; }
            set
            {
                double next = Math.Max(0, Math.Min(1, value));
                if (state != "running" || next == target) return;
                target = next;
                double from = this.value;
                Motion.Run(this, valueKey, Theme.Slow, Theme.Standard, t => { this.value = Motion.Mix(from, target, t); Invalidate(); });
            }
        }
        public void Finish()
        {
            Progress = 1;
            Halt();
            finish = Motion.Later(Motion.Moves ? Theme.Slow : 1, delegate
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
            Motion.Run(this, faceKey, Theme.Normal, Theme.Standard, t => { face = Motion.Lerp(a, b, t); Invalidate(); });
            shown = label;
            Motion.Run(this, swapKey, Theme.Normal, Theme.EaseEnter, t => { swap = t; Invalidate(); });
        }

        protected override void Trigger(EventArgs e) { if (state != "running") base.Trigger(e); }
        protected override void StateChanged()
        {
            double from = heat, to = state == "running" ? 0 : Armed ? -1 : Hovered ? 1 : 0;
            Motion.Run(this, heatKey, Theme.Fast, Theme.Standard, t => { heat = Motion.Mix(from, to, t); Invalidate(); });
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) { foreach (var k in new[] { valueKey, heatKey, swapKey, faceKey }) Motion.Stop(k); Halt(); }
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
            string text = state == "running" ? Texts.Percent(value) : shown;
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
                    Motion.Run(this, squashKey, Theme.Glide, Theme.Linear, t => { squash = Math.Sin(Math.PI * Math.Pow(t, .7)); Invalidate(); });
                    double from = tint;
                    Motion.Run(this, tintKey, Theme.Slow, Theme.Standard, t => { tint = Motion.Mix(from, a, t); Invalidate(); });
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
            if (from != to) Motion.Run(this, pressKey, Theme.Normal, Theme.Liquid, t => { press = Motion.Mix(from, to, t); Invalidate(); });
            Invalidate();
        }
        protected override void Dispose(bool disposing) { if (disposing) { Motion.Stop(squashKey); Motion.Stop(pressKey); Motion.Stop(tintKey); } base.Dispose(disposing); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            var f = Face;
            Draw.Fill(g, f, f.Height, Enabled ? Motion.Lerp(Theme.Track, Theme.Accent, tint) : LockedFill(tint));
            Draw.Stroke(g, f, f.Height, Motion.Fade(Theme.Line, 1 - tint), Theme.S(1));
            float gap = Theme.S(3), d = f.Height - 2 * gap, travel = f.Width - 2 * gap - d, wide = Theme.S(3) * (float)press;
            float x0 = f.X + gap + travel * left - wide * (float)tint, x1 = f.X + gap + d + travel * right + wide * (float)(1 - tint);
            float h = d * (float)(1 - (1 - Theme.Squash) * squash * (Motion.Moves ? 1 : 0));
            Draw.Fill(g, new RectangleF(x0, f.Y + f.Height / 2 - h / 2, Math.Max(d * .6f, x1 - x0), h), d,
                Enabled ? Motion.Lerp(Theme.TextSecondary, Theme.OnAccent, tint) : LockedMark(tint));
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
            if (from != to) Motion.Run(this, heatKey, Theme.Fast, Theme.Standard, t => { heat = Motion.Mix(from, to, t); Invalidate(); });
            Invalidate();
        }
        protected override void Dispose(bool disposing) { if (disposing) Motion.Stop(heatKey); base.Dispose(disposing); }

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
            Draw.Fill(g, b, Corner, Enabled ? Motion.Lerp(Theme.Field, full, amount) : LockedFill(amount));
            Draw.Stroke(g, b, Corner, !Enabled ? Motion.Lerp(Theme.BorderSubtle, LockedFill(1), amount) : Motion.Lerp(Motion.Lerp(Theme.BorderControl, Theme.TextMuted, heat), full, amount), Theme.S(1));
            Mark(g, b, Enabled ? Theme.OnAccent : LockedMark(amount));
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
        class Item { public string Text, Icon, Count = "", Tip = ""; public bool Off; public double Heat; }
        readonly List<Item> items = new List<Item>();
        int selected, hover = -1;
        float top, bottom;
        string offIcon = "";
        // Symbol rechts an gesperrten Einträgen, zum Beispiel "lock". Das eigene Symbol bleibt links stehen.
        public string OffIcon { get { return offIcon; } set { offIcon = value ?? ""; Invalidate(); } }
        public event EventHandler SelectedChanged;

        public C3Nav() { AccessibleRole = AccessibleRole.PageTabList; }
        protected override string DefaultName { get { return Texts.Get("nav"); } }

        static int ItemH { get { return Theme.ControlMd; } }
        static int Step { get { return ItemH + Theme.S(2); } }
        public int Selected { get { return selected; } }
        public int FitHeight { get { return items.Count * Step - Theme.S(2); } }
        public void Add(string text, string icon) { items.Add(new Item { Text = text, Icon = icon }); if (items.Count == 1) { top = 0; bottom = ItemH; } Invalidate(); }
        public void SetCount(int index, string count) { if (items[index].Count == count) return; items[index].Count = count; Invalidate(); }
        public void SetText(int index, string text) { if (items[index].Text == text) return; items[index].Text = text; Invalidate(); }
        // Gesperrte Einträge überspringen Maus und Tastatur, Select im Programm erreicht sie weiterhin
        public void SetEnabled(int index, bool enabled)
        {
            var item = items[index];
            if (item.Off == !enabled) return;
            item.Off = !enabled; Warm(index, enabled && index == hover ? 1 : 0); Invalidate();
        }
        public bool IsEnabled(int index) { return !items[index].Off; }
        // Tooltip eines Eintrags, zum Beispiel der Grund der Sperre. Ein leerer Text schaltet ihn ab.
        public void SetTip(int index, string text)
        {
            text = text ?? "";
            if (items[index].Tip == text) return;
            items[index].Tip = text;
            if (index == hover) ShowTip();
        }
        void ShowTip() { C3Tip.Point(this, hover < 0 ? "" : items[hover].Tip, hover < 0 ? Rectangle.Empty : new Rectangle(Ring, Ring + hover * Step, Width - 2 * Ring, ItemH)); }
        // Leeren, um andere Einträge einzusetzen. Danach ist wieder der erste gewählt.
        public void Clear() { SetHover(-1); foreach (var i in items) Motion.Stop(i); Motion.Stop(this); items.Clear(); selected = 0; top = bottom = 0; Invalidate(); }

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
            Cursor = h < 0 || items[h].Off ? Cursors.Default : Cursors.Hand;
            SetHover(h);
        }
        protected override void OnMouseLeave(EventArgs e) { SetHover(-1); base.OnMouseLeave(e); }

        void SetHover(int index)
        {
            if (index == hover) return;
            bool tip = hover >= 0 && items[hover].Tip != "" || index >= 0 && items[index].Tip != "";
            Warm(hover, 0); if (index >= 0 && !items[index].Off) Warm(index, 1);
            hover = index;
            if (tip) ShowTip();
        }

        void Warm(int index, double to)
        {
            if (index < 0) return;
            var item = items[index];
            double from = item.Heat;
            Motion.Run(this, item, Theme.Fast, Theme.Standard, t => { item.Heat = Motion.Mix(from, to, t); Invalidate(); });
        }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); int h = Hit(e.Location); if (e.Button == MouseButtons.Left && h >= 0 && !items[h].Off) Select(h); }
        protected override void OnEnabledChanged(EventArgs e) { SetHover(-1); base.OnEnabledChanged(e); }
        void Walk(int by) { for (int i = selected + by; i >= 0 && i < items.Count; i += by) if (!items[i].Off) { Select(i); return; } }
        protected override bool IsInputKey(Keys k) { return k == Keys.Up || k == Keys.Down || base.IsInputKey(k); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Up) Walk(-1);
            if (e.KeyCode == Keys.Down) Walk(1);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            float w = Width - 2 * Ring;
            Draw.Marker(g, new RectangleF(Ring, Ring + top, w, bottom - top), Theme.RadiusItem, Enabled ? Theme.Active : Theme.Track);
            for (int i = 0; i < items.Count; i++)
            {
                if (i * Step > e.ClipRectangle.Bottom || Ring + i * Step + ItemH < e.ClipRectangle.Top) continue;
                var r = new Rectangle(Ring, Ring + i * Step, (int)w, ItemH);
                var item = items[i];
                bool dim = !Enabled || item.Off;
                // Anteil der Markierung über diesem Eintrag, so wechselt die Farbe mit der gleitenden Fläche
                double on = Math.Max(0, Math.Min(bottom, i * Step + ItemH) - Math.Max(top, i * Step)) / ItemH;
                Draw.Fill(g, r, Theme.RadiusItem, Motion.Fade(Theme.Line, dim ? 0 : item.Heat * (1 - on)));
                Icons.Paint(g, item.Icon, r.X + Theme.S(12), r.Y + (ItemH - Theme.S(16)) / 2, dim ? Theme.TextDisabled : Motion.Lerp(Theme.TextMuted, Theme.AccentText, on));
                Draw.Middle(g, item.Text, Theme.Body, new Rectangle(r.X + Theme.S(40), r.Y, r.Width - Theme.S(40), r.Height),
                    dim ? Theme.TextDisabled : Motion.Lerp(Theme.TextSecondary, Theme.Text, Math.Max(on, item.Heat)), TextFormatFlags.Left);
                if (item.Off && offIcon != "" && item.Count == "") Icons.Paint(g, offIcon, r.Right - Theme.S(12 + 12), r.Y + (ItemH - Theme.S(12)) / 2f, Theme.TextMuted, 12, 0);
                if (item.Count == "") continue;
                int h = Theme.S(18), cw = Math.Max(Theme.S(20), Draw.Measure(item.Count, Theme.Caption) + Theme.S(12));
                var c = new Rectangle(r.Right - Theme.S(12) - cw, r.Y + (ItemH - h) / 2, cw, h);
                Draw.Fill(g, c, c.Height, Theme.Line);
                Draw.Middle(g, item.Count, Theme.Caption, c, dim ? Theme.TextDisabled : Theme.TextSecondary, TextFormatFlags.HorizontalCenter, Theme.Body);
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
        readonly List<bool> off = new List<bool>();
        int selected, hover = -1;
        float x0 = -1, x1;
        public C3TabStyle Style = C3TabStyle.Track;
        public event EventHandler SelectedChanged;

        public C3Tabs() { AccessibleRole = AccessibleRole.PageTabList; }
        int Inset { get { return Style == C3TabStyle.Line ? 0 : Theme.S(3); } }
        int Pad { get { return Theme.S(Style == C3TabStyle.Segment ? 12 : 16); } }
        public int Selected { get { return selected; } }
        public void Add(string text) { items.Add(text); keys.Add(new object()); heat.Add(0); off.Add(false); x0 = -1; Invalidate(); }
        public void SetText(int index, string text) { if (items[index] == text) return; Motion.Stop(this); items[index] = text; x0 = -1; Invalidate(); }
        // Gesperrte Tabs überspringen Maus und Tastatur, Select im Programm erreicht sie weiterhin
        public void SetEnabled(int index, bool enabled)
        {
            if (off[index] == !enabled) return;
            off[index] = !enabled; Warm(index, enabled && index == hover ? 1 : 0); Invalidate();
        }
        public bool IsEnabled(int index) { return !off[index]; }
        // Leeren, um andere Tabs einzusetzen. Danach ist wieder der erste gewählt.
        public void Clear() { foreach (var k in keys) Motion.Stop(k); Motion.Stop(this); items.Clear(); keys.Clear(); heat.Clear(); off.Clear(); selected = 0; hover = -1; x0 = -1; Invalidate(); }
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
            Motion.Run(this, keys[i], Theme.Fast, Theme.Standard, t => { heat[i] = Motion.Mix(from, to, t); Invalidate(); });
        }
        void SetHover(int i) { if (i == hover) return; Warm(hover, 0); if (i >= 0 && !off[i]) Warm(i, 1); hover = i; }
        protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); int h = Hit(e.Location); Cursor = h < 0 || off[h] ? Cursors.Default : Cursors.Hand; SetHover(h); }
        protected override void OnMouseLeave(EventArgs e) { SetHover(-1); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); int h = Hit(e.Location); if (e.Button == MouseButtons.Left && h >= 0 && !off[h]) Select(h); }
        protected override void OnEnabledChanged(EventArgs e) { SetHover(-1); base.OnEnabledChanged(e); }
        void Walk(int by) { int n = items.Count; for (int k = 1; k < n; k++) { int i = (selected + by * k + n * k) % n; if (!off[i]) { Select(i); return; } } }
        protected override bool IsInputKey(Keys k) { return k == Keys.Left || k == Keys.Right || base.IsInputKey(k); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Left) Walk(-1);
            if (e.KeyCode == Keys.Right) Walk(1);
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
                Draw.Fill(g, new RectangleF(x0, f.Bottom - Theme.S(2), x1 - x0, Theme.S(2)), 0, Enabled ? Theme.Accent : Theme.TextDisabled);
            }
            else
            {
                Draw.Fill(g, f, f.Height, Enabled ? Theme.Field : Theme.Disabled);
                Draw.Marker(g, new RectangleF(x0, f.Y + Inset, x1 - x0, f.Height - 2 * Inset), f.Height, Style == C3TabStyle.Track && Enabled ? Theme.Active : Theme.Track);
            }
            for (int i = 0; i < items.Count; i++)
            {
                var r = Tab(i);
                double on = Math.Max(0, Math.Min(x1, r.Right) - Math.Max(x0, r.X)) / r.Width;
                var ink = Motion.Lerp(Theme.TextSecondary, Theme.Text, heat[i]);
                Draw.Middle(g, items[i], Theme.Label, Rectangle.Round(r), !Enabled || off[i] ? Theme.TextDisabled : Motion.Lerp(ink, Style == C3TabStyle.Line ? Theme.AccentText : Theme.Text, Math.Min(1, on)), TextFormatFlags.HorizontalCenter);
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
            if (v == value && !glide && shown == to) return;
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
        protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); if (!Focused) return; Set(value + Math.Sign(e.Delta) * Step, true); var h = e as HandledMouseEventArgs; if (h != null) h.Handled = true; }
        protected override bool IsInputKey(Keys k) { return k >= Keys.PageUp && k <= Keys.Down || base.IsInputKey(k); }   // Bild, Ende, Pos1, Pfeile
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
            if (from != to) Motion.Run(this, heatKey, Theme.Fast, Theme.Standard, t => { heat = Motion.Mix(from, to, t); Invalidate(); });
        }
        protected override void Dispose(bool disposing) { if (disposing) Motion.Stop(heatKey); base.Dispose(disposing); }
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
                Motion.Run(this, p, Theme.Slow, Theme.Standard, t => { p.Open = Motion.Mix(from, to, t); Invalidate(); });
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
            public bool Secret;
            int own;

            public override string Text { get { own++; try { return base.Text; } finally { own--; } } set { base.Text = value; } }

            protected override void WndProc(ref Message m)
            {
                // Verdeckte Werte gehen auch aufgedeckt an kein anderes Programm: WM_GETTEXT, WM_GETTEXTLENGTH, EM_GETLINE
                if (Secret && own == 0 && (m.Msg == 0x000D || m.Msg == 0x000E || m.Msg == 0x00C4) && Native.InSendMessage()) { m.Result = IntPtr.Zero; return; }
                base.WndProc(ref m);
                // WM_PAINT am Bildschirm, WM_PRINTCLIENT beim Überblenden der Seiten
                if (m.Msg != 0x000F && m.Msg != 0x0318 || TextLength > 0 || Placeholder == "") return;
                using (var g = m.Msg == 0x000F ? Graphics.FromHwnd(Handle) : Graphics.FromHdc(m.WParam))
                    TextRenderer.DrawText(g, Placeholder, Font, new Point(0, 0), Theme.TextMuted, BackColor, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }

            // Bild auf und ab braucht nur ein mehrzeiliges Feld, sonst scrollt damit der Bereich dahinter
            protected override bool IsInputKey(Keys k)
            {
                if (!Multiline && (k == Keys.PageUp || k == Keys.PageDown)) return false;
                return base.IsInputKey(k);
            }

            protected override AccessibleObject CreateAccessibilityInstance() { return new Access(this); }
            // Bildschirmleser erfahren die Bezeichnung und dass hier ein Kennwort steht, aber nie den Wert. Windows Forms
            // behält das Objekt, deshalb zählt Secret beim Lesen und nicht beim Anlegen.
            class Access : ControlAccessibleObject
            {
                readonly Input box;
                public Access(Input owner) : base(owner) { box = owner; }
                public override AccessibleRole Role { get { return AccessibleRole.Text; } }
                public override AccessibleStates State { get { return box.Secret ? base.State | AccessibleStates.Protected : base.State; } }
                public override string Value { get { return box.Secret ? "" : base.Value; } set { if (!box.Secret) base.Value = value; } }
            }
        }

        const char Bullet = '\u25CF';
        readonly Input box = new Input();
        C3Button eye;
        bool error, hover, pill, shown;
        string icon = "";
        Color border = Theme.BorderControl, target = Theme.BorderControl;
        public TextBox Box { get { return box; } }
        // Runde Form für die Suche
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Pill { get { return pill; } set { if (pill == value) return; pill = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Placeholder { get { return box.Placeholder; } set { value = value ?? ""; if (box.Placeholder == value) return; box.Placeholder = value; box.Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Icon { get { return icon; } set { value = value ?? ""; if (icon == value) return; icon = value; PerformLayout(); Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Error { get { return error; } set { if (error == value) return; error = value; StateChanged(); } }
        // Ohne Rahmen, der Text bleibt markierbar und kopierbar
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ReadOnly { get { return box.ReadOnly; } set { if (box.ReadOnly == value) return; box.ReadOnly = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Multiline { get { return box.Multiline; } set { if (box.Multiline == value) return; box.Multiline = value; box.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None; box.AcceptsReturn = value; PerformLayout(); } }

        // Verdeckt für Keys und Passwörter. Rechts ein Auge zum Zeigen, beim Sperren ist der Wert wieder verdeckt.
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Secret
        {
            get { return box.Secret; }
            set
            {
                if (box.Secret == value) return;
                box.Secret = value;
                if (value)
                {
                    eye = new C3Button { Kind = C3Kind.Ghost, Icon = "eye" };
                    eye.Click += delegate { Reveal = !shown; };
                    Controls.Add(eye);
                    Texts.Changed += Renamed;
                }
                else { Texts.Changed -= Renamed; eye.Dispose(); eye = null; }
                shown = !value;
                box.PasswordChar = value ? Bullet : '\0';
                Reveal = false;
                PerformLayout();
            }
        }

        // Wert gerade sichtbar
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Reveal
        {
            get { return shown && Secret; }
            set
            {
                if (!Secret) return;
                C3Tip.Set(eye, Texts.Get(value ? "hide" : "show"));
                if (shown == value) return;
                shown = value;
                box.PasswordChar = value ? '\0' : Bullet;
                eye.Icon = value ? "eye-off" : "eye";
            }
        }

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
            box.TextChanged += delegate { if (box.TextLength < 2) box.Invalidate(); Native.Tidy(box); if (!Enabled) Invalidate(); };
            box.MouseEnter += delegate { hover = true; StateChanged(); };
            box.MouseLeave += delegate { hover = false; StateChanged(); };
            box.HandleCreated += delegate { Native.DarkScrollbars(box); Native.Tidy(box); };
            Controls.Add(box);
        }
        void Renamed(object s, EventArgs e) { if (eye != null) C3Tip.Set(eye, Texts.Get(shown ? "hide" : "show")); }
        protected override void Dispose(bool disposing) { if (disposing) Texts.Changed -= Renamed; base.Dispose(disposing); }

        // Deaktiviert zeichnet Windows den Text in eigenen Farben, deshalb übernimmt das dann der Rahmen
        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            box.Visible = Enabled; Cursor = Enabled ? Cursors.IBeam : Cursors.Default;
            if (eye != null) { if (!Enabled) Reveal = false; eye.Visible = Enabled; }
            StateChanged();
        }
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; StateChanged(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; StateChanged(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); box.Focus(); }
        protected virtual int RightInset { get { return Theme.S(eye != null ? 36 : 12); } }
        protected virtual int LeftInset { get { return Theme.S(icon == "" ? 12 : 34); } }
        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            int w = Width - LeftInset - RightInset;
            if (box.Multiline) { box.SetBounds(LeftInset, Theme.S(8), w + Theme.S(6), Height - Theme.S(16)); Native.Tidy(box); }
            else box.SetBounds(LeftInset, Draw.TopFor(box.Font, Height), w, box.Height);
            if (eye != null) { int d = Theme.S(24); eye.Place(Width - Theme.S(4) - d, (Height - d) / 2, d, d); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            var r = new RectangleF(0, 0, Width, Height);
            float radius = pill ? Height : Theme.RadiusItem;
            Draw.Fill(g, r, radius, Enabled ? Theme.Field : Theme.Disabled);
            if (!box.ReadOnly) Draw.Stroke(g, r, radius, border, Theme.S(box.Focused ? 2 : 1));
            if (icon != "") Icons.Paint(g, icon, Theme.S(11), (Height - Theme.S(16)) / 2, box.Focused ? Theme.AccentText : Theme.TextMuted);
            if (Enabled) return;
            string text = box.TextLength == 0 ? Placeholder : Secret ? new string(Bullet, Math.Min(12, box.TextLength)) : box.Text;
            Draw.Middle(g, text, Theme.Body, new Rectangle(LeftInset, 0, Width - LeftInset, Height), Theme.TextDisabled, TextFormatFlags.Left);
        }
    }

    // Zahlenfeld mit Plus und Minus. Pfeiltasten und Mausrad ändern den Wert, gehaltene Tasten laufen weiter.
    // Rechnet mit decimal und hält Grenzen ein wie NumericUpDown.
    public class C3Number : C3Field
    {
        decimal minimum = 0, maximum = 100, step = 1, value;
        int decimals, hot = -1, wheel; double heat;
        bool counted;      // Decimals ist gesetzt und folgt nicht mehr der Schrittweite
        string unit = "";
        readonly object heatKey = new object();
        System.Windows.Forms.Timer repeat;
        public event EventHandler ValueChanged;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal Minimum { get { return minimum; } set { if (minimum == value) return; minimum = value; if (maximum < value) maximum = value; Limit(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal Maximum { get { return maximum; } set { if (maximum == value) return; maximum = value; if (minimum > value) minimum = value; Limit(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal Step { get { return step; } set { if (value <= 0) throw new ArgumentOutOfRangeException("value", "Step muss größer als 0 sein."); step = value; if (!counted) Places(Digits(value)); } }
        // Nachkommastellen, die gezeigt und angenommen werden. Ohne eigenen Wert so viele, wie Step hat.
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Decimals { get { return decimals; } set { counted = true; Places(Math.Max(0, Math.Min(10, value))); } }
        void Places(int n) { if (decimals == n) return; decimals = n; Box.Text = Show(value); }
        static int Digits(decimal v) { int n = 0; while (n < 10 && Math.Round(v, n) != v) n++; return n; }
        // Einheit rechts im Feld, zum Beispiel ms
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Unit { get { return unit; } set { value = value ?? ""; if (unit == value) return; unit = value; PerformLayout(); Invalidate(); } }

        public C3Number()
        {
            Box.TextAlign = HorizontalAlignment.Left;
            Box.Text = "0";
            Box.KeyPress += (s, e) =>
            {
                if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar) || e.KeyChar == '-' && Minimum < 0) return;
                // Komma und Punkt gelten beide, geschrieben wird das Zeichen der eingestellten Region
                string sep = Point;
                if ((e.KeyChar == ',' || e.KeyChar == '.') && decimals > 0 && (Box.Text.IndexOf(sep) < 0 || Box.SelectedText.IndexOf(sep) >= 0)) { e.KeyChar = sep[0]; return; }
                e.Handled = true;
            };
            Box.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Up) { Bump(Step); e.SuppressKeyPress = true; }
                if (e.KeyCode == Keys.Down) { Bump(-Step); e.SuppressKeyPress = true; }
                if (e.KeyCode == Keys.Enter) { Commit(); e.SuppressKeyPress = true; }
            };
            Box.MouseWheel += (s, e) => Turn(e);
            Box.LostFocus += delegate { Halt(); Commit(); };
        }

        static string Point { get { return CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator; } }
        string Show(decimal v) { return v.ToString("F" + decimals, CultureInfo.CurrentCulture); }

        // Getippter oder eingefügter Text als Zahl. Von Komma und Punkt trennt das letzte die Nachkommastellen,
        // im ganzzahligen Feld gelten genau drei Ziffern dahinter als Tausendergruppe.
        bool Parse(string text, out decimal v)
        {
            text = text.Trim().Replace(" ", "").Replace("\u00A0", "").Replace("\u202F", "").Replace("'", "");
            string sep = Point;
            if (sep != "," && sep != ".") text = text.Replace(sep, ".");   // zum Beispiel / in der Region Iran
            int dot = text.LastIndexOf('.'), comma = text.LastIndexOf(','), last = Math.Max(dot, comma);
            if (last >= 0)
            {
                string head = text.Substring(0, last).Replace(".", "").Replace(",", ""), tail = text.Substring(last + 1);
                bool group = text.IndexOf(text[last]) != last || Math.Min(dot, comma) < 0 && decimals == 0 && tail.Length == 3 && head.Trim('-', '0') != "";
                text = group ? head + tail : head + "." + tail;
            }
            if (!decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out v)) return false;
            v = Math.Round(v, decimals, MidpointRounding.AwayFromZero);
            return true;
        }
        decimal Clamp(decimal v) { return Math.Max(minimum, Math.Min(maximum, v)); }
        void Limit() { Take(Clamp(value)); }

        // Was gerade im Feld steht. Unvollständiges zählt nicht.
        decimal Typed { get { decimal v; return Box.Text != Show(value) && Parse(Box.Text, out v) ? Clamp(v) : value; } }
        void Commit() { Take(Typed); }
        protected override bool ProcessDialogKey(Keys k) { if (k == Keys.Enter) Commit(); return base.ProcessDialogKey(k); }   // vor der Hauptaktion eines Dialogs
        // Zählt vom getippten Wert aus weiter, nicht vom zuletzt übernommenen
        void Bump(decimal by) { if (!ReadOnly && Enabled) Take(Clamp(Typed + by)); }

        void Take(decimal v)
        {
            bool changed = v != value;
            value = v;
            string text = Show(v);
            if (Box.Text != text) { Box.Text = text; Box.SelectionStart = Box.TextLength; }
            if (!changed) return;
            Invalidate();
            if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
        }

        // Beim Lesen zählt schon, was gerade getippt ist. Werte außerhalb der Grenzen landen an der Grenze.
        // Denselben Wert erneut zu setzen lässt eine laufende Eingabe stehen.
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal Value { get { return Typed; } set { value = Clamp(value); if (value != this.value || !Box.Focused) Take(value); } }

        // Das Rad ändert den Wert nur im gewählten Feld. Sonst verstellt man beim Scrollen im Vorbeigehen Werte.
        void Turn(MouseEventArgs e)
        {
            if (!Box.Focused) return;
            wheel += e.Delta;
            int notches = wheel / 120;
            wheel -= notches * 120;
            if (notches != 0) Bump(notches * Step);
            var h = e as HandledMouseEventArgs; if (h != null) h.Handled = true;
        }
        protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); Turn(e); }

        // In schmalen Feldern rücken Plus und Minus zusammen, damit vier Ziffern Platz haben
        int UnitW { get { return unit == "" ? 0 : Draw.Measure(unit, Theme.Caption) + Theme.S(4); } }
        bool Tight { get { return Width - UnitW < Theme.S(104); } }
        int Key { get { return Theme.S(Tight ? 20 : 24); } }
        protected override int LeftInset { get { return Theme.S(Tight ? 8 : 12); } }
        protected override int RightInset { get { return 2 * Key + Theme.S(Tight ? 5 : 12) + UnitW; } }
        Rectangle Part(int i) { int s = Key; return new Rectangle(Width - Theme.S(4) - (2 - i) * s, (Height - Theme.S(24)) / 2, s, Theme.S(24)); }
        int Hit(Point p) { return Part(0).Contains(p) ? 0 : Part(1).Contains(p) ? 1 : -1; }
        void SetHot(int i)
        {
            if (i == hot) return;
            hot = i; heat = 0;
            if (i >= 0) Motion.Run(this, heatKey, Theme.Fast, Theme.Standard, t => { heat = t; Invalidate(); });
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
            repeat.Tick += delegate { if (repeat == null) return; repeat.Interval = 50; Bump(h == 0 ? -Step : Step); };
            repeat.Start();
        }
        void Halt() { if (repeat != null) { repeat.Dispose(); repeat = null; } }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); Halt(); }
        protected override void OnMouseCaptureChanged(EventArgs e) { base.OnMouseCaptureChanged(e); if (!Capture) Halt(); }
        protected override void OnEnabledChanged(EventArgs e) { Halt(); base.OnEnabledChanged(e); }
        protected override void Dispose(bool disposing) { if (disposing) { Halt(); Motion.Stop(heatKey); } base.Dispose(disposing); }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (unit != "") Draw.Middle(e.Graphics, unit, Theme.Caption, new Rectangle(0, 0, Part(0).X - Theme.S(4), Height), Enabled ? Theme.TextMuted : Theme.TextDisabled, TextFormatFlags.Right, Theme.Body);
            for (int i = 0; i < 2; i++)
            {
                var r = Part(i);
                bool end = i == 0 ? value <= Minimum : value >= Maximum;
                if (i == hot && !end && !ReadOnly && Enabled) Draw.Fill(e.Graphics, r, Theme.RadiusCheck, Motion.Fade(Theme.Line, heat));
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
            text = text ?? ""; newTone = newTone ?? "";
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
            Lift = Motion.Moves ? from : 0; alpha = Motion.Moves ? 0 : 1;
            var unused = Handle;
            Push();
            Show();
            Push();
            Motion.Run(this, show, ms, Theme.Linear, t =>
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
            Motion.Run(this, show, Theme.Fast, Theme.Exit, t =>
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
        // Am Programmende räumt Windows auf. Dann kommt der Aufruf aus dem Finalizer-Thread, und dort darf nichts mehr animieren.
        protected override void Dispose(bool disposing) { if (disposing) { Motion.Stop(show); if (image != null) { image.Dispose(); image = null; } } base.Dispose(disposing); }
    }

    // Menü für Dropdowns, Aktionen und Rechtsklick. Tastatur: Pfeile, Enter, Escape.
    // Höchstens 480 px hoch, darüber scrollt es. Passt es weder unter noch über den Auslöser, nimmt es die größere Seite.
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
            var screen = Screen.FromRectangle(near).WorkingArea;
            int full = y + pad, tall = Math.Min(full, Theme.S(480)), top = near.Bottom + Theme.S(4);
            int below = screen.Bottom - top, above = near.Top - Theme.S(4) - screen.Top;
            bool up = tall > below && above >= tall;
            if (tall > below && tall > above)
            {
                up = above > below;
                tall = Math.Min(tall, Math.Max(Theme.RowCompact * 3, Math.Max(above, below) - Theme.S(8)));
            }
            if (tall < full && minimum == 0) w += Theme.S(8);      // Platz für den Balken
            window = new Window(this, host, new Size(w, tall), full, icons);
            int x = right ? near.Right - w : near.Left;
            if (up) top = near.Top - Theme.S(4) - tall;
            x = Math.Max(screen.Left, Math.Min(x, screen.Right - w));
            var button = trigger as C3Button; if (button != null) button.Dropped = true;
            var select = trigger as C3Select; if (select != null) select.Dropped = true;
            CloseOpen(); current = this;
            Application.AddMessageFilter(this);
            host.Deactivate += Gone; host.Move += Gone; host.Resize += Gone;
            host.VisibleChanged += Gone; host.FormClosed += Gone; host.Disposed += Gone;   // ein nie aktives Fenster meldet kein Deactivate
            window.OpenAt(new Point(x, top), up ? Theme.Shift : -Theme.Shift);
        }

        void Gone(object s, EventArgs e) { Close(); }
        public void Close()
        {
            if (window == null) return;
            if (current == this) current = null;
            Application.RemoveMessageFilter(this);
            host.Deactivate -= Gone; host.Move -= Gone; host.Resize -= Gone;
            host.VisibleChanged -= Gone; host.FormClosed -= Gone; host.Disposed -= Gone;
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
                    case Keys.PageDown: window.Turn(1); return true;
                    case Keys.PageUp: window.Turn(-1); return true;
                    case Keys.Enter: case Keys.Space: if (window.Hot != null) Pick(window.Hot); return true;
                    case Keys.Escape: Close(); return true;
                    case Keys.Tab: Close(); return false;
                }
                return true;
            }
            if (m.Msg == 0x0101 || m.Msg == 0x0102) return true;
            bool press = m.Msg == 0x0201 || m.Msg == 0x0204 || m.Msg == 0x0207 || m.Msg == 0x00A1 || m.Msg == 0x00A4;
            if (m.Msg == 0x020A)
            {
                if (window.Roll((short)((long)m.WParam >> 16))) return true;
                Close(); return false;
            }
            if (!press || m.HWnd == window.Handle) return false;
            bool own = trigger != null && trigger.IsHandleCreated && m.HWnd == trigger.Handle;
            Close();
            return own;   // Ein Klick auf den Auslöser schließt nur
        }

        class Window : C3Float
        {
            readonly C3Menu menu; readonly bool icons;
            readonly C3Bar bar;
            bool rolled;                                    // Rad oder Balken: der Eintrag unter dem Zeiger wird markiert
            Point mouse = new Point(-1, -1);
            public Entry Hot;
            public Window(C3Menu menu, Form owner, Size size, int full, bool icons) : base(owner)
            {
                this.menu = menu; this.icons = icons; Body = size; AccessibleRole = AccessibleRole.MenuPopup;
                bar = new C3Bar(this, Moved) { Full = full, View = size.Height, Track = new Rectangle(0, Theme.S(4), size.Width, size.Height - Theme.S(8)), Repaint = Redraw };
            }
            public void OpenAt(Point p, int from)
            {
                At = p;
                foreach (var e in menu.entries) if (e.Chosen) { Hot = e; e.Heat = 1; bar.Jump(e.Y + (e.H - bar.View) / 2.0); }
                FadeIn(from, Theme.Slow, Theme.Liquid);
            }
            public void Away() { FadeOut(0); }

            public void Step(int by)
            {
                int n = menu.entries.Count, i = Hot == null ? (by > 0 ? -1 : n) : menu.entries.IndexOf(Hot);
                for (int k = 0; k < n; k++) { i = (i + by + n) % n; if (!menu.entries[i].Rule) { Heat(menu.entries[i]); Reveal(); return; } }
            }
            public void Jump(bool last)
            {
                int n = menu.entries.Count;
                for (int k = 0; k < n; k++) { var e = menu.entries[last ? n - 1 - k : k]; if (!e.Rule) { Heat(e); Reveal(); return; } }
            }
            // Eine Seite weiter, nur wenn es etwas zu scrollen gibt
            public void Turn(int by)
            {
                if (bar.Max <= 0) return;
                int from = Hot != null ? Hot.Y : (int)bar.Goal, to = from + by * (bar.View - Theme.RowCompact - Theme.S(8));
                Entry best = null;
                foreach (var e in menu.entries) if (!e.Rule && (best == null || Math.Abs(e.Y - to) < Math.Abs(best.Y - to))) best = e;
                if (best != null) { Heat(best); Reveal(); }
            }
            public bool Roll(int delta)
            {
                if (bar.Max <= 0) return false;
                rolled = true;
                bar.Wheel(new MouseEventArgs(MouseButtons.None, 0, 0, 0, delta));
                return true;
            }
            // Markierten Eintrag samt Rand in den Ausschnitt holen
            void Reveal()
            {
                if (Hot == null || bar.Max <= 0) return;
                rolled = false;
                int top = Hot.Y - Theme.S(4), bottom = Hot.Y + Hot.H + Theme.S(4);
                if (top < bar.Goal) bar.Glide(top); else if (bottom > bar.Goal + bar.View) bar.Glide(bottom - bar.View);
            }
            void Moved()
            {
                if (!IsHandleCreated) return;               // vor dem Öffnen
                if (rolled && !bar.Dragging) { var h = Hit(mouse); if (h != null) Heat(h); }
                Redraw();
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
                if (p.X < 0 || p.X >= Body.Width || p.Y < 0 || p.Y >= Body.Height || bar.Hit(p)) return null;
                p.Y += (int)Math.Round(bar.At);
                foreach (var e in menu.entries) if (!e.Rule && p.Y >= e.Y && p.Y < e.Y + e.H) return e;
                return null;
            }
            MouseEventArgs Inside(MouseEventArgs e) { var p = Local(e.Location); return new MouseEventArgs(e.Button, e.Clicks, p.X, p.Y, e.Delta); }
            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                if (e.Location == mouse) return;            // Windows meldet auch einen ruhenden Zeiger, die Tasten gehen vor
                mouse = e.Location;
                if (bar.Move(Inside(e))) return;
                var h = Hit(e.Location); Cursor = h == null ? Cursors.Default : Cursors.Hand; Heat(h);
            }
            protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); mouse = new Point(-1, -1); bar.Leave(); Heat(null); }
            protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (bar.Down(Inside(e))) rolled = true; }
            protected override void OnMouseUp(MouseEventArgs e)
            {
                base.OnMouseUp(e);
                if (bar.Dragging) { bar.Up(); return; }
                var h = Hit(e.Location); if (h != null && !Leaving) menu.Pick(h);
            }
            protected override void Dispose(bool disposing) { if (disposing) bar.Stop(); base.Dispose(disposing); }

            protected override void PaintBody(Graphics g, Rectangle r)
            {
                int pad = Theme.S(4), at = (int)Math.Round(bar.At), wide = r.Width - 2 * pad - (bar.Max > 0 ? Theme.S(8) : 0);
                foreach (var e in menu.entries)
                {
                    int y = r.Y + e.Y - at;
                    if (y + e.H <= r.Y || y >= r.Bottom) continue;
                    if (e.Rule) { Draw.Rule(g, r.X + pad, y + e.H / 2, wide); continue; }
                    var row = new Rectangle(r.X + pad, y, wide, e.H);
                    Draw.Fill(g, row, Theme.RadiusItem, Motion.Fade(Theme.Line, e.Heat));
                    var ink = e.Danger ? Theme.Danger : e.Chosen ? Theme.AccentText : Theme.Text;
                    int x = row.X + Theme.S(12), iy = y + (e.H - Theme.S(16)) / 2;
                    if (icons) { Icons.Paint(g, e.Icon, x, iy, e.Danger ? Theme.Danger : Motion.Lerp(Theme.TextMuted, Theme.TextSecondary, e.Heat)); x += Theme.S(24); }
                    Draw.Middle(g, e.Text, Theme.Body, new Rectangle(x, y, row.Width, e.H), ink, TextFormatFlags.Left);
                    Draw.Middle(g, e.Keys, Theme.Caption, new Rectangle(row.X, y, row.Width - Theme.S(12), e.H), Theme.TextMuted, TextFormatFlags.Right, Theme.Body);
                    if (e.Chosen) Icons.Paint(g, "check", row.Right - Theme.S(12 + 16), iy, Theme.AccentText);
                }
                g.TranslateTransform(r.X, r.Y);
                bar.Paint(g);
                g.TranslateTransform(-r.X, -r.Y);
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

        public void Add(string text) { items.Add(text); if (items.Count == 1) Invalidate(); }
        public void SetText(int index, string text) { if (items[index] == text) return; items[index] = text; Invalidate(); }
        public void Clear() { menu.Close(); items.Clear(); selected = 0; Invalidate(); }
        public int Count { get { return items.Count; } }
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
                Motion.Run(this, dropKey, Theme.Normal, Theme.Standard, t => { angle = Motion.Mix(from, to, t); Invalidate(); });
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
        protected override void Dispose(bool disposing) { if (disposing) { Motion.Stop(dropKey); menu.Close(); } base.Dispose(disposing); }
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

    // Tooltip. Erscheint nach 400 ms über dem Element, lange Texte brechen um.
    public static class C3Tip
    {
        class Bubble : C3Float
        {
            readonly string text;
            readonly bool wrap;
            readonly Form host;
            public Bubble(Form owner, string text, Rectangle near) : base(owner)
            {
                host = owner; host.Move += Gone; host.Deactivate += Gone;
                this.text = text; Radius = Theme.RadiusCheck;
                int most = Theme.S(320), w = Draw.Measure(text, Theme.Caption);
                wrap = w > most || text.IndexOf('\n') >= 0;
                if (wrap) w = most;
                Body = new Size(w + Theme.S(wrap ? 24 : 16), wrap ? Draw.WrapHeight(text, Theme.Caption, w) + Theme.S(16) : Theme.S(24));
                var screen = Screen.FromRectangle(near).WorkingArea;
                int y = near.Y - Theme.S(6) - Body.Height;
                if (y < screen.Top) y = near.Bottom + Theme.S(6);
                At = new Point(Math.Max(screen.Left, Math.Min(near.X + (near.Width - Body.Width) / 2, screen.Right - Body.Width)), y);
                FadeIn(Theme.S(2), Theme.Fast, Theme.Standard);
            }
            public void Away() { FadeOut(0); }
            // Bewegt sich das Fenster oder verliert es den Fokus, bliebe der Tooltip an der alten Stelle stehen
            void Gone(object s, EventArgs e) { Away(); }
            protected override void Dispose(bool disposing) { if (disposing) { host.Move -= Gone; host.Deactivate -= Gone; } base.Dispose(disposing); }
            protected override void PaintBody(Graphics g, Rectangle r)
            {
                Draw.Stroke(g, r, Radius, Theme.BorderStrong, Theme.S(1));
                if (wrap) Draw.Wrap(g, text, Theme.Caption, new Rectangle(r.X + Theme.S(12), r.Y + Theme.S(8), r.Width - Theme.S(24), r.Height - Theme.S(8)), Theme.Text, TextFormatFlags.Left);
                else Draw.Middle(g, text, Theme.Caption, r, Theme.Text, TextFormatFlags.HorizontalCenter);
            }
            protected override void WndProc(ref Message m) { if (m.Msg == 0x0084) { m.Result = (IntPtr)(-1); return; } base.WndProc(ref m); }
        }

        class Hint
        {
            public string Text;
            public Rectangle Part;         // Teil des Bausteins, leer für den ganzen
            readonly Control c;
            System.Windows.Forms.Timer wait; Bubble open;
            public Hint(Control owner)
            {
                c = owner;
                var parts = new List<Control> { c };
                if (c is C3Field) parts.Add(((C3Field)c).Box);
                foreach (var p in parts)
                {
                    p.MouseEnter += delegate { Show(); };
                    p.MouseLeave += delegate { Hide(); };
                    p.GotFocus += delegate { if (Native.Walking()) Show(); };   // nur mit Tab oder Pfeiltaste, nicht wenn ein Fenster beim Öffnen den Fokus setzt
                    p.LostFocus += delegate { Hide(); };
                    p.KeyDown += delegate { Hide(); };
                    p.MouseDown += delegate { Hide(); };
                }
                c.VisibleChanged += delegate { Hide(); };
                c.Disposed += delegate { Hide(); };
            }
            public void Hide() { if (wait != null) { wait.Dispose(); wait = null; } if (open != null) { open.Away(); open = null; } }
            public void Show()
            {
                Hide();
                if (Text == "") return;
                wait = Motion.Later(400, delegate
                {
                    wait = null;
                    if (Text == "" || c.IsDisposed || !c.Visible || c.FindForm() != Form.ActiveForm) return;
                    var i = c as C3Interactive;
                    open = new Bubble(c.FindForm(), Text, !Part.IsEmpty ? c.RectangleToScreen(Part) : i != null ? i.ScreenFace : c.RectangleToScreen(c.ClientRectangle));
                });
            }
        }
        static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Control, Hint> hints = new System.Runtime.CompilerServices.ConditionalWeakTable<Control, Hint>();

        // Für Bausteine mit mehreren Einträgen: Tooltip des Eintrags unter dem Zeiger
        internal static void Point(Control c, string text, Rectangle part)
        {
            Hint h;
            if (!hints.TryGetValue(c, out h)) { if (text == "") return; hints.Add(c, h = new Hint(c)); }
            h.Text = text; h.Part = part;
            h.Show();
        }

        // Erneut aufrufen ändert den Text, ein leerer Text schaltet den Tooltip ab
        public static void Set(Control c, string text)
        {
            text = text ?? "";
            Hint h;
            if (!hints.TryGetValue(c, out h))
            {
                if (text == "") return;
                hints.Add(c, h = new Hint(c));
            }
            else if (h.Text == text) return;
            // Ohne eigene Beschriftung ist der Tooltip auch der Name für Bildschirmleser, sonst eine Ergänzung
            if (c is C3Interactive && c.Text == "" && (string.IsNullOrEmpty(c.AccessibleName) || c.AccessibleName == h.Text)) c.AccessibleName = text;
            else c.AccessibleDescription = text;
            h.Text = text;
            h.Hide();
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
            if (host.InvokeRequired) throw new InvalidOperationException("C3Toast.Show gehört in den UI-Thread. Aus anderen Threads mit BeginInvoke aufrufen.");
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
                    Motion.Run(t, t.slide, Theme.Glide, Theme.Liquid, k => { t.offset = (int)Math.Round(Motion.Mix(from, to, k)); t.Locate(); t.Push(); });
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
            if (disposing)
            {
                open.Remove(this); Motion.Stop(slide);
                if (timer != null) timer.Dispose();
                host.Move -= Follow; host.Resize -= Follow;
            }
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

    // Antwort eines Dialogs mit Ablaufzeit
    public enum C3Answer { Canceled, Confirmed, Elapsed }

    // Dialog im Fenster. Abdunklung und Dialog blenden ein, der Dialog rückt dabei hoch.
    // Ersetzt MessageBox über Ask und Tell, beide warten auf die Antwort. Kann das Fenster den Dialog nicht zeigen,
    // weil es fehlt, unsichtbar, minimiert, gesperrt oder zu klein ist, bekommt er ein eigenes in der Mitte des Bildschirms.
    public class C3Dialog : C3Page
    {
        C3Scroll pane;
        readonly C3Window host;
        readonly Surface body;
        Control before;
        Stage stage;               // eigenes Fenster, sonst liegt der Dialog im Hauptfenster
        C3Button main;             // Hauptaktion, Enter in einem Feld löst sie aus
        int actions;
        bool apart;                // Message hat schon mit dem Platz am Bildschirm gerechnet
        Layer scene, dark, image;
        Veil veil;
        double shade, amount;
        bool closing;
        readonly object shadeKey = new object();
        public bool Result;
        public bool KeepOpen;      // bei ungespeicherten Eingaben schließen Escape und ein Klick daneben nicht
        public bool Outside = true;// ein Klick daneben schließt. Bei Rückfragen nie, die beantwortet man über ihre Buttons.
        public Control Start;      // bekommt beim Öffnen den Fokus, sonst das erste Feld oder die sichere Antwort
        public bool Above;         // immer im eigenen Fenster über allen anderen, ohne einem fremden Programm den Fokus zu nehmen
        public event EventHandler Closed;
        public Control Body { get { return body; } }

        class Surface : C3Page
        {
            public string Title = "", Sub = "";
            public bool Framed;    // den Rahmen zeichnet Windows
            public bool Alone;     // füllt ein eigenes Fenster, die Ecken rundet Windows
            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                Draw.Smooth(g);
                var r = new RectangleF(0, 0, Width, Height);
                if (Alone) g.Clear(Theme.Popover); else Draw.Fill(g, r, Theme.RadiusDialog, Theme.Popover);
                if (Alone) { if (!Framed) using (var pen = new Pen(Theme.BorderDefault)) g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1); }
                else if (Theme.Lights) Draw.Rim(g, r, Theme.RadiusDialog); else Draw.Stroke(g, r, Theme.RadiusDialog, Theme.BorderDefault, Theme.S(1));
                Draw.Middle(g, Title, Theme.Heading, new Rectangle(Theme.Pad, Theme.S(16), Width - 2 * Theme.Pad - Theme.S(32), Theme.S(24)), Theme.Text, TextFormatFlags.Left);
                Draw.Middle(g, Sub, Theme.Caption, new Rectangle(Theme.Pad, Theme.S(40), Width - 2 * Theme.Pad, Theme.S(16)), Theme.TextMuted, TextFormatFlags.Left);
            }
            // Am Kopf lässt sich das eigene Fenster verschieben
            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (Alone && m.Msg == 0x0084 && PointToClient(MousePosition).Y < Theme.S(48)) m.Result = (IntPtr)(-1);
            }
        }

        // Eigenes Fenster für einen Dialog. Das Hauptfenster ist so lange gesperrt, wie bei ShowDialog.
        class Stage : C3Window
        {
            static readonly List<Stage> open = new List<Stage>();
            readonly C3Dialog dialog;
            readonly bool passive;         // nimmt beim Erscheinen niemandem den Fokus
            readonly bool front;           // über allen anderen. Als Stil beim Anlegen, denn Form.TopMost holt das Fenster beim Zeigen nach vorne.
            Stage under;                   // eigenes Fenster eines Dialogs, über dem dieser hier steht
            bool locked, done;

            public Stage(C3Dialog d)
            {
                dialog = d;
                under = open.FindLast(x => !x.InvokeRequired);
                bool away = d.host != null && Usual(d.host) && d.host.WindowState == FormWindowState.Minimized;
                passive = Motion.Unseen || (d.Above || away) && !Native.InFront();
                Text = d.body.Title;
                FormBorderStyle = FormBorderStyle.None; MaximizeBox = false; StartPosition = FormStartPosition.Manual;
                front = d.Above || under != null && under.front;
                if (under != null) Owner = under; else if (!front && Ready(d.host)) Owner = d.host;
                ShowInTaskbar = Owner == null;
                if (d.host != null && !d.host.IsDisposed) Icon = d.host.Icon;
                ClientSize = d.body.Size;
                var room = Room(d.host);
                // Beim Prüfen bleibt es außerhalb des Bildschirms
                Location = Motion.Unseen ? new Point(-30000, -30000) : new Point(room.X + (room.Width - Width) / 2, room.Y + (room.Height - Height) / 2);
                if (under != null) { Location = new Point(under.Left + Theme.S(24), under.Top + Theme.S(24)); Native.EnableWindow(under.Handle, false); }
                open.Add(this);
                if (d.host == null) return;
                Lock();
                d.host.VisibleChanged += Follow; d.host.SizeChanged += Follow; d.host.HandleCreated += Follow;
            }
            protected override bool ShowWithoutActivation { get { return passive; } }
            protected override CreateParams CreateParams { get { var p = base.CreateParams; p.ClassStyle |= 0x20000; if (front) p.ExStyle |= 8; return p; } }   // Schatten unter Windows 10
            protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); dialog.body.Framed = Native.Round(Handle, Theme.BorderDefault); }
            protected override void OnShown(EventArgs e) { base.OnShown(e); if (passive && !front && !Motion.Unseen) Native.Flash(Handle); }
            // Die sichere Antwort bekommt den Fokus erst mit dem Fenster, sonst holte SetFocus es nach vorne
            protected override void OnActivated(EventArgs e) { base.OnActivated(e); if (!dialog.body.ContainsFocus && !dialog.IsDisposed) dialog.First().Focus(); }

            void Lock()
            {
                var h = dialog.host;
                if (locked || h.IsDisposed || !h.IsHandleCreated || !Native.IsWindowEnabled(h.Handle)) return;
                locked = true; Native.EnableWindow(h.Handle, false);
            }
            // Das Hauptfenster erscheint oder verschwindet, während der Dialog wartet: davor bleiben, aber nicht mitgehen
            void Follow(object s, EventArgs e)
            {
                if (done || dialog.host.IsDisposed) return;
                Lock();
                if (front || under != null || !IsHandleCreated) return;
                BeginInvoke((Action)delegate
                {
                    if (done || IsDisposed || dialog.host.IsDisposed) return;
                    var want = Ready(dialog.host) ? dialog.host : null;
                    if (Owner != want) Owner = want;
                    Native.ShowWindow(Handle, 8);
                });
            }
            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg == 0x0084 && m.Result == (IntPtr)1) m.Result = (IntPtr)2;   // Fläche gilt als Titelleiste
            }
            protected override bool ProcessDialogKey(Keys k)
            {
                if (k == Keys.Escape && !dialog.ContainsFocus) { Close(); return true; }
                return base.ProcessDialogKey(k);
            }
            // Alt+F4 und die Taskleiste wirken wie Escape. Endet das Programm oder Windows, geht das Fenster mit.
            protected override void OnFormClosing(FormClosingEventArgs e)
            {
                base.OnFormClosing(e);
                if (done || e.CloseReason != CloseReason.UserClosing && e.CloseReason != CloseReason.None) return;
                e.Cancel = true;
                if (!dialog.KeepOpen) dialog.CloseDialog(false);
            }

            // Vor dem Verschwinden: Sperre lösen oder an das Fenster weitergeben, das noch darüber steht
            public void Release()
            {
                if (done) return;
                done = true;
                open.Remove(this);
                var h = dialog.host;
                if (h != null) { h.VisibleChanged -= Follow; h.SizeChanged -= Follow; h.HandleCreated -= Follow; }
                var next = open.Find(x => x.under == this);
                if (next != null)
                {
                    next.under = under;
                    next.Owner = under != null ? (Form)under : !next.front && Ready(h) ? h : null;   // sonst ginge es mit
                    if (locked && next.dialog.host == h) { next.locked = true; locked = false; }
                }
                else if (under != null && !under.IsDisposed) Native.EnableWindow(under.Handle, true);
                if (locked && !h.IsDisposed && h.IsHandleCreated) Native.EnableWindow(h.Handle, true);
            }
        }

        static bool Usual(Form f) { return f != null && !f.IsDisposed && f.Visible; }
        // Kann das Fenster gerade etwas zeigen?
        static bool Ready(Form f) { return Usual(f) && f.WindowState != FormWindowState.Minimized; }
        // Fläche des Bildschirms, auf dem das Hauptfenster liegt oder zuletzt lag
        static Rectangle Room(Form f)
        {
            if (f == null || f.IsDisposed) return Screen.PrimaryScreen.WorkingArea;
            return Screen.FromRectangle(f.WindowState == FormWindowState.Minimized ? f.RestoreBounds : f.Bounds).WorkingArea;
        }
        static bool Fits(Form f, int w, int h)
        {
            return Ready(f) && (!f.IsHandleCreated || Native.IsWindowEnabled(f.Handle)) && f.ClientSize.Width >= w && f.ClientSize.Height >= h;
        }
        // Weitere offene Dialoge im selben Fenster
        List<C3Dialog> Others()
        {
            var all = new List<C3Dialog>();
            if (host != null && Parent == host) foreach (Control c in host.Controls) { var d = c as C3Dialog; if (d != null && d != this && !d.closing) all.Add(d); }
            return all;
        }
        // Oberster offener Dialog, der im Fenster selbst liegt
        internal static C3Dialog Upper(Control window)
        {
            foreach (Control c in window.Controls) { var d = c as C3Dialog; if (d != null && !d.closing) return d; }
            return null;
        }
        internal void Dismiss() { if (!KeepOpen) CloseDialog(false); }

        // Der Fokus bleibt im obersten Dialog, auch wenn das Programm dessen Inhalt kurz sperrt.
        // Sonst wanderte er auf das Fenster dahinter und Escape ginge ins Leere.
        protected override void OnLeave(EventArgs e) { base.OnLeave(e); Hold(); }
        // Nur die Fläche hat den Fokus, etwa nach einem zweiten Dialog: weiter an ein Control mit sichtbarem Rahmen
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); if (body.Enabled) Hold(); }
        void Hold()
        {
            if (closing || stage != null || host == null || !IsHandleCreated) return;
            BeginInvoke((Action)delegate
            {
                if (closing || IsDisposed || stage != null || host.IsDisposed || Upper(host) != this || !host.ContainsFocus) return;
                if (body.Enabled ? body.ContainsFocus : ContainsFocus) return;
                if (body.Enabled) First().Focus(); else Focus();
            });
        }
        bool Over(C3Dialog lower) { return host.Controls.GetChildIndex(this) < host.Controls.GetChildIndex(lower); }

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
            before = host == null ? null : Deep(host);
            SetStyle(ControlStyles.Selectable, true); TabStop = false;   // hält den Fokus, solange der Inhalt gesperrt ist
            body = new Surface { Title = title, Sub = sub ?? "", AccessibleRole = AccessibleRole.Dialog, AccessibleName = title };
            int top = body.Sub == "" ? 48 : 64;
            body.Size = new Size(Theme.S(width), Theme.S(top + content + 64));
            body.EnabledChanged += delegate { Hold(); };
            ContentTop = top;
            var x = new C3Button { Kind = C3Kind.Ghost, Icon = "close", AccessibleName = Texts.Get("close") };
            x.Place(body.Width - Theme.S(12 + 28), Theme.S(14), Theme.S(28), Theme.S(28));
            x.Click += delegate { CloseDialog(false); };
            body.Controls.Add(x);
            close = x;
        }
        readonly C3Button close;
        public readonly int ContentTop;   // hier beginnt der Inhalt
        static Control Deep(ContainerControl c) { Control a = c.ActiveControl; while (a is ContainerControl && ((ContainerControl)a).ActiveControl != null) a = ((ContainerControl)a).ActiveControl; return a; }

        // Buttons im Fuß, von rechts nach links. Die Hauptaktion kommt zuerst. Eine dritte Aktion steht als Ghost-Button links.
        int right = Theme.Pad;
        public void AddAction(C3Button b)
        {
            int h = Theme.ControlMd, w = Math.Max(Theme.S(88), b.FitWidth(h));
            if (++actions > 3) throw new InvalidOperationException("Ein Dialog hat höchstens drei Buttons.");
            if (actions == 1) main = b;
            if (actions == 3 && b.Kind == C3Kind.Secondary) b.Kind = C3Kind.Ghost;
            b.Place(actions == 3 ? Theme.Pad : body.Width - right - w, body.Height - Theme.Pad - h, w, h);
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
            if (host != null && !host.IsDisposed && host.InvokeRequired) throw new InvalidOperationException("Dialoge gehören in den UI-Thread. Aus anderen Threads mit BeginInvoke aufrufen.");
            C3Menu.CloseOpen();
            if (Above || apart || !Fits(host, body.Width, body.Height)) { Detach(); return; }
            Bounds = host.ClientRectangle; Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            C3Toast.MakeRoom(host);
            Center(); Scene();
            veil = new Veil(this) { Bounds = ClientRectangle };
            Controls.Add(veil);
            host.Controls.Add(this); BringToFront();
            Update();
            Controls.Add(body); veil.BringToFront();
            if (MayFocus) First().Focus(); else host.Activated += Arrive;
            Snap();
            if (Others().Count > 0) host.Dim(1);
            Shade(1);
            Motion.Run(this, Theme.Slow, Theme.EaseEnter, t => { amount = t; veil.Invalidate(); if (t >= 1) veil.Visible = false; });
        }

        // Focus kann das Fenster nach vorne holen. Liegt ein anderes Programm vorne, wartet der Fokus, bis der Nutzer kommt.
        static bool MayFocus { get { return Motion.Unseen || Native.InFront(); } }
        void Arrive(object s, EventArgs e)
        {
            host.Activated -= Arrive;
            if (!closing && !IsDisposed && !body.ContainsFocus && !Others().Exists(d => d.Over(this))) First().Focus();
        }

        // Fokus beim Öffnen: das erste Feld, sonst die sichere Antwort
        Control First()
        {
            if (Start != null && !Start.IsDisposed && Start.CanFocus) return Start;
            foreach (Control c in body.Controls) if (c is C3Field) return c.Controls[0];
            Control first = null;
            foreach (Control c in body.Controls) { var b = c as C3Button; if (b != null && b != close && b.Kind == C3Kind.Secondary) first = b; }
            if (first == null) foreach (Control c in body.Controls) if (c is C3Button && c != close) first = c;
            return first ?? close;
        }

        // In ein eigenes Fenster, beim Öffnen oder wenn das Hauptfenster währenddessen verschwindet
        void Detach()
        {
            Motion.Stop(this); Motion.Stop(shadeKey);
            if (Parent == host && host != null && !host.IsDisposed) { if (Others().Count == 0) host.Dim(0); host.Controls.Remove(this); }
            if (veil != null) { veil.Dispose(); veil = null; }
            foreach (var l in new[] { scene, dark, image }) if (l != null) l.Dispose();
            scene = dark = image = null;
            body.Alone = true;
            stage = new Stage(this);
            Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Bounds = stage.ClientRectangle;
            body.Location = Point.Empty;
            if (body.Parent != this) Controls.Add(body);
            stage.Controls.Add(this);
            stage.Show();
            if (stage.ContainsFocus) First().Focus();
        }

        void Shade(double to)
        {
            double from = shade;
            Motion.Run(this, shadeKey, to > 0 ? Theme.Slow : Theme.Fast, to > 0 ? Theme.EaseEnter : Theme.Exit, t => { shade = Motion.Mix(from, to, t); if (Others().Count == 0) host.Dim(shade); veil.Invalidate(); });
        }

        public void CloseDialog(bool result)
        {
            if (closing) return;
            closing = true; Result = result;
            var top = Others().Find(d => d.Over(this));
            if (stage != null || top != null) { Finish(top); return; }
            Snap();
            veil.Visible = true; veil.Update();
            if (!ContainsFocus && !MayFocus) { }   // der Fokus war nie hier
            else if (before != null && !before.IsDisposed && before.CanFocus) before.Focus(); else host.ActiveControl = null;
            Shade(0);
            double from = amount;
            Motion.Run(this, Theme.Fast, Theme.Exit, t =>
            {
                amount = from * (1 - t); veil.Invalidate();
                if (t < 1) return;
                shade = 0; if (Others().Count == 0) host.Dim(0);
                Finish(null);
            });
        }

        // Verschwinden und melden. Liegt noch ein Dialog darüber, behält er Fokus und dunkle Titelleiste, nur sein Hintergrund ist neu.
        void Finish(C3Dialog top)
        {
            if (top != null && (top.before == null || Contains(top.before))) top.before = before;
            if (!IsDisposed) Dispose();
            if (top != null) { top.Scene(); top.Invalidate(true); }
            Motion.Post(delegate { if (Closed != null) Closed(this, EventArgs.Empty); });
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
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left && Outside) Dismiss(); }

        bool Typing()
        {
            foreach (Control c in body.Controls) if (c.ContainsFocus && (c is C3Field || c is TextBox)) return true;
            return false;
        }

        // Tab bleibt im Dialog, Escape schließt, Enter in einem Feld löst die Hauptaktion aus
        protected override bool ProcessDialogKey(Keys k)
        {
            if (k == Keys.Escape) { Dismiss(); return true; }
            if (k == Keys.Enter && main != null && Typing()) { main.PerformClick(); return true; }
            if (pane != null && pane.Press(k)) return true;   // langer Text ohne eigenen Fokus
            if ((k & Keys.KeyCode) != Keys.Tab || (k & (Keys.Control | Keys.Alt)) != 0) return base.ProcessDialogKey(k);
            // vom Control mit dem Fokus aus, nicht von seinem Rahmen: Der gäbe den Fokus an sein eigenes Feld zurück
            Control now = body;
            for (bool down = true; down; )
            {
                down = false;
                foreach (Control c in now.Controls) if (c.ContainsFocus) { now = c; down = true; break; }
            }
            body.SelectNextControl(now, (k & Keys.Shift) == 0, true, true, true);
            return true;
        }

        protected override void Dispose(bool disposing)
        {
            if (!disposing) { base.Dispose(false); return; }
            Motion.Stop(shadeKey);
            if (host != null) host.Activated -= Arrive;
            base.Dispose(true);
            foreach (var l in new[] { scene, dark, image }) if (l != null) l.Dispose();
            scene = dark = image = null;
            if (stage != null) { var s = stage; stage = null; s.Release(); s.Dispose(); }
        }

        // Wartet, bis der Dialog zu ist. Das Fenster zeichnet und animiert dabei weiter.
        public bool Wait()
        {
            bool open = true;
            Disposed += delegate { open = false; };
            // Läuft das Fenster mit ShowDialog, steht in FormClosing hier schon Cancel. Erst eine Änderung heißt, dass es schließt.
            var ended = host == null ? DialogResult.None : host.DialogResult;
            Lost = false;
            Show();
            while (open && (host == null || !host.IsDisposed))
            {
                Application.DoEvents();
                if (!open || host != null && host.IsDisposed) break;
                if (host != null && host.DialogResult != ended) break;
                // Das Hauptfenster ist verschwunden, ohne zu schließen: die Frage bleibt offen
                if (host != null && stage == null && !closing && !host.Visible) Detach();
                Native.WaitMessage();
            }
            if (!closing) { Result = false; Lost = true; }
            if (open)
            {
                Motion.Stop(this);
                if (host != null && !host.IsDisposed && Others().Count == 0 && stage == null) host.Dim(0);
                Dispose();
            }
            return Result;
        }

        // Titel und Text. Passt der Text nicht ins Fenster, scrollt er. Bleiben dafür keine 160 px, gibt es ein eigenes Fenster.
        static C3Dialog Message(C3Window host, string title, string text, int width, bool above, out C3Text label)
        {
            int inner = Theme.S(width) - 2 * Theme.Pad, full = Draw.WrapHeight(text, Theme.Body, inner), frame = Theme.S(16 + 48 + 16 + 64);
            bool apart = above || !Fits(host, Theme.S(width + 16), frame + Math.Min(full, Theme.S(160)));
            int most = Math.Max(Theme.S(64), (apart ? Room(host).Height : host.ClientSize.Height) - frame);
            int h = (int)Math.Ceiling(Math.Min(full, most) / Theme.Scale);
            var d = new C3Dialog(host, title, "", width, h + 16) { apart = apart, Above = above, Outside = false };
            label = new C3Text { Font = Theme.Body, Tone = "secondary", Wrap = true, Text = text };
            if (full <= most)
            {
                label.SetBounds(Theme.Pad, Theme.S(d.ContentTop), inner, Theme.S(h + 4));
                d.body.Controls.Add(label);
            }
            else
            {
                d.pane = new C3Scroll { AccessibleName = title };
                d.pane.SetBounds(Theme.Pad, Theme.S(d.ContentTop), inner + Theme.S(12), Theme.S(h + 4));
                label.SetBounds(0, 0, inner - Theme.S(4), Draw.WrapHeight(text, Theme.Body, inner - Theme.S(4)) + Theme.S(4));
                d.pane.Body.Controls.Add(label);
                d.body.Controls.Add(d.pane);
            }
            d.close.Visible = false;   // eine Rückfrage beantwortet man über ihre Buttons
            return d;
        }

        // Rückfrage mit konkreter Aktion, zum Beispiel "Löschen"
        public static bool Ask(C3Window host, string title, string text, string action, bool danger)
        {
            return Choose(host, title, text, new[] { action, Texts.Get("cancel") }, danger) == 0;
        }

        // Mitteilung, die man bestätigen muss
        public static void Tell(C3Window host, string title, string text) { Choose(host, title, text, new[] { Texts.Get("ok") }, false); }

        // Bis zu drei Buttons: Hauptaktion, sichere Antwort, dritte Möglichkeit links. Liefert den Index, bei Escape -1.
        public static int Choose(C3Window host, string title, string text, string[] buttons) { return Choose(host, title, text, buttons, false); }

        // danger: die Hauptaktion löscht oder verwirft etwas
        public static int Choose(C3Window host, string title, string text, string[] buttons, bool danger)
        {
            C3Text label;
            if (buttons == null || buttons.Length < 1 || buttons.Length > 3) throw new ArgumentException("Ein Dialog hat ein bis drei Buttons.", "buttons");
            int picked = -1, need = 2 * Theme.Pad - Theme.S(8) + (buttons.Length > 2 ? Theme.S(16) : 0);
            foreach (var b in buttons) using (var probe = new C3Button { Text = b }) need += Theme.S(8) + Math.Max(Theme.S(88), probe.FitWidth(Theme.ControlMd));
            var d = Message(host, title, text, Math.Max(420, (int)Math.Ceiling(need / Theme.Scale)), false, out label);
            for (int i = 0; i < buttons.Length; i++)
            {
                int n = i;
                var b = new C3Button { Text = buttons[i], Kind = i > 0 ? C3Kind.Secondary : danger ? C3Kind.Danger : C3Kind.Primary };
                b.Click += delegate { picked = n; d.CloseDialog(n == 0); };
                d.AddAction(b);
                b.TabIndex = buttons.Length - i;   // links beginnen, dort steht die sichere Antwort
            }
            d.Wait();
            return d.Lost ? -1 : picked;
        }

        // Rückfrage mit Ablaufzeit. {0} im Text ist die Restzeit in Sekunden. Gemessen wird die echte Zeit,
        // ein stockendes Programm verlängert die Frist nicht. Standby und Ruhezustand zählen nicht mit.
        public static C3Answer Countdown(C3Window host, string title, string text, string action, int seconds, bool danger) { return Countdown(host, title, text, action, seconds, danger, false); }

        // above: in einem eigenen Fenster über allen anderen, ohne einem fremden Programm den Fokus zu nehmen
        public static C3Answer Countdown(C3Window host, string title, string text, string action, int seconds, bool danger, bool above)
        {
            C3Text label;
            var answer = C3Answer.Canceled;
            Func<int, string> at = left => text.Replace("{0}", left.ToString());
            var d = Message(host, title, at(seconds), 420, above, out label);
            var ok = new C3Button { Text = action, Kind = danger ? C3Kind.Danger : C3Kind.Primary, TabIndex = 2 };
            var no = new C3Button { Text = Texts.Get("cancel"), TabIndex = 1 };
            ok.Click += delegate { answer = C3Answer.Confirmed; d.CloseDialog(true); };
            no.Click += delegate { answer = C3Answer.Canceled; d.CloseDialog(false); };
            d.AddAction(ok); d.AddAction(no);
            double until = Native.Awake() + seconds;
            using (var tick = new System.Windows.Forms.Timer { Interval = 100 })
            {
                tick.Tick += delegate
                {
                    double left = until - Native.Awake();
                    if (!d.closing) label.Text = at(Math.Max(0, (int)Math.Ceiling(left)));
                    if (left > 0 || d.closing) return;
                    tick.Stop();
                    answer = C3Answer.Elapsed;
                    d.CloseDialog(false);
                };
                tick.Start();
                d.Wait();
            }
            return d.Lost ? C3Answer.Canceled : answer;
        }
        bool Lost;   // das Fenster ist verschwunden, bevor jemand geantwortet hat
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
                if (tone == value) return;
                Color from = dot.IsEmpty ? Theme.Dot(tone) : dot, to = Theme.Dot(value);
                tone = value;
                if (!IsHandleCreated) { dot = to; return; }
                Motion.Run(this, Theme.Normal, Theme.Standard, t => { dot = Motion.Lerp(from, to, t); Invalidate(); });
                // kurzer Einblendimpuls, damit der Wechsel auffällt
                Motion.Run(this, pulseKey, Theme.Slow, Theme.EaseEnter, t => { pulse = Motion.Mix(.4, 1, t); Invalidate(); });
            }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Info { get { return info; } set { if (info == value) return; info = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Ink { get { return ink; } set { if (ink == value) return; ink = value; Invalidate(); } }
        public int FitWidth() { return Theme.S(16) + Draw.Measure(Text, Theme.Caption) + Theme.S(2); }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); AccessibleName = Text; Invalidate(); }
        protected override void Dispose(bool disposing) { if (disposing) { Motion.Stop(this); Motion.Stop(pulseKey); } base.Dispose(disposing); }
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
        string tone = "info", title = "";
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Tone { get { return tone; } set { if (tone == value) return; tone = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Title { get { return title; } set { if (title == value) return; title = value; Invalidate(); } }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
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
        string icon = "layers", tone = "", title = "";
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Icon { get { return icon; } set { if (icon == value) return; icon = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Tone { get { return tone; } set { if (tone == value) return; tone = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Title { get { return title; } set { if (title == value) return; title = value; Invalidate(); } }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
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
                if (v == this.value) return;
                this.value = v;
                Motion.Run(this, Theme.Slow, Theme.Standard, t => { shown = Motion.Mix(from, v, t); Invalidate(); });
            }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Endless { get { return endless; } set { if (endless == value) return; endless = value; Animate(); Invalidate(); } }
        void Animate() { if (endless && Visible) Motion.Repeat(this, loop, Theme.Loop, false, t => { phase = t; Invalidate(); }); else Motion.Stop(loop); }
        protected override AccessibleObject CreateAccessibilityInstance() { return new Access(this); }
        class Access : ControlAccessibleObject
        {
            readonly C3Progress c;
            public Access(C3Progress owner) : base(owner) { c = owner; }
            public override string Value { get { return c.endless ? "" : Texts.Percent(c.value); } }
        }
        protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); Animate(); }
        protected override void Dispose(bool disposing) { if (disposing) Motion.Stop(loop); base.Dispose(disposing); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            Draw.Fill(g, ClientRectangle, Height, Theme.Track);
            float x0 = 0, x1 = (float)(Width * shown);
            if (endless) { float w = Width * .35f; x0 = (float)(-w + (Width + w) * Motion.Ease(phase, Swing)); x1 = x0 + w; }
            // Bei reduzierter Bewegung steht der unbestimmte Balken still: volle Breite, halbe Deckkraft
            bool still = endless && !Motion.Moves;
            if (still) { x0 = 0; x1 = Width; }
            x0 = Math.Max(0, x0); x1 = Math.Min(Width, x1);
            if (x1 - x0 > .5f) Draw.Fill(g, new RectangleF(x0, 0, x1 - x0, Height), Height, Motion.Fade(Theme.Accent, still ? .5 : 1));
        }
    }

    // Ladekreis mit kurzem Text
    public class C3Spinner : C3Page
    {
        double turn;
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); AccessibleName = Text; Invalidate(); }
        void Animate() { if (Visible) Motion.Repeat(this, Theme.Spin, true, t => { turn = t; Invalidate(); }); else Motion.Stop(this); }
        protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); Animate(); }
        protected override void OnCreateControl() { base.OnCreateControl(); Animate(); }
        protected override void Dispose(bool disposing) { if (disposing) Motion.Stop(this); base.Dispose(disposing); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Draw.Smooth(e.Graphics);
            float d = Theme.S(16);
            Draw.Spinner(e.Graphics, new RectangleF(0, (Height - d) / 2, d, d), Theme.AccentText, turn);
            Draw.Middle(e.Graphics, Text, Theme.Caption, new Rectangle(Theme.S(24), 0, Width, Height), Theme.AccentText, TextFormatFlags.Left);
        }
    }

    // Scrollen ------------------------------------------------------------------

    // Lage, Rad, Ziehen und dünner Balken für scrollende Flächen, im Stil der Tabelle
    class C3Bar
    {
        readonly Control owner; readonly Action moved;
        readonly object glideKey = new object(), warmKey = new object();
        double heat, dragFrom, start; bool over; int dragY;
        public double At, Goal;
        public bool Ending;                // gleitet zum Ende, auch wenn unterwegs Inhalt dazukommt
        public int Full, View;             // Höhe des Inhalts und des Ausschnitts
        public Rectangle Track;            // Bereich, an dessen rechter Kante der Balken steht
        public bool Dragging;
        public Action Repaint;             // Fenster mit eigener Deckkraft zeichnen nicht über Invalidate

        public C3Bar(Control owner, Action moved) { this.owner = owner; this.moved = moved; Repaint = owner.Invalidate; }
        public double Max { get { return Math.Max(0, Full - View); } }

        // Sofort dorthin
        public void Jump(double y) { Halt(); Goal = y; Set(y); }
        void Halt() { Motion.Stop(glideKey); Ending = false; }
        public void Glide(double y)
        {
            Goal = Math.Max(0, Math.Min(Max, y));
            Ending = Max > 0 && y >= Max;
            start = At;
            Motion.Run(owner, glideKey, Theme.Slow, Theme.EaseEnter, t =>
            {
                if (Ending) Goal = Max;
                Set(Motion.Mix(start, Goal, t));
                if (t < 1 || !Ending) return;
                moved(); Ending = false;
            });
        }
        // Oben ist Inhalt weggefallen: dieselbe Stelle zeigen, ohne das Gleiten zu beenden
        public void Slide(double by) { start = Math.Max(0, start + by); At = Math.Max(0, At + by); }
        void Set(double y)
        {
            y = Math.Max(0, Math.Min(Max, y));
            if (y == At) return;
            At = y; moved();
        }
        // Inhalt oder Ausschnitt haben eine neue Größe
        public void Fit() { Goal = Math.Max(0, Math.Min(Max, Goal)); Set(At); }

        // Drei Zeilen pro Raste, je nach Einstellung in Windows
        public bool Wheel(MouseEventArgs e)
        {
            if (Max <= 0) return false;
            int lines = SystemInformation.MouseWheelScrollLines;
            Glide(Goal - e.Delta / 120.0 * (lines < 0 ? View * .9 : lines * Theme.S(20)));
            var h = e as HandledMouseEventArgs; if (h != null) h.Handled = true;
            return true;
        }

        RectangleF Thumb
        {
            get
            {
                if (Max <= 0 || Track.Height < 1) return RectangleF.Empty;
                float h = Math.Min(Track.Height, Math.Max(Theme.S(32), Track.Height * View / (float)Full)), w = Theme.S(4) + Theme.S(3) * (float)heat;
                return new RectangleF(Track.Right - Theme.S(4) - w, Track.Y + (float)(At / Max * (Track.Height - h)), w, h);
            }
        }
        void Warm(bool on)
        {
            if (on == over) return;
            over = on; double from = heat;
            Motion.Run(owner, warmKey, Theme.Fast, Theme.Standard, t => { heat = Motion.Mix(from, on ? 1 : 0, t); Repaint(); });
        }
        public bool Hit(Point p) { return Max > 0 && p.X >= Track.Right - Theme.S(14) && p.Y >= Track.Top && p.Y < Track.Bottom; }
        public bool Down(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || !Hit(e.Location)) return false;
            var t = Thumb;
            if (e.Y < t.Top || e.Y > t.Bottom) { Glide(At + Math.Sign(e.Y - t.Top) * View * .9); return true; }
            Halt(); Dragging = true; dragY = e.Y; dragFrom = At; Repaint();
            return true;
        }
        public bool Move(MouseEventArgs e)
        {
            if (!Dragging) { Warm(Hit(e.Location)); return false; }
            float room = Track.Height - Thumb.Height;
            if (room > 0) { Goal = Math.Max(0, Math.Min(Max, dragFrom + (e.Y - dragY) / room * Max)); Set(Goal); }
            return true;
        }
        public void Up() { if (!Dragging) return; Dragging = false; Warm(false); Repaint(); }
        public void Leave() { if (!Dragging) Warm(false); }
        public void Stop() { Motion.Stop(glideKey); Motion.Stop(warmKey); }
        public void Paint(Graphics g)
        {
            var t = Thumb;
            if (!t.IsEmpty) Draw.Fill(g, t, t.Width, Motion.Lerp(Theme.BorderStrong, Theme.TextDisabled, Dragging ? 1 : heat));
        }
    }

    // Bereich, dessen Inhalt scrollt. Der Inhalt kommt in Body, die Höhe ergibt sich daraus.
    // Jedes Bild entsteht erst im Speicher und erscheint auf einmal, deshalb flackert auch durchscheinender Inhalt nicht.
    public class C3Scroll : C3Page
    {
        class Pane : C3Page
        {
            readonly C3Scroll owner;
            public Pane(C3Scroll o) { owner = o; }
            protected override void OnLayout(LayoutEventArgs e) { base.OnLayout(e); owner.Measure(); }
            protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); owner.Measure(); }
        }

        readonly Pane pane;
        readonly C3Bar bar;
        Layer frame;
        bool measuring;
        public event EventHandler Scrolled;

        public C3Scroll()
        {
            pane = new Pane(this);
            bar = new C3Bar(this, Shift);
            SetStyle(ControlStyles.Selectable, false);
            Controls.Add(pane);
            Watch(pane);
        }

        public Control Body { get { return pane; } }
        // Breite für den Inhalt. Rechts bleiben 12 px für den Balken frei, damit nichts springt, wenn er erscheint.
        public int InnerWidth { get { return Math.Max(1, Width - Theme.S(12)); } }
        public double Position { get { return bar.At; } }
        public double Furthest { get { return bar.Max; } }
        public void ScrollTo(double y) { bar.Glide(y); }

        // Baustein samt Fokusring in den Ausschnitt holen
        public void Reveal(Control c)
        {
            if (!pane.Contains(c) || bar.Max <= 0) return;
            int top = pane.PointToClient(c.PointToScreen(Point.Empty)).Y, margin = Theme.S(8);
            if (top - margin < bar.Goal) bar.Glide(top - margin);
            else if (top + c.Height + margin > bar.Goal + bar.View) bar.Glide(Math.Min(top - margin, top + c.Height + margin - bar.View));
        }

        // Fokus per Tastatur scrollt mit. Beim Klick bliebe sonst der Button nicht unter dem Mauszeiger.
        void Watch(Control c)
        {
            c.ControlAdded += (s, e) => { e.Control.Enter += Entered; Watch(e.Control); };
            c.ControlRemoved += (s, e) => { e.Control.Enter -= Entered; };
            foreach (Control k in c.Controls) { k.Enter += Entered; Watch(k); }
        }
        void Entered(object s, EventArgs e)
        {
            var c = (Control)s;
            if (c.Parent is C3Field) c = c.Parent;
            if (Control.MouseButtons == MouseButtons.None && c.Controls.Count < 3) Reveal(c);
        }

        void Measure()
        {
            if (measuring || bar == null) return;
            measuring = true;
            try
            {
                int full = 0;
                bool shown = pane.Visible;       // solange nichts zu sehen ist, meldet jedes Control Visible = false
                foreach (Control c in pane.Controls) if (!shown || c.Visible) full = Math.Max(full, c.Bottom);
                if (full > Height) full += Theme.S(4);
                bar.Full = full; bar.View = Height; bar.Track = new Rectangle(0, Theme.S(2), Width, Math.Max(1, Height - Theme.S(4)));
                bar.Fit();
                pane.SetBounds(0, -(int)Math.Round(bar.At), InnerWidth, Math.Max(full, Height));
                bool on = bar.Max > 0;
                if (on != TabStop || on != GetStyle(ControlStyles.Selectable)) { TabStop = on; SetStyle(ControlStyles.Selectable, on); }
                Invalidate();
            }
            finally { measuring = false; }
        }
        // Gibt es darin etwas zu bedienen? Dann gehören Pfeile, Pos1 und Ende dem Baustein mit dem Fokus.
        bool Reachable()
        {
            for (Control c = pane.GetNextControl(null, true); c != null; c = pane.GetNextControl(c, true)) if (c.TabStop && c.Enabled && !(c is C3Page)) return true;
            return false;
        }

        // Neue Lage zeigen: Fenster ohne eigenes Zeichnen verschieben, dann das fertige Bild auf einmal ausgeben
        void Shift()
        {
            int y = -(int)Math.Round(bar.At);
            if (measuring || pane.Top == y) { Invalidate(); return; }
            if (!IsHandleCreated || !Visible || !pane.IsHandleCreated) { pane.Top = y; return; }
            Native.HideCaret(IntPtr.Zero);
            Native.SetWindowPos(pane.Handle, IntPtr.Zero, 0, y, 0, 0, 0x0001 | 0x0004 | 0x0008 | 0x0010 | 0x0100);   // nicht zeichnen, nichts kopieren
            if (frame == null || frame.Bounds.Size != Size) { if (frame != null) frame.Dispose(); frame = new Layer(Width, Height); }
            frame.Print(this, 0, 0, false);
            for (int i = pane.Controls.Count - 1; i >= 0; i--)
            {
                var c = pane.Controls[i];
                if (c.Visible && c.Bottom + y > 0 && c.Top + y < Height) frame.Print(c, c.Left, c.Top + y);
            }
            IntPtr dc = Native.GetDCEx(Handle, IntPtr.Zero, 0x0002 | 0x0010);   // über die Kinder hinweg
            frame.To(dc, frame.Bounds, 0, 0, 1, false);
            Native.ReleaseDC(Handle, dc);
            Native.RedrawWindow(Handle, IntPtr.Zero, IntPtr.Zero, 0x0008 | 0x0080 | 0x0020);                        // alles gilt als gezeichnet
            Native.ShowCaret(IntPtr.Zero);
            if (Scrolled != null) Scrolled(this, EventArgs.Empty);
        }

        // Bild auf und ab von überall im Bereich, Pfeile, Pos1 und Ende nur, wenn er selbst den Fokus hat
        internal bool Press(Keys k)
        {
            if (bar.Max <= 0) return false;
            double page = bar.View * .9, line = Theme.S(40);
            switch (k)
            {
                case Keys.PageDown: bar.Glide(bar.Goal + page); return true;
                case Keys.PageUp: bar.Glide(bar.Goal - page); return true;
                case Keys.Control | Keys.Home: bar.Glide(0); return true;
                case Keys.Control | Keys.End: bar.Glide(bar.Max); return true;
            }
            if (!Focused && Reachable()) return false;
            switch (k)
            {
                case Keys.Down: bar.Glide(bar.Goal + line); return true;
                case Keys.Up: bar.Glide(bar.Goal - line); return true;
                case Keys.Home: bar.Glide(0); return true;
                case Keys.End: bar.Glide(bar.Max); return true;
            }
            return false;
        }
        protected override bool ProcessDialogKey(Keys k) { return Press(k) || base.ProcessDialogKey(k); }

        protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); Measure(); }
        protected override void OnMouseWheel(MouseEventArgs e) { bar.Wheel(e); base.OnMouseWheel(e); }
        protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); bar.Move(e); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); bar.Leave(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (TabStop && !ContainsFocus) Focus(); bar.Down(e); }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); bar.Up(); }
        protected override void OnMouseCaptureChanged(EventArgs e) { base.OnMouseCaptureChanged(e); if (!Capture) bar.Up(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Draw.Smooth(e.Graphics);
            bar.Paint(e.Graphics);
            // Der Inhalt deckt den Bereich links vom Balken, der Fokus zeigt sich deshalb als Linie daneben
            if (Focused && ShowFocusCues) Draw.Fill(e.Graphics, new RectangleF(Width - Theme.S(2), Theme.S(2), Theme.S(2), Height - Theme.S(4)), Theme.S(1), Theme.Focus);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) bar.Stop();
            base.Dispose(disposing);
            if (disposing && frame != null) { frame.Dispose(); frame = null; }
        }
    }

    // Protokoll -----------------------------------------------------------------

    // Zeilen mit Zeit, Ton und Text. Zeichnet nur, was zu sehen ist, und folgt dem Ende, bis jemand hochscrollt.
    public class C3Log : C3Interactive
    {
        class Line { public string Time, Tone, Text; public int For = -1; public int[] Cuts; }   // Cuts: Anfang und Länge je Zeile am Bildschirm
        struct Spot : IComparable<Spot>
        {
            public long Line; public int At;
            public int CompareTo(Spot o) { return Line != o.Line ? Line.CompareTo(o.Line) : At.CompareTo(o.At); }
        }

        readonly List<Line> lines = new List<Line>();
        readonly C3Bar bar;
        readonly IntPtr dc = Native.CreateCompatibleDC(IntPtr.Zero);
        readonly IntPtr stock;
        IntPtr font;
        long first;                        // Nummer der ältesten Zeile, zählt beim Kürzen weiter
        int total, laid = -1, limit = 5000, timeW;
        bool follow = true, mono, showTime = true, selecting, tones, offered;
        readonly C3Button end;
        Spot anchor, caret;
        System.Windows.Forms.Timer drift, late;
        int laidAt;
        C3Menu menu;
        string emptyText;

        public C3Log()
        {
            AccessibleRole = AccessibleRole.Document;
            Cursor = Cursors.IBeam;
            SetStyle(ControlStyles.StandardDoubleClick, true);
            bar = new C3Bar(this, delegate { follow = bar.Ending || bar.At >= bar.Max - 1 && bar.Goal >= bar.Max - 1; Offer(); Invalidate(); });
            end = new C3Button { Text = Texts.Get("toEnd"), Visible = false };
            end.Click += delegate { Focus(); bar.Glide(bar.Max); };
            Controls.Add(end);
            Texts.Changed += Renamed;
            font = Theme.Body.ToHfont();
            stock = Native.SelectObject(dc, font);
        }
        void Renamed(object s, EventArgs e) { end.Text = Texts.Get("toEnd"); PlaceEnd(); }
        // Wer hochgescrollt hat, kommt mit einem Klick zurück
        void Offer() { bool on = !follow && bar.Max > 0; if (on == offered) return; offered = on; if (on) PlaceEnd(); end.Visible = on; }
        void PlaceEnd()
        {
            int h = Theme.S(28), w = end.FitWidth(h);
            end.Place(Width - Ring - Theme.S(20) - w, Height - Ring - Theme.S(8) - h, w, h);
        }
        protected override string DefaultName { get { return Texts.Get("log"); } }
        protected override string ExtraValue { get { return lines.Count == 0 ? "" : lines[lines.Count - 1].Text; } }
        protected override Cursor Pointer { get { return Cursors.IBeam; } }

        static int RowH { get { return Theme.S(20); } }
        Font Face0 { get { return mono ? Theme.Mono : Theme.Body; } }

        // Feste Zeichenbreite, für Ausgaben von Programmen
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Mono
        {
            get { return mono; }
            set
            {
                if (mono == value) return;
                mono = value;
                var old = font; font = Face0.ToHfont();
                Native.SelectObject(dc, font); Native.DeleteObject(old);
                Relay();
            }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowTime { get { return showTime; } set { if (showTime == value) return; showTime = value; Relay(); } }
        // Älteste Zeilen fallen weg, sobald es mehr sind
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Limit { get { return limit; } set { limit = Math.Max(1, value); Trim(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string EmptyText { get { return emptyText ?? Texts.Get("logEmpty"); } set { if (emptyText == value) return; string old = EmptyText; emptyText = value; if (EmptyText != old) Invalidate(); } }
        public int Count { get { return lines.Count; } }
        // Steht die Ansicht am Ende und wandert mit?
        public bool Following { get { return follow; } }

        public void Add(string tone, string text) { Add(DateTime.Now.ToString("HH:mm:ss"), tone, text); }
        public void Add(string time, string tone, string text)
        {
            var l = new Line { Time = time ?? "", Tone = tone ?? "", Text = (text ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Replace("\t", "    ").TrimEnd('\n') };
            lines.Add(l);
            if (!tones && l.Tone != "") { tones = true; laid = -1; }
            if (showTime && l.Time != "")
            {
                int w = Draw.Measure(l.Time, Theme.Caption);
                if (w > timeW) { timeW = w; laid = -1; }
            }
            if (laid >= 0) { Cut(l); total += Rows(l); }
            Trim();
            Settle();
        }
        // Einfacher Text ohne Zeit, je Zeile ein Eintrag
        public void AddText(string text) { foreach (var part in (text ?? "").Replace("\r\n", "\n").TrimEnd('\n').Split('\n')) Add("", "", part); }

        public void Clear()
        {
            first += lines.Count; lines.Clear();
            total = 0; timeW = 0; tones = false; laid = -1; follow = true;
            anchor = caret = new Spot { Line = first };
            Settle();
        }

        void Trim()
        {
            int over = lines.Count - limit;
            if (over <= 0) return;
            int rows = 0;
            if (laid >= 0) for (int i = 0; i < over; i++) rows += Rows(lines[i]);
            lines.RemoveRange(0, over);
            first += over; total -= rows;
            if (anchor.Line < first) anchor = new Spot { Line = first };
            if (caret.Line < first) caret = new Spot { Line = first };
            // Wer weiter oben liest, behält seine Stelle
            if (bar.Ending) bar.Slide(-rows * RowH);
            else if (!follow && rows > 0) { bar.Full = total * RowH; bar.Jump(bar.At - rows * RowH); follow = false; }
        }

        // Umbruch ---------------------------------------------------------------

        int TimeX { get { return Ring + Theme.S(12); } }
        int ToneX { get { return TimeX + (showTime && timeW > 0 ? timeW + Theme.S(12) : 0); } }
        int TextX { get { return ToneX + (tones ? Theme.S(20) : 0); } }
        int TextW { get { return Math.Max(Theme.S(40), Width - Ring - Theme.S(16) - TextX); } }
        int TopY { get { return Ring + Theme.S(6); } }
        int ViewH { get { return Math.Max(1, Height - 2 * TopY); } }

        static int Rows(Line l) { return l.Cuts == null ? 1 : l.Cuts.Length / 2; }

        void Cut(Line l)
        {
            int width = TextW;
            if (l.For == width) return;
            l.For = width; l.Cuts = null;
            int fits; Size size;
            if (l.Text.IndexOf('\n') < 0 && Native.GetTextExtentExPoint(dc, l.Text, l.Text.Length, width, out fits, null, out size) && fits >= l.Text.Length) return;
            var cuts = new List<int>();
            int at = 0;
            while (at <= l.Text.Length)
            {
                int end = l.Text.IndexOf('\n', at);
                if (end < 0) end = l.Text.Length;
                if (end == at) { cuts.Add(at); cuts.Add(0); }
                while (at < end)
                {
                    string rest = l.Text.Substring(at, Math.Min(end - at, 1000));
                    Native.GetTextExtentExPoint(dc, rest, rest.Length, width, out fits, null, out size);
                    int n = Math.Max(1, Math.Min(fits, rest.Length));
                    if (at + n < end)
                    {
                        int space = l.Text.LastIndexOf(' ', at + n, n);
                        if (space > at) n = space - at + 1;
                        else if (n > 1 && char.IsHighSurrogate(l.Text[at + n - 1])) n--;
                    }
                    cuts.Add(at); cuts.Add(n);
                    at += n;
                }
                at = end + 1;
            }
            l.Cuts = cuts.ToArray();
        }

        void Relay() { laid = -1; Settle(); }

        // Beim Ziehen am Fenster käme sonst jede Zwischenbreite an die Reihe. Viele Einträge brechen deshalb erst um,
        // wenn die Breite kurz stillsteht, bis dahin gilt der alte Umbruch.
        void Wait()
        {
            bool soon = late != null || Environment.TickCount - laidAt < 400;
            if (late != null) { late.Dispose(); late = null; }
            if (laid < 0 || laid == TextW || lines.Count < 500 || !soon) return;
            late = Motion.Later(120, delegate { late = null; Settle(); });
        }

        // Umbruch und Bildlauf auf den aktuellen Stand bringen
        void Settle()
        {
            if (Width < 2 * TopY || Height < 2 * TopY) return;
            if (laid != TextW && (laid < 0 || late == null))
            {
                // Bei neuer Breite bleibt die oberste sichtbare Zeile stehen
                int row, index = follow || laid < 0 ? -1 : At((int)(bar.At / RowH), out row);
                laid = TextW; total = 0;
                int keep = 0;
                for (int i = 0; i < lines.Count; i++) { if (i == index) keep = total; Cut(lines[i]); total += Rows(lines[i]); }
                if (index >= 0) { bar.Full = total * RowH; bar.View = ViewH; bar.Jump(keep * RowH); }
                laidAt = Environment.TickCount;
            }
            bool stay = follow && !selecting;
            bar.Full = total * RowH; bar.View = ViewH;
            bar.Track = new Rectangle(Ring, TopY, Width - 2 * Ring, ViewH);
            if (stay && !bar.Ending) { bar.Jump(bar.Max); follow = true; } else { bool was = follow; bar.Fit(); follow = was; }
            Offer();
            if (offered) PlaceEnd();
            Invalidate();
        }
        protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); Wait(); Settle(); }

        // Eintrag zu einer Zeile am Bildschirm, dazu die wievielte Zeile des Eintrags
        int At(int row, out int part)
        {
            part = 0;
            for (int i = 0; i < lines.Count; i++) { int n = Rows(lines[i]); if (row < n) { part = Math.Max(0, row); return i; } row -= n; }
            return -1;
        }
        static void Piece(Line l, int part, out int from, out int length)
        {
            if (l.Cuts == null) { from = 0; length = l.Text.Length; } else { from = l.Cuts[2 * part]; length = l.Cuts[2 * part + 1]; }
        }

        Spot SpotAt(Point p)
        {
            int part, row = (int)Math.Floor((p.Y - TopY + bar.At) / RowH);
            if (row < 0 || lines.Count == 0) return new Spot { Line = first };
            int i = At(row, out part);
            if (i < 0) return new Spot { Line = first + lines.Count - 1, At = lines[lines.Count - 1].Text.Length };
            int from, length, fits; Size size;
            Piece(lines[i], part, out from, out length);
            if (length == 0 || p.X <= TextX) return new Spot { Line = first + i, At = from };
            var ends = new int[length];
            Native.GetTextExtentExPoint(dc, lines[i].Text.Substring(from, length), length, p.X - TextX, out fits, ends, out size);
            // Ab der Mitte eines Zeichens zählt es dazu. Die Breiten dahinter füllt Windows nicht aus.
            if (fits < length)
            {
                int left = fits == 0 ? 0 : ends[fits - 1], none;
                Native.GetTextExtentExPoint(dc, lines[i].Text.Substring(from, fits + 1), fits + 1, 0, out none, null, out size);
                if (p.X - TextX > (left + size.Width) / 2) fits++;
            }
            return new Spot { Line = first + i, At = from + fits };
        }

        // Markieren und Kopieren --------------------------------------------------

        bool Marked { get { return anchor.CompareTo(caret) != 0; } }
        Spot Low { get { return anchor.CompareTo(caret) < 0 ? anchor : caret; } }
        Spot High { get { return anchor.CompareTo(caret) < 0 ? caret : anchor; } }

        public void SelectAll()
        {
            if (lines.Count == 0) return;
            anchor = new Spot { Line = first };
            caret = new Spot { Line = first + lines.Count - 1, At = lines[lines.Count - 1].Text.Length };
            Invalidate();
        }

        // Ganze Einträge kommen mit ihrer Zeit
        public string SelectedText
        {
            get
            {
                if (!Marked) return "";
                Spot a = Low, b = High;
                var text = new System.Text.StringBuilder();
                for (long n = a.Line; n <= b.Line; n++)
                {
                    var l = lines[(int)(n - first)];
                    int from = n == a.Line ? a.At : 0, to = n == b.Line ? b.At : l.Text.Length;
                    if (n > a.Line) text.Append("\r\n");
                    if (from == 0 && showTime && l.Time != "" && (n > a.Line || to == l.Text.Length)) text.Append(l.Time).Append("  ");
                    text.Append(l.Text.Substring(from, Math.Max(0, to - from)).Replace("\n", "\r\n"));
                }
                return text.ToString();
            }
        }
        public void Copy()
        {
            string text = SelectedText;
            if (text == "") return;
            try { Clipboard.SetDataObject(text, true, 5, 40); } catch (ExternalException) { }   // ein anderes Programm hält die Zwischenablage fest
        }

        void ShowMenu(Point screen)
        {
            if (menu == null) menu = new C3Menu();
            menu.Clear();
            string ctrl = Texts.Get("ctrl");
            menu.Add(Texts.Get("copy"), "copy", ctrl + "+C", delegate { Copy(); });
            menu.Add(Texts.Get("selectAll"), "", ctrl + "+A", delegate { SelectAll(); });
            menu.ShowAt(this, screen);
        }

        // Bedienung ----------------------------------------------------------------

        protected override void OnMouseWheel(MouseEventArgs e) { bar.Wheel(e); if (selecting) Drag(PointToClient(MousePosition)); base.OnMouseWheel(e); }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (bar.Move(e)) return;
            Cursor = bar.Hit(e.Location) ? Cursors.Default : Cursors.IBeam;
            if (selecting) Drag(e.Location);
        }
        void Drag(Point p)
        {
            caret = SpotAt(p); Invalidate();
            // Über den Rand hinaus gezogen scrollt es weiter
            bool outside = p.Y < TopY || p.Y > Height - TopY;
            if (outside && drift == null)
            {
                drift = new System.Windows.Forms.Timer { Interval = 40 };
                drift.Tick += delegate
                {
                    var at = PointToClient(MousePosition);
                    int by = at.Y < TopY ? at.Y - TopY : Math.Max(0, at.Y - (Height - TopY));
                    bar.Jump(Math.Max(0, Math.Min(bar.Max, bar.At + Math.Max(-RowH * 2, Math.Min(RowH * 2, by)))));
                    caret = SpotAt(at); Invalidate();
                };
                drift.Start();
            }
            else if (!outside) EndDrift();
        }
        void EndDrift() { if (drift != null) { drift.Dispose(); drift = null; } }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); bar.Leave(); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Right) Focus();
            if (bar.Down(e) || e.Button != MouseButtons.Left || lines.Count == 0) return;
            caret = SpotAt(e.Location);
            if ((ModifierKeys & Keys.Shift) == 0) anchor = caret;
            selecting = true; Invalidate();
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            bar.Up();
            if (selecting) { selecting = false; EndDrift(); Settle(); }
            if (e.Button == MouseButtons.Right && lines.Count > 0) ShowMenu(PointToScreen(e.Location));
        }
        protected override void OnMouseCaptureChanged(EventArgs e) { base.OnMouseCaptureChanged(e); if (!Capture) { bar.Up(); selecting = false; EndDrift(); } }
        // Doppelklick markiert den Eintrag
        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (e.Button != MouseButtons.Left || bar.Hit(e.Location) || lines.Count == 0) return;
            var s = SpotAt(e.Location);
            anchor = new Spot { Line = s.Line }; caret = new Spot { Line = s.Line, At = lines[(int)(s.Line - first)].Text.Length };
            Invalidate();
        }
        protected override bool IsTrigger(Keys k) { return false; }
        protected override bool IsInputKey(Keys k) { return k >= Keys.PageUp && k <= Keys.Home || k == Keys.Up || k == Keys.Down || base.IsInputKey(k); }
        // Vor Tastenkürzeln des Fensters, solange das Protokoll den Fokus hat
        protected override bool ProcessCmdKey(ref Message msg, Keys k)
        {
            if (k == (Keys.Control | Keys.C)) { Copy(); return true; }
            if (k == (Keys.Control | Keys.A)) { SelectAll(); return true; }
            return base.ProcessCmdKey(ref msg, k);
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            double page = Math.Max(RowH, ViewH - RowH);
            switch (e.KeyCode)
            {
                case Keys.Up: bar.Glide(bar.Goal - RowH); break;
                case Keys.Down: bar.Glide(bar.Goal + RowH); break;
                case Keys.PageUp: bar.Glide(bar.Goal - page); break;
                case Keys.PageDown: bar.Glide(bar.Goal + page); break;
                case Keys.Home: bar.Glide(0); break;
                case Keys.End: bar.Glide(bar.Max); break;
                case Keys.Apps: if (lines.Count > 0) ShowMenu(PointToScreen(new Point(TextX, TopY + RowH))); break;
            }
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Texts.Changed -= Renamed; bar.Stop(); EndDrift();
                if (late != null) { late.Dispose(); late = null; }
                if (menu != null) menu.Close();
            }
            if (font != IntPtr.Zero) { Native.SelectObject(dc, stock); Native.DeleteObject(font); Native.DeleteDC(dc); font = IntPtr.Zero; }
            base.Dispose(disposing);
        }

        static int Ref(Color c) { return c.R | c.G << 8 | c.B << 16; }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            var f = Face;
            Draw.Fill(g, f, Theme.RadiusItem, Theme.Field);
            Draw.Stroke(g, f, Theme.RadiusItem, Theme.Line, Theme.S(1));
            PaintRing(g, f, Theme.RadiusItem);
            if (lines.Count == 0) { Draw.Middle(g, EmptyText, Theme.Caption, Rectangle.Round(f), Theme.TextMuted, TextFormatFlags.HorizontalCenter); return; }
            if (laid != TextW && late == null) Settle();
            bar.Paint(g);

            var state = g.Save();
            g.SetClip(new Rectangle(Ring, TopY, Width - 2 * Ring, ViewH), CombineMode.Intersect);
            int part, row = (int)(bar.At / RowH), y = TopY + (int)Math.Round(row * RowH - bar.At), i = At(row, out part), from, length;
            int textX = TextX, drop = Draw.TopFor(Face0, RowH), none; Size size;
            Spot a = Low, b = High;
            bool marked = Marked;
            var texts = new List<object[]>();
            for (; i >= 0 && i < lines.Count && y < TopY + ViewH; i++, part = 0)
            {
                var l = lines[i];
                for (; part < Rows(l) && y < TopY + ViewH; part++, y += RowH)
                {
                    if (part == 0)
                    {
                        if (showTime) Draw.Middle(g, l.Time, Theme.Caption, new Rectangle(TimeX, y, timeW + Theme.S(4), RowH), Theme.TextMuted, TextFormatFlags.Left | TextFormatFlags.PreserveGraphicsClipping, Face0);
                        if (l.Tone != "") Icons.Paint(g, l.Tone, ToneX, y + (RowH - Theme.S(14)) / 2f, Theme.Tone(l.Tone), 14, 0);
                    }
                    Piece(l, part, out from, out length);
                    long n = first + i;
                    if (marked && n >= a.Line && n <= b.Line)
                    {
                        int lo = Math.Max(from, n == a.Line ? a.At : 0), hi = Math.Min(from + length, n == b.Line ? b.At : int.MaxValue);
                        bool on = hi > lo || length == 0 && n < b.Line;
                        if (on)
                        {
                            Native.GetTextExtentExPoint(dc, l.Text.Substring(from, lo - from), lo - from, 0, out none, null, out size);
                            int x0 = size.Width;
                            Native.GetTextExtentExPoint(dc, l.Text.Substring(from, Math.Max(lo, hi) - from), Math.Max(lo, hi) - from, 0, out none, null, out size);
                            using (var brush = new SolidBrush(Theme.Active)) g.FillRectangle(brush, textX + x0, y, Math.Max(Theme.S(4), size.Width - x0), RowH);
                        }
                    }
                    if (length > 0) texts.Add(new object[] { l.Text.Substring(from, length), y + drop, l.Tone == "error" || l.Tone == "warn" ? Theme.Text : Theme.TextSecondary });
                }
            }
            // Text direkt über GDI: dieselbe Schrift wie beim Messen, dadurch sitzt die Markierung genau
            var hdc = g.GetHdc();
            try
            {
                int saved = Native.SaveDC(hdc);
                Native.IntersectClipRect(hdc, textX, TopY, Width - Ring - Theme.S(12), TopY + ViewH);
                var old = Native.SelectObject(hdc, font);
                Native.SetBkMode(hdc, 1);
                foreach (var t in texts) { Native.SetTextColor(hdc, Ref((Color)t[2])); var s = (string)t[0]; Native.TextOut(hdc, textX, (int)t[1], s, s.Length); }
                Native.SelectObject(hdc, old);
                Native.RestoreDC(hdc, saved);
            }
            finally { g.ReleaseHdc(hdc); }
            g.Restore(state);
        }
    }

    // Einrichtung ---------------------------------------------------------------

    // Auswahlkarte für eine Wahl aus wenigen großen Möglichkeiten: Bild oder Symbol, Titel, Untertitel, Status.
    // Karten im selben Behälter gehören zusammen, Pfeiltasten wechseln. Click kommt auch, wenn die Karte schon gewählt ist.
    public class C3Choice : C3Interactive
    {
        string icon = "", sub = "", status = "", tone = "", badge = "", locked = "";
        bool on, loading; int imageSize = 40;
        double amount, heat, turn;
        Image image; Bitmap fitted; bool fittedDim;
        readonly object heatKey = new object(), spinKey = new object();
        public event EventHandler CheckedChanged;

        public C3Choice() { AccessibleRole = AccessibleRole.RadioButton; TabStop = false; Texts.Changed += Renamed; }
        void Renamed(object s, EventArgs e) { Describe(); }

        // Der Titel ist Text
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Sub { get { return sub; } set { value = value ?? ""; if (sub == value) return; sub = value; Describe(); } }
        // Zeile mit Statuspunkt, zum Beispiel "Online"
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Status { get { return status; } set { value = value ?? ""; if (status == value) return; status = value; Describe(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Tone { get { return tone; } set { value = value ?? ""; if (tone == value) return; tone = value; Invalidate(); } }
        // Kleine Marke hinter dem Titel, zum Beispiel "Neu"
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Badge { get { return badge; } set { value = value ?? ""; if (badge == value) return; badge = value; Describe(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Icon { get { return icon; } set { value = value ?? ""; if (icon == value) return; icon = value; Invalidate(); } }
        // Eigenes Bild, wird mittig auf ein Quadrat zugeschnitten. Es gehört weiter dem Aufrufer.
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image Image { get { return image; } set { if (image == value) return; image = value; Drop(); Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int ImageSize { get { return imageSize; } set { if (imageSize == value) return; imageSize = value; Drop(); Invalidate(); } }
        // Grund der Sperre. Solange er gesetzt ist, lässt sich die Karte nicht wählen, und er steht statt des Status da.
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Locked { get { return locked; } set { value = value ?? ""; if (locked == value) return; locked = value; Cursor = Free ? Cursors.Hand : Cursors.Default; Describe(); StateChanged(); Reach(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Loading { get { return loading; } set { if (loading == value) return; loading = value; Cursor = Free ? Cursors.Hand : Cursors.Default; Animate(); Describe(); Reach(); } }

        bool Free { get { return Enabled && locked == "" && !loading; } }
        protected override Cursor Pointer { get { return Free ? Cursors.Hand : Cursors.Default; } }
        string Below { get { return locked != "" ? locked : loading && status == "" ? Texts.Get("loading") : status; } }
        void Describe() { AccessibleDescription = string.Join(", ", new List<string> { badge, sub, Below }.FindAll(x => x != "").ToArray()); Invalidate(); }
        protected override AccessibleStates ExtraState { get { return (on ? AccessibleStates.Checked : AccessibleStates.None) | (Free ? AccessibleStates.None : AccessibleStates.Unavailable); } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Checked
        {
            get { return on; }
            set
            {
                if (on == value) return;
                on = value;
                if (value) { foreach (var c in Group()) if (c != this) c.Checked = false; }
                Reach();
                double from = amount, to = on ? 1 : 0;
                Motion.Run(this, Theme.Fast, Theme.Standard, t => { amount = Motion.Mix(from, to, t); Invalidate(); });
                if (IsHandleCreated) AccessibilityNotifyClients(AccessibleEvents.StateChange, -1);
                if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
            }
        }

        List<C3Choice> Group()
        {
            var all = new List<C3Choice>();
            if (Parent != null) foreach (Control c in Parent.Controls) if (c is C3Choice) all.Add((C3Choice)c);
            all.Sort((a, b) => Math.Abs(a.Top - b.Top) > Theme.S(8) ? a.Top.CompareTo(b.Top) : a.Left.CompareTo(b.Left));
            return all;
        }
        // Mit Tab erreicht man genau eine Karte der Gruppe: die gewählte, sonst die erste freie, die zu sehen ist
        void Reach()
        {
            var all = Group();
            var seen = all.FindAll(c => c.Visible);
            if (seen.Count == 0) seen = all;       // die ganze Seite ist gerade unsichtbar
            var one = seen.Find(c => c.on) ?? seen.Find(c => c.Free) ?? (seen.Count > 0 ? seen[0] : this);
            foreach (var c in all) c.TabStop = c == one;
        }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Reach(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Reach(); }

        protected override void Trigger(EventArgs e) { if (!Free) return; Checked = true; base.Trigger(e); }
        protected override bool IsInputKey(Keys k) { return k >= Keys.Left && k <= Keys.Down || base.IsInputKey(k); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode < Keys.Left || e.KeyCode > Keys.Down) return;
            var all = Group().FindAll(c => c == this || c.Free && c.Visible);
            C3Choice next = null;
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
            {
                // Nächste Reihe, dort die Karte, die am ehesten darüber oder darunter liegt
                double best = double.MaxValue;
                foreach (var c in all)
                {
                    int dy = e.KeyCode == Keys.Down ? c.Top - Top : Top - c.Top;
                    if (dy <= Theme.S(8)) continue;
                    double far = dy * 4.0 + Math.Abs(c.Left + c.Width / 2 - Left - Width / 2);
                    if (far < best) { best = far; next = c; }
                }
            }
            if (next == null)
            {
                int step = e.KeyCode == Keys.Down || e.KeyCode == Keys.Right ? 1 : -1;
                next = all[(all.IndexOf(this) + step + all.Count) % all.Count];
            }
            if (next == this) return;
            next.Focus(); next.Checked = true;
        }

        protected override void StateChanged()
        {
            double from = heat, to = Free && (Hovered || Armed) ? 1 : 0;
            if (from != to) Motion.Run(this, heatKey, Theme.Fast, Theme.Standard, t => { heat = Motion.Mix(from, to, t); Invalidate(); });
            Invalidate();
        }
        void Animate() { if (loading && Visible) Motion.Repeat(this, spinKey, Theme.Spin, true, t => { turn = t; Invalidate(); }); else Motion.Stop(spinKey); }
        protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); if (loading) Animate(); Reach(); }
        void Drop() { if (fitted != null) { fitted.Dispose(); fitted = null; } }
        protected override void Dispose(bool disposing) { if (disposing) { Texts.Changed -= Renamed; Motion.Stop(heatKey); Motion.Stop(spinKey); Drop(); } base.Dispose(disposing); }

        // Zuschnitt mit runden Ecken einmal in Zielgröße berechnen, gesperrt blasser
        Bitmap Fitted(bool dim)
        {
            if (fitted != null && fittedDim == dim) return fitted;
            Drop(); fittedDim = dim;
            int d = Theme.S(imageSize);
            float side = Math.Min(image.Width, image.Height);
            fitted = new Bitmap(d, d);
            using (var square = new Bitmap(d, d))
            {
                using (var g = Graphics.FromImage(square))
                using (var tint = new System.Drawing.Imaging.ImageAttributes())
                {
                    if (dim) tint.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix { Matrix33 = .4f });
                    tint.SetWrapMode(WrapMode.TileFlipXY);   // sonst mischt sich am Rand Schwarz hinein
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(image, new Rectangle(0, 0, d, d), (image.Width - side) / 2, (image.Height - side) / 2, side, side, GraphicsUnit.Pixel, tint);
                }
                using (var g = Graphics.FromImage(fitted))
                using (var b = new TextureBrush(square))
                using (var p = Draw.Rounded(new RectangleF(0, 0, d, d), Theme.RadiusItem)) { Draw.Smooth(g); g.FillPath(b, p); }
            }
            return fitted;
        }

        int Lead { get { return Theme.S(image != null ? imageSize + 12 : icon != "" ? 20 + 12 : 0); } }
        int TitleH(int width) { return Math.Max(Theme.S(18), Draw.WrapHeight(Text, Theme.Label, width)) + (badge == "" || Beside(width) ? 0 : Theme.S(4 + 18)); }
        int BadgeW { get { return Draw.Measure(badge, Theme.Caption) + Theme.S(12); } }
        // Passt die Marke hinter den Titel? Sonst steht sie darunter.
        bool Beside(int width) { return Draw.Measure(Text, Theme.Label) + Theme.S(8) + BadgeW <= width; }
        string Under { get { return locked != "" ? "" : sub; } }   // der Grund einer Sperre steht statt des Untertitels
        int SubH(int width) { return Under == "" ? 0 : Theme.S(2) + Draw.WrapHeight(Under, Theme.Caption, width); }
        int BelowH(int width) { return Below == "" ? 0 : Theme.S(4) + Math.Max(Theme.S(16), Draw.WrapHeight(Below, Theme.Caption, width - Theme.S(20))); }
        int Room(int width) { return Math.Max(Theme.S(40), width - 2 * Theme.S(16) - Lead - Theme.S(24)); }
        // Höhe der sichtbaren Fläche bei dieser Breite, mindestens 52 px
        public int FitHeight(int width) { int w = Room(width); return Math.Max(Theme.S(52), Math.Max(image != null ? Theme.S(imageSize) : 0, TitleH(w) + SubH(w) + BelowH(w)) + 2 * Theme.S(12)); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            var f = Face;
            bool dim = !Enabled || locked != "";
            Draw.Fill(g, f, Theme.RadiusMenu, Theme.Field);
            Draw.Fill(g, f, Theme.RadiusMenu, Motion.Fade(Theme.EdgeLow, heat * (1 - amount)));
            Draw.Fill(g, f, Theme.RadiusMenu, Motion.Fade(Theme.Active, amount));
            Draw.Stroke(g, f, Theme.RadiusMenu, Motion.Lerp(Motion.Lerp(Theme.Line, Theme.BorderControl, heat), Theme.Accent, amount), Theme.S(1));

            int x = (int)f.X + Theme.S(16), lead = Lead;
            if (image != null) { int d = Theme.S(imageSize); g.DrawImage(Fitted(dim), new Rectangle(x, (Height - d) / 2, d, d)); }
            else if (icon != "") Icons.Paint(g, icon, x, (Height - Theme.S(20)) / 2f, dim ? Theme.TextDisabled : Motion.Lerp(Theme.TextMuted, Theme.AccentText, amount), 20, 0);
            x += lead;
            int w = Room((int)f.Width), th = TitleH(w), h = th + SubH(w) + BelowH(w), y = (Height - h) / 2;
            if (Draw.Measure(Text, Theme.Label) <= w) Draw.Middle(g, Text, Theme.Label, new Rectangle(x, y, w, Theme.S(18)), dim ? Theme.TextDisabled : Theme.Text, TextFormatFlags.Left);
            else Draw.Wrap(g, Text, Theme.Label, new Rectangle(x, y, w, th), dim ? Theme.TextDisabled : Theme.Text, TextFormatFlags.Left);
            if (badge != "")
            {
                bool beside = Beside(w);
                var b = new Rectangle(beside ? x + Draw.Measure(Text, Theme.Label) + Theme.S(8) : x, beside ? y : y + th - Theme.S(18), Math.Min(w, BadgeW), Theme.S(18));
                Draw.Fill(g, b, b.Height, Theme.Line);
                Draw.Middle(g, badge, Theme.Caption, b, dim ? Theme.TextMuted : Theme.TextSecondary, TextFormatFlags.HorizontalCenter, Theme.Label);
            }
            y += th;
            if (Under != "") { int sh = SubH(w); Draw.Wrap(g, sub, Theme.Caption, new Rectangle(x, y + Theme.S(2), w, sh), Theme.TextMuted, TextFormatFlags.Left); y += sh; }
            if (Below != "")
            {
                y += Theme.S(4);
                int row = Theme.S(16);
                if (locked != "") Icons.Paint(g, "lock", x - Theme.S(1), y + (row - Theme.S(12)) / 2f, Theme.TextMuted, 12, 0);
                else if (status != "") Draw.Dot(g, x, y + row / 2f, Theme.Dot(tone));
                int shift = locked != "" || status != "" ? Theme.S(16) : 0;
                if (Draw.Measure(Below, Theme.Caption) <= w - shift) Draw.Middle(g, Below, Theme.Caption, new Rectangle(x + shift, y, w - shift, row), locked != "" ? Theme.TextMuted : Theme.TextSecondary, TextFormatFlags.Left);
                else Draw.Wrap(g, Below, Theme.Caption, new Rectangle(x + shift, y, w - shift, Height), locked != "" ? Theme.TextMuted : Theme.TextSecondary, TextFormatFlags.Left);
            }
            // Rechts: Marke wie beim Radio oder der Ladekreis
            var mark = new RectangleF(f.Right - Theme.S(16 + 16), (Height - Theme.S(16)) / 2, Theme.S(16), Theme.S(16));
            if (loading) Draw.Spinner(g, mark, Theme.AccentText, turn);
            else if (locked == "")
            {
                Draw.Stroke(g, mark, mark.Height, Motion.Fade(dim ? Theme.BorderSubtle : Theme.BorderControl, 1 - amount), Theme.S(1));
                Draw.Fill(g, mark, mark.Height, Motion.Fade(dim ? Theme.Disabled : Theme.Accent, amount));
                float d = Theme.S(6) * (float)amount;
                if (d > 0) using (var brush = new SolidBrush(dim ? Theme.TextDisabled : Theme.OnAccent)) g.FillEllipse(brush, mark.X + (mark.Width - d) / 2, mark.Y + (mark.Height - d) / 2, d, d);
            }
            PaintRing(g, f, Theme.RadiusMenu);
        }
    }

    // Schritte einer Einrichtung: offen, aktiv, erledigt oder mit Fehler. Zeigt nur an, bedient wird darunter.
    public class C3Steps : C3Page
    {
        class Step { public string Text, State = ""; public Color Edge, Ink; public double Mark; }
        readonly List<Step> steps = new List<Step>();
        bool vertical;

        public C3Steps() { AccessibleRole = AccessibleRole.List; Texts.Changed += Renamed; }
        void Renamed(object s, EventArgs e) { Describe(); }
        // Untereinander statt nebeneinander
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Vertical { get { return vertical; } set { if (vertical == value) return; vertical = value; Invalidate(); } }
        public int Count { get { return steps.Count; } }
        public void Add(string text) { var s = new Step { Text = text }; Look(s, 1, Theme.BorderControl, Theme.TextMuted); steps.Add(s); Describe(); Invalidate(); }
        public void SetText(int index, string text) { if (steps[index].Text == text) return; steps[index].Text = text; Describe(); Invalidate(); }
        public void Clear() { foreach (var s in steps) Motion.Stop(s); steps.Clear(); Describe(); Invalidate(); }
        public string GetState(int index) { return steps[index].State; }

        // Zustand eines Schritts: leer für offen, active, done, error
        public void SetState(int index, string state)
        {
            var s = steps[index];
            state = state ?? "";
            if (s.State == state) return;
            if (state != "" && state != "active" && state != "done" && state != "error") throw new ArgumentException("Unbekannter Zustand: " + state + ". Vorhanden: active, done, error oder leer.");
            s.State = state;
            Color e0 = s.Edge, i0 = s.Ink;
            Color e1 = state == "active" ? Theme.Accent : state == "error" ? Theme.DangerBorder : state == "done" ? Theme.SuccessBorder : Theme.BorderControl;
            Color i1 = state == "active" ? Theme.AccentText : state == "done" ? Theme.Success : state == "error" ? Theme.Danger : Theme.TextMuted;
            Motion.Run(this, s, Theme.Normal, Theme.Standard, t => { Look(s, t, Motion.Lerp(e0, e1, t), Motion.Lerp(i0, i1, t)); Invalidate(); });
            Describe();
        }
        static void Look(Step s, double mark, Color edge, Color ink) { s.Mark = mark; s.Edge = edge; s.Ink = ink; }

        // Der Reihe nach: alles davor ist erledigt, alles danach offen. Count heißt, dass alles erledigt ist.
        // Beim Lesen der erste Schritt, der aktiv ist oder einen Fehler hat, sonst -1.
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Active
        {
            get
            {
                if (steps.Count > 0 && steps.TrueForAll(s => s.State == "done")) return steps.Count;
                return steps.FindIndex(s => s.State == "active" || s.State == "error");
            }
            set { for (int i = 0; i < steps.Count; i++) SetState(i, i < value ? "done" : i == value ? "active" : ""); }
        }

        void Describe()
        {
            var parts = new List<string>();
            foreach (var s in steps) parts.Add(s.Text + ": " + Texts.Get(s.State == "active" ? "stepActive" : s.State == "done" ? "stepDone" : s.State == "error" ? "stepError" : "stepOpen"));
            AccessibleName = string.Join(", ", parts.ToArray());
        }
        protected override void Dispose(bool disposing) { if (disposing) { Texts.Changed -= Renamed; foreach (var s in steps) Motion.Stop(s); } base.Dispose(disposing); }

        static int Dot { get { return Theme.S(24); } }
        int TextH(Step s, int width) { return Math.Max(Theme.S(18), Draw.WrapHeight(s.Text, Theme.Label, width)); }
        int Column(int width) { return Math.Max(1, width / Math.Max(1, steps.Count)); }
        // Höhe bei dieser Breite. Lange Beschriftungen brechen um.
        public int FitHeight(int width)
        {
            if (vertical) { int sum = 0; foreach (var s in steps) sum += RowH(s, width); return sum; }
            int most = 0;
            foreach (var s in steps) most = Math.Max(most, TextH(s, Column(width) - Theme.S(8)));
            return Dot + Theme.S(6) + most;
        }
        int RowH(Step s, int width) { return Math.Max(Dot, TextH(s, width - Dot - Theme.S(12))) + (s == steps[steps.Count - 1] ? 0 : Theme.S(12)); }

        void PaintDot(Graphics g, int index, int x, int y)
        {
            var s = steps[index];
            var r = new RectangleF(x, y, Dot, Dot);
            Draw.Stroke(g, r, Dot, s.Edge, Theme.S(s.State == "active" ? 2 : 1));
            if (s.State == "done" || s.State == "error") Icons.Paint(g, s.State == "done" ? "check" : "close", x + (Dot - Theme.S(14)) / 2f, y + (Dot - Theme.S(14)) / 2f, Motion.Fade(s.Ink, s.Mark), 14, 0);
            else Draw.Middle(g, (index + 1).ToString(), Theme.CaptionStrong, new Rectangle(x, y, Dot, Dot), s.Ink, TextFormatFlags.HorizontalCenter);
        }
        Color Ink(Step s) { return s.State == "error" ? Theme.Danger : s.State == "" ? Theme.TextSecondary : Theme.Text; }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Draw.Smooth(g);
            int n = steps.Count, line = Theme.S(1), gap = Theme.S(8), y = 0;
            for (int i = 0; i < n; i++)
            {
                var s = steps[i];
                if (vertical)
                {
                    int h = RowH(s, Width), w = Width - Dot - Theme.S(12), th = TextH(s, w);
                    PaintDot(g, i, 0, y);
                    if (i < n - 1) using (var b = new SolidBrush(Theme.Line)) g.FillRectangle(b, Dot / 2, y + Dot + Theme.S(3), line, h - Dot - Theme.S(6));
                    var r = new Rectangle(Dot + Theme.S(12), y, w, Dot);
                    if (th <= Dot) Draw.Middle(g, s.Text, Theme.Label, r, Ink(s), TextFormatFlags.Left); else Draw.Wrap(g, s.Text, Theme.Label, new Rectangle(r.X, y, w, th), Ink(s), TextFormatFlags.Left);
                    y += h;
                    continue;
                }
                int c = Column(Width), x = i * Width / n, cx = x + (c - Dot) / 2;
                PaintDot(g, i, cx, 0);
                if (i < n - 1) using (var b = new SolidBrush(Theme.Line)) g.FillRectangle(b, cx + Dot + gap, Dot / 2, (i + 1) * Width / n + (c - Dot) / 2 - gap - cx - Dot - gap, line);
                Draw.Wrap(g, s.Text, Theme.Label, new Rectangle(x + Theme.S(4), Dot + Theme.S(6), c - Theme.S(8), Height), Ink(s), TextFormatFlags.HorizontalCenter);
            }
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
        string emptyTitle, emptyText;
        // Ohne eigene Angabe aus Texts
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string EmptyTitle { get { return emptyTitle ?? Texts.Get("emptyTitle"); } set { emptyTitle = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string EmptyText { get { return emptyText ?? Texts.Get("emptyText"); } set { emptyText = value; Invalidate(); } }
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
            if (disposing)
            {
                Motion.Stop(this); Motion.Stop(scrollKey); Motion.Stop(barKey);
                foreach (var row in rows) { Motion.Stop(row); Motion.Stop(row.Cells); }
            }
            base.Dispose(disposing);
        }
        int TopY { get { return Ring + Theme.S(8); } }
        int BodyY { get { return TopY + HeadH; } }
        int BodyH { get { return Height - BodyY - Ring - Theme.S(8); } }
        double Max { get { return Math.Max(0, view.Count * RowH - BodyH); } }

        public void AddColumn(string title, double width, bool badge, bool number) { columns.Add(new Column { Title = title, Width = width, Badge = badge, Number = number }); widths = null; Invalidate(); }
        public void SetColumn(int index, string title) { if (columns[index].Title == title) return; columns[index].Title = title; widths = null; Invalidate(); }
        public void AddRow(string tone, params string[] cells) { rows.Add(new Row { Tone = tone, Cells = cells }); widths = null; Apply(); }
        public int Count { get { return view.Count; } }
        public string SelectedName { get { return selected == null ? "" : selected.Cells[0]; } }

        // Neue Zeile oben, sie leuchtet kurz auf
        public void Prepend(string tone, params string[] cells)
        {
            var r = new Row { Tone = tone, Cells = cells };
            sortBy = -1;   // sonst stünde die neue Zeile nicht oben
            rows.Insert(0, r); widths = null; Apply(); ScrollTo(0);
            Motion.Run(this, r, Theme.Loop, Theme.Standard, t => { r.Glow = 1 - t; Invalidate(); });
        }
        // Zeile mit diesem Namen (erste Zelle) ersetzen, die Auswahl bleibt
        public bool UpdateRow(string name, string tone, params string[] cells)
        {
            var r = rows.Find(x => x.Cells[0] == name);
            if (r == null) return false;
            bool same = r.Tone == tone && r.Cells.Length == cells.Length;
            for (int i = 0; same && i < cells.Length; i++) same = r.Cells[i] == cells[i];
            if (same) return true;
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
            Motion.Run(this, scrollKey, Theme.Slow, Theme.EaseEnter, t => { scroll = Motion.Mix(from, scrollTo, t); HoverAt(Hovered ? PointToClient(MousePosition) : new Point(-1, -1)); Invalidate(); });
        }
        protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); if (Max > 0) ScrollTo(scrollTo - e.Delta / 120.0 * SystemInformation.MouseWheelScrollLines * RowH * .6); var h = e as HandledMouseEventArgs; if (h != null && Max > 0) h.Handled = true; }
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
            Motion.Run(this, barKey, Theme.Fast, Theme.Standard, t => { bar = Motion.Mix(from, on ? 1 : 0, t); Invalidate(); });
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
            Motion.Run(this, r.Cells, Theme.Fast, Theme.Standard, t => { r.Heat = Motion.Mix(from, to, t); Invalidate(); });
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
        protected override bool IsInputKey(Keys k) { return k >= Keys.PageUp && k <= Keys.Home || k == Keys.Up || k == Keys.Down || base.IsInputKey(k); }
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
