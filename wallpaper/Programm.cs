// C3-Wallpaper: animierter Desktophintergrund nach dem C3yPTaX Design System.
//
//   C3-Wallpaper.exe                starten, beim zweiten Aufruf die Einstellungen zeigen
//   C3-Wallpaper.exe --einrichten   Standbild und Autostart setzen, dann starten
//   C3-Wallpaper.exe --entfernen    beenden, Autostart löschen, vorherigen Hintergrund zurückholen
//   C3-Wallpaper.exe --ende         beenden
//   C3-Wallpaper.exe --bild datei breite höhe sekunde [x y]   ein Bild speichern, mit Lage der Maus
//   C3-Wallpaper.exe --symbole sichern|setzen datei           Lage der Desktopsymbole merken oder zurückholen
//   C3-Wallpaper.exe --ausrichten an|aus                      Flächen der Symbole ab dem nächsten Start selbst ausrichten
//   C3-Wallpaper.exe --ordner an|aus [pfad]                   Ordner auf dem Desktop oder unter pfad einfärben oder zurücksetzen
//   Am Ende jeweils möglich: --motiv licht oder --motiv code

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using C3Ui;
using Microsoft.Win32;

static class Store
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)] static extern bool SystemParametersInfo(int action, int p, string value, int flags);

    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run", Name = "C3-Wallpaper";
    static readonly string Folder = AppDomain.CurrentDomain.BaseDirectory;
    static readonly string Options = Path.Combine(Folder, "einstellungen.txt"), Before = Path.Combine(Folder, "vorher.txt");
    static readonly string Copy = Path.Combine(Folder, "vorher.png"), Still = Path.Combine(Folder, "standbild.png");

    public static bool Moving = true, Word = true, Code, Tidy, Tint, Snap;   // Snap: Raster des Explorers war vorher an

    public static void Load()
    {
        if (!File.Exists(Options)) return;
        string text = File.ReadAllText(Options);
        Moving = !text.Contains("bewegung=aus"); Word = !text.Contains("schriftzug=aus"); Code = text.Contains("motiv=code");
        Tidy = text.Contains("ausrichten=an"); Snap = text.Contains("raster=an"); Tint = text.Contains("ordner=an");
    }

    public static void Save() { File.WriteAllText(Options, "bewegung=" + (Moving ? "an" : "aus") + "\r\nschriftzug=" + (Word ? "an" : "aus") + "\r\nmotiv=" + (Code ? "code" : "licht")
        + "\r\nausrichten=" + (Tidy ? "an" : "aus") + "\r\nraster=" + (Snap ? "an" : "aus") + "\r\nordner=" + (Tint ? "an" : "aus") + "\r\n"); }

    // Ordner auf dem Desktop einfärben oder zurücksetzen
    public static List<string> SetTint(bool on)
    {
        Tint = on;
        Save();
        return Folders.Set(Folders.Desktop, on, true);
    }

    // Beim Einschalten die Lage der Symbole einmalig sichern, beim Ausschalten das Raster zurückgeben
    public static void SetTidy(bool on)
    {
        if (on == Tidy) return;
        string file = Path.Combine(Folder, "symbole-vorher.txt");
        if (on) { if (!File.Exists(file)) DesktopIcons.Save(file); Snap = DesktopIcons.Snap; }
        Tidy = on;
        Save();
    }

    public static bool Autostart
    {
        get { using (var k = Registry.CurrentUser.OpenSubKey(RunKey)) return k != null && k.GetValue(Name) != null; }
        set
        {
            using (var k = Registry.CurrentUser.CreateSubKey(RunKey))
                if (value) k.SetValue(Name, "\"" + Application.ExecutablePath + "\""); else k.DeleteValue(Name, false);
        }
    }

    // Vorherigen Hintergrund einmalig sichern. Fehlt die Bilddatei, hat Windows noch eine Kopie.
    static void Backup()
    {
        if (File.Exists(Before)) return;
        using (var k = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop"))
        {
            string file = (string)k.GetValue("WallPaper", "");
            string source = File.Exists(file) ? file : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Themes\TranscodedWallpaper");
            if (file != "" && File.Exists(source)) File.Copy(source, Copy, true);
            File.WriteAllText(Before, file);
        }
    }

    // Dasselbe Bild wie der Start der Bewegung. So ist beim Anmelden kein Wechsel zu sehen.
    public static void SetStill()
    {
        Backup();
        var s = Screen.PrimaryScreen.Bounds;
        Scene.Picture(Still, s.Width, s.Height, Word, Code, DesktopIcons.Groups(), 0, PointF.Empty, 0);
        Apply(Still);
    }

    public static void Restore()
    {
        if (!File.Exists(Before)) return;
        string file = File.ReadAllText(Before).Trim();
        Apply(File.Exists(file) ? file : File.Exists(Copy) ? Copy : "");
    }

    static void Apply(string file)
    {
        if (!SystemParametersInfo(20, 0, file, 3)) throw new System.ComponentModel.Win32Exception();
    }
}

sealed class Tray : ApplicationContext
{
    // Bildschirm aus und Fragen anderer Aufrufe
    sealed class Listener : NativeWindow
    {
        [DllImport("user32.dll")] static extern IntPtr RegisterPowerSettingNotification(IntPtr h, ref Guid id, int flags);
        public Action<bool> Screen = delegate { };
        public Listener()
        {
            CreateHandle(new CreateParams());
            var id = new Guid("6fe69556-704a-47a0-8f24-c28d936fda47");
            RegisterPowerSettingNotification(Handle, ref id, 0);
        }
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0218 && (int)m.WParam == 0x8013) Screen(Marshal.ReadInt32(m.LParam, 20) != 0);
            base.WndProc(ref m);
        }
    }

    readonly Desktop desktop = new Desktop();
    readonly C3Leiste.Taskbar taskbar = new C3Leiste.Taskbar();
    string taskbarError;
    readonly NotifyIcon icon = new NotifyIcon();
    readonly Listener listener = new Listener();
    readonly Control ui = new Control();
    readonly System.Windows.Forms.Timer folders = new System.Windows.Forms.Timer { Interval = 30000 };
    bool locked, dark;
    C3Window window;

    public Tray(EventWaitHandle show, EventWaitHandle end)
    {
        IntPtr made = ui.Handle;
        icon.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        icon.Text = "C3-Wallpaper"; icon.Visible = true;
        icon.MouseClick += delegate { Open(); };
        listener.Screen = on => { dark = !on; desktop.Away = dark || locked; };
        SystemEvents.SessionSwitch += Switched;
        ThreadPool.RegisterWaitForSingleObject(show, delegate { ui.BeginInvoke((Action)Open); }, null, -1, false);
        ThreadPool.RegisterWaitForSingleObject(end, delegate { ui.BeginInvoke((Action)ExitThread); }, null, -1, true);
        desktop.Moving = Store.Moving; desktop.Word = Store.Word; desktop.Code = Store.Code; desktop.Tidy = Store.Tidy;
        desktop.Start();
        // Neue Ordner bekommen das Symbol kurz nach dem Anlegen
        folders.Tick += delegate { if (Store.Tint && !desktop.Away) try { Folders.Set(Folders.Desktop, true, false); } catch (Exception) { } };
        folders.Start();
        try { taskbar.Start(); }
        catch (Exception e) { taskbarError = e.Message; }   // das Wallpaper läuft ohne die Leiste weiter
    }

    void Switched(object sender, SessionSwitchEventArgs e)
    {
        if (e.Reason == SessionSwitchReason.SessionLock) locked = true;
        if (e.Reason == SessionSwitchReason.SessionUnlock) locked = false;
        desktop.Away = dark || locked;
    }

    public void Open()
    {
        if (window != null) { window.Activate(); return; }
        window = Settings();
        window.FormClosed += delegate { window = null; };
        window.Show();
        window.Activate();
    }

    static int S(double px) { return Theme.S(px); }

    public C3Window Settings()
    {
        var form = new C3Window
        {
            Text = "C3-Wallpaper", ClientSize = new Size(S(400), S(636)), Icon = icon.Icon,
            FormBorderStyle = FormBorderStyle.FixedSingle, MaximizeBox = false
        };
        var card = new C3Card { Title = "Hintergrund" };
        card.SetBounds(S(16), S(16), S(368), S(208));
        form.Controls.Add(card);

        var motif = new C3Tabs { Style = C3TabStyle.Segment, AccessibleName = "Motiv" };
        motif.Add("Licht"); motif.Add("Code");
        if (Store.Code) motif.Select(1);
        int mw = motif.FitWidth();
        motif.Place(S(352) - mw, S(10), mw, S(28));   // size.control.sm
        motif.SelectedChanged += delegate
        {
            Store.Code = desktop.Code = motif.Selected == 1;
            desktop.Change();
            try { Store.Save(); Store.SetStill(); }
            catch (Exception e) { C3Toast.Show(form, "error", "Nicht gespeichert", e.Message); }
        };
        card.Controls.Add(motif);

        Row(form, card, 0, "Bewegung", Store.Moving, on => { Store.Moving = desktop.Moving = on; Store.Save(); });
        Row(form, card, 1, "Schriftzug", Store.Word, on => { Store.Word = desktop.Word = on; Store.Save(); desktop.Change(); Store.SetStill(); });
        Row(form, card, 2, "Symbole ausrichten", Store.Tidy, on =>
        {
            Store.SetTidy(on);
            desktop.Tidy = on;
            if (!on && Store.Snap) DesktopIcons.Snap = true;
            desktop.Change();
        });
        Row(form, card, 3, "Farbige Ordner", Store.Tint, on =>
        {
            var locked = Store.SetTint(on);
            if (locked.Count > 0) C3Toast.Show(form, "info", "Nicht alle Ordner geändert", "Gesperrt: " + string.Join(", ", locked));
        });
        form.Controls.Add(taskbar.Card(16, 236, 368));

        // Gilt für beides und steht deshalb unter den Karten
        Toggle(form, form, 32, 588, 180, "Mit Windows starten", Store.Autostart, on => Store.Autostart = on);

        var quit = new C3Button { Text = "Beenden" };
        int w = quit.FitWidth(Theme.ControlMd);
        quit.Place(S(384) - w, S(588), w, Theme.ControlMd);
        quit.Click += delegate { ExitThread(); };
        form.Controls.Add(quit);
        if (desktop.Error != null) form.Shown += delegate { C3Toast.Show(form, "error", "Bewegung nicht möglich", desktop.Error); };
        if (taskbarError != null) form.Shown += delegate { C3Toast.Show(form, "error", "Taskleiste nicht möglich", taskbarError); };
        return form;
    }

    static void Row(C3Window form, C3Card card, int index, string text, bool on, Action<bool> set)
    {
        int y = 48 + index * 40;
        if (index > 0) { var line = new C3Rule(); line.SetBounds(S(16), S(y - 4), S(336), S(1)); card.Controls.Add(line); }
        Toggle(form, card, 16, y, 336, text, on, set);
    }

    // Beschriftung links, Schalter rechts in der angegebenen Breite
    static void Toggle(C3Window form, Control parent, int x, int y, int width, string text, bool on, Action<bool> set)
    {
        var label = new C3Text { Text = text, Font = Theme.Body, Tone = "text" };
        label.SetBounds(S(x), S(y), S(width - 48), S(32));
        parent.Controls.Add(label);
        var sw = new C3Switch { AccessibleName = text, Checked = on };
        sw.Place(S(x + width - 40), S(y + 5), S(40), S(22));
        sw.CheckedChanged += delegate
        {
            try { set(sw.Checked); }
            catch (Exception e) { C3Toast.Show(form, "error", "Nicht gespeichert", e.Message); }
        };
        parent.Controls.Add(sw);
    }

    protected override void ExitThreadCore()
    {
        SystemEvents.SessionSwitch -= Switched;
        icon.Visible = false; icon.Dispose();
        folders.Dispose();
        taskbar.Stop();
        desktop.Stop();
        base.ExitThreadCore();
    }
}

static class Programm
{
    static double Number(string s) { return double.Parse(s, CultureInfo.InvariantCulture); }

    static void Stop()
    {
        EventWaitHandle end;
        if (EventWaitHandle.TryOpenExisting("C3-Wallpaper.Ende", out end)) using (end) end.Set();
        else C3Leiste.Taskbar.Restore();   // räumt nach einem Absturz auf
    }

    [STAThread]
    static int Main(string[] args)
    {
        Native.EnableDpi();
        Application.EnableVisualStyles();
        string what = args.Length > 0 ? args[0] : "";
        Store.Load();
        // --motiv licht oder --motiv code am Ende wählt das Motiv für diesen Aufruf
        if (args.Length > 1 && args[args.Length - 2] == "--motiv")
        {
            Store.Code = args[args.Length - 1] == "code";
            Array.Resize(ref args, args.Length - 2);
            if (args.Length == 0) what = "";
        }
        try
        {
            if (what == "--bild")
            {
                bool mouse = args.Length > 6;
                Scene.Picture(args[1], (int)Number(args[2]), (int)Number(args[3]), Store.Word, Store.Code, DesktopIcons.Groups(), Number(args[4]),
                    mouse ? new PointF((float)Number(args[5]), (float)Number(args[6])) : PointF.Empty, mouse ? 1 : 0);
                return 0;
            }
            if (what == "--symbole" && args.Length == 3)
            {
                if (args[1] == "sichern") DesktopIcons.Save(args[2]); else DesktopIcons.Restore(args[2]);
                return 0;
            }
            if (what == "--ordner" && args.Length >= 2)
            {
                if (args.Length == 2) Store.SetTint(args[1] == "an");
                else if (Folders.Set(args[2], args[1] == "an", true).Count > 0) return 1;
                return 0;
            }
            if (what == "--ausrichten" && args.Length == 2)
            {
                // Das laufende Programm übernimmt die Einstellung beim nächsten Start
                Store.SetTidy(args[1] == "an");
                if (!Store.Tidy && Store.Snap) DesktopIcons.Snap = true;
                return 0;
            }
            if (what == "--ende") { Stop(); return 0; }
            if (what == "--entfernen") { Stop(); Store.Autostart = false; Store.Restore(); if (Store.Tint) Store.SetTint(false); return 0; }
            if (what == "--einrichten") { Store.Save(); Store.SetStill(); Store.Autostart = true; }
        }
        catch (Exception e)
        {
            File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fehler.txt"), e.ToString());
            return 1;
        }

        bool mine, fresh;
        using (var only = new Mutex(true, "C3-Wallpaper.Aktiv", out mine))
        using (var show = new EventWaitHandle(false, EventResetMode.AutoReset, "C3-Wallpaper.Fenster", out fresh))
        {
            if (!mine) { show.Set(); return 0; }
            using (var end = new EventWaitHandle(false, EventResetMode.AutoReset, "C3-Wallpaper.Ende"))
            {
                Theme.Load(C3Theme.Create());
                Application.Run(new Tray(show, end));
            }
        }
        return 0;
    }
}
