// Gibt den Ordnern auf dem Desktop ein einheitliches Symbol in den Farben des Wallpapers und nimmt es wieder zurück.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using C3Ui;

static class Folders
{
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern void SHChangeNotify(int what, int flags, string a, string b);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct Settings
    {
        public int Size, Mask; public IntPtr View; public string Template; public int TemplateSize; public string TemplateVersion, Tip; public int TipSize;
        public IntPtr Class; public int Flags; public string Icon; public int IconSize, Index; public string Logo; public int LogoSize;
    }
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern int SHGetSetFolderCustomSettings(ref Settings s, string path, int mode);

    // Trägt das Symbol über die Shell ein oder aus. Nur so erneuert der Explorer, was er sich zum Ordner gemerkt hat.
    static void Shell(string path, string icon)
    {
        var s = new Settings { Mask = 0x10, Icon = icon };
        s.Size = Marshal.SizeOf(typeof(Settings));
        SHGetSetFolderCustomSettings(ref s, path, 2);
    }

    [ComImport, Guid("000214F9-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IShellLink
    {
        void GetPath(); void GetIDList(); void SetIDList(); void GetDescription(); void SetDescription(); void GetWorkingDirectory(); void SetWorkingDirectory();
        void GetArguments(); void SetArguments(); void GetHotkey(); void SetHotkey(); void GetShowCmd(); void SetShowCmd();
        void GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder file, int size, out int index);
        void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string file, int index);
    }

    const string Mark = "[C3-Wallpaper]";
    static readonly string Here = AppDomain.CurrentDomain.BaseDirectory;
    static readonly string Icon = Path.Combine(Here, "ordner.ico"), Links = Path.Combine(Here, "ordner-verknuepfungen.txt");
    public static string Desktop { get { return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory); } }

    // Kann beliebig oft laufen. Schon eingefärbte Ordner bleiben unberührt. Liefert die Ordner, bei denen es nicht ging.
    public static List<string> Set(string place, bool on, bool all)
    {
        if (on && !File.Exists(Icon)) Draw(Icon);
        var failed = new List<string>();
        foreach (var d in new DirectoryInfo(place).GetDirectories())
        {
            if ((d.Attributes & (FileAttributes.Hidden | FileAttributes.ReparsePoint)) != 0) continue;
            // Ein neuer Ordner wird meist gerade noch benannt
            if (!all && DateTime.UtcNow - d.CreationTimeUtc < TimeSpan.FromSeconds(20)) continue;
            try { if (on) Paint(d); else Clear(d); }
            catch (Exception e) { if (!(e is IOException || e is UnauthorizedAccessException)) throw; failed.Add(d.Name); }
        }
        foreach (var f in new DirectoryInfo(place).GetFiles("*.lnk"))
        {
            try { Link(f, on); }
            catch (Exception e) { if (!(e is IOException || e is UnauthorizedAccessException || e is COMException)) throw; failed.Add(Path.GetFileNameWithoutExtension(f.Name)); }
        }
        if (told.Count > 0)
        {
            // Der Explorer verpasst einzelne Meldungen, wenn viele auf einmal kommen
            var again = told.ToArray(); told.Clear();
            new System.Threading.Thread(() =>
            {
                for (int i = 0; i < 2; i++)
                {
                    System.Threading.Thread.Sleep(1000 + 1500 * i);
                    foreach (string path in again) SHChangeNotify(0x2000, 0x1005, path, null);
                }
            }).Start();
        }
        return failed;
    }

    static string Text(byte[] b)
    {
        if (b.Length > 1 && b[0] == 0xFF && b[1] == 0xFE) return Encoding.Unicode.GetString(b, 2, b.Length - 2);
        if (b.Length > 2 && b[0] == 0xEF && b[1] == 0xBB && b[2] == 0xBF) return Encoding.UTF8.GetString(b, 3, b.Length - 3);
        return Encoding.Default.GetString(b);
    }

    // Die bisherige desktop.ini steht vollständig in der neuen. So wandert der Rückweg mit, auch wenn der Ordner umbenannt wird.
    static void Paint(DirectoryInfo d)
    {
        string file = Path.Combine(d.FullName, "desktop.ini");
        byte[] old = File.Exists(file) ? File.ReadAllBytes(file) : null;
        var lines = old == null ? new List<string>() : Text(old).Split('\n').Select(l => l.TrimEnd('\r')).ToList();
        string kept = null, guard = null;
        if (lines.Contains(Mark))
        {
            if (lines.Contains("IconResource=" + Icon + ",0")) return;
            kept = Value(lines, "Attribute"); guard = Value(lines, "Schreibschutz");
            old = Before(lines, "Vorher"); lines = old == null ? new List<string>() : Text(old).Split('\n').Select(l => l.TrimEnd('\r')).ToList();
        }
        bool locked = (d.Attributes & FileAttributes.ReadOnly) != 0;
        string attributes = kept != null ? kept : old == null ? "" : ((int)File.GetAttributes(file)).ToString();
        lines.RemoveAll(l => l.StartsWith("IconResource=", StringComparison.OrdinalIgnoreCase) || l.StartsWith("IconFile=", StringComparison.OrdinalIgnoreCase) || l.StartsWith("IconIndex=", StringComparison.OrdinalIgnoreCase));
        int at = lines.FindIndex(l => l.Trim().Equals("[.ShellClassInfo]", StringComparison.OrdinalIgnoreCase));
        if (at < 0) { lines.Insert(0, "[.ShellClassInfo]"); at = 0; }
        lines.Insert(at + 1, "IconResource=" + Icon + ",0");
        while (lines[lines.Count - 1] == "") lines.RemoveAt(lines.Count - 1);
        lines.AddRange(new[] { Mark, "Vorher=" + (old == null ? "" : Convert.ToBase64String(old)), "Attribute=" + attributes, "Schreibschutz=" + (guard ?? (locked ? "1" : "0")), "" });
        Write(file, Encoding.Unicode.GetPreamble().Concat(Encoding.Unicode.GetBytes(string.Join("\r\n", lines))).ToArray(), FileAttributes.Hidden | FileAttributes.System);
        d.Refresh();
        d.Attributes |= FileAttributes.ReadOnly;        // erst damit liest der Explorer die desktop.ini
        Shell(d.FullName, Icon);
        Tell(d.FullName);
    }

    static string Value(List<string> lines, string key) { string l = lines.LastOrDefault(x => x.StartsWith(key + "=")); return l == null ? "" : l.Substring(key.Length + 1); }
    static byte[] Before(List<string> lines, string key) { string v = Value(lines, key); return v == "" ? null : Convert.FromBase64String(v); }

    static void Clear(DirectoryInfo d)
    {
        string file = Path.Combine(d.FullName, "desktop.ini");
        if (!File.Exists(file)) return;
        var lines = Text(File.ReadAllBytes(file)).Split('\n').Select(l => l.TrimEnd('\r')).ToList();
        if (!lines.Contains(Mark)) return;
        byte[] old = Before(lines, "Vorher"); int attributes;
        Shell(d.FullName, null);
        if (old == null) { if (File.Exists(file)) File.SetAttributes(file, FileAttributes.Normal); File.Delete(file); }
        else Write(file, old, int.TryParse(Value(lines, "Attribute"), out attributes) ? (FileAttributes)attributes : FileAttributes.Hidden | FileAttributes.System);
        d.Refresh();
        if (Value(lines, "Schreibschutz") != "1") d.Attributes &= ~FileAttributes.ReadOnly;
        Tell(d.FullName);
    }

    static void Write(string file, byte[] data, FileAttributes attributes)
    {
        if (File.Exists(file)) File.SetAttributes(file, FileAttributes.Normal);
        File.WriteAllBytes(file, data);
        File.SetAttributes(file, attributes);
    }

    static readonly List<string> told = new List<string>();
    static void Tell(string path) { told.Add(path); SHChangeNotify(0x2000, 0x1005, path, null); }

    // Verknüpfungen, die auf einen Ordner zeigen. Das steht in der Datei selbst, das Ziel muss nicht erreichbar sein.
    static void Link(FileInfo f, bool on)
    {
        var head = new byte[0x4C];
        using (var s = f.OpenRead()) if (s.Read(head, 0, head.Length) < head.Length) return;
        if ((BitConverter.ToInt32(head, 0x18) & 0x10) == 0) return;
        var link = (IShellLink)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("00021401-0000-0000-C000-000000000046")));
        var disk = (System.Runtime.InteropServices.ComTypes.IPersistFile)link;
        disk.Load(f.FullName, 2);
        var icon = new StringBuilder(1024); int index;
        link.GetIconLocation(icon, icon.Capacity, out index);
        bool ours = icon.ToString().Equals(Icon, StringComparison.OrdinalIgnoreCase);
        if (ours == on) return;
        var known = File.Exists(Links) ? File.ReadAllLines(Links, Encoding.UTF8).Select(l => l.Split('\t')).Where(p => p.Length == 3).ToList() : new List<string[]>();
        var before = known.FirstOrDefault(p => p[0] == f.FullName);
        known.RemoveAll(p => p[0] == f.FullName);
        if (on) { known.Add(new[] { f.FullName, icon.ToString(), index.ToString() }); File.WriteAllLines(Links, known.Select(p => string.Join("\t", p)), Encoding.UTF8); }
        link.SetIconLocation(on ? Icon : before == null ? "" : before[1], on || before == null ? 0 : int.Parse(before[2]));
        disk.Save(f.FullName, true);
        if (!on) File.WriteAllLines(Links, known.Select(p => string.Join("\t", p)), Encoding.UTF8);
        Tell(f.FullName);
    }

    // Ordnersymbol in allen Größen, gezeichnet aus den Markenfarben
    public static void Draw(string file)
    {
        var sizes = new[] { 16, 20, 24, 32, 40, 48, 64, 96, 128, 256 };
        var images = sizes.Select(Image).ToList();
        using (var w = new BinaryWriter(File.Create(file)))
        {
            w.Write((short)0); w.Write((short)1); w.Write((short)sizes.Length);
            int at = 6 + 16 * sizes.Length;
            for (int i = 0; i < sizes.Length; i++)
            {
                w.Write((byte)sizes[i]); w.Write((byte)sizes[i]); w.Write((short)0); w.Write((short)1); w.Write((short)32); w.Write(images[i].Length); w.Write(at);
                at += images[i].Length;
            }
            foreach (var i in images) w.Write(i);
        }
    }

    static Color Mix(Color a, Color b, double t) { return Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t)); }

    static GraphicsPath Round(float l, float t, float r, float b, float c)
    {
        var p = new GraphicsPath(); c *= 2;
        p.AddArc(l, t, c, c, 180, 90); p.AddArc(r - c, t, c, c, 270, 90); p.AddArc(r - c, b - c, c, c, 0, 90); p.AddArc(l, b - c, c, c, 90, 90);
        p.CloseFigure();
        return p;
    }

    static byte[] Image(int size)
    {
        var brand = (IDictionary)((IDictionary)C3Theme.Create()["Color"])["Brand"];
        Color teal = (Color)brand["Teal"], deep = (Color)brand["Deep"], ice = (Color)brand["Ice"];
        // Vierfach größer zeichnen und verkleinern. Die Kanten liegen auf ganzen Bildpunkten der Zielgröße.
        const int over = 4;
        Func<double, float> on = v => (float)(Math.Round(v * size / 64) * over);
        float line = Math.Max(1, (float)Math.Round(size / 64.0)) * over, corner = size * over * 4.5f / 64;
        using (var big = new Bitmap(size * over, size * over, PixelFormat.Format32bppPArgb))
        using (var small = new Bitmap(size, size, PixelFormat.Format32bppArgb))
        {
            float l = on(4), r = on(60), top = on(10), back = on(16), front = on(22), bottom = on(54);
            using (var g = Graphics.FromImage(big))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.Half;
                using (var dark = new SolidBrush(Mix(teal, deep, .48)))
                {
                    // Rückseite mit Lasche
                    using (var p = Round(l, top, on(28), bottom, corner)) g.FillPath(dark, p);
                    using (var p = Round(l, back, r, bottom, corner)) g.FillPath(dark, p);
                    g.FillPolygon(dark, new[] { new PointF(on(28) - corner, top), new PointF(on(28), top + corner * .4f), new PointF(on(28) + (back - top), back + 1), new PointF(on(28) - corner, back + 1) });
                }
                var area = new RectangleF(l, front - 1, r - l, bottom - front + 2);
                using (var face = new LinearGradientBrush(area, Mix(teal, ice, .22), Mix(teal, deep, .20), 90f))
                using (var p = Round(l, front, r, bottom, corner)) g.FillPath(face, p);
                // Lichtkante oben auf der Vorderseite
                using (var clip = Round(l, front, r, bottom, corner))
                using (var light = new SolidBrush(Color.FromArgb(150, ice))) { g.SetClip(clip); g.FillRectangle(light, l, front, r - l, line); }
            }
            // Mittelwert je Bildpunkt, damit gerade Kanten scharf bleiben
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                int alpha = 0, red = 0, green = 0, blue = 0;
                for (int i = 0; i < over * over; i++)
                {
                    var c = big.GetPixel(x * over + i % over, y * over + i / over);
                    alpha += c.A; red += c.R * c.A; green += c.G * c.A; blue += c.B * c.A;
                }
                if (alpha > 0) small.SetPixel(x, y, Color.FromArgb(alpha / (over * over), red / alpha, green / alpha, blue / alpha));
            }
            if (size == 256) using (var m = new MemoryStream()) { small.Save(m, ImageFormat.Png); return m.ToArray(); }
            // Kleinere Größen unkomprimiert, das lesen alle Stellen in Windows
            using (var m = new MemoryStream())
            using (var w = new BinaryWriter(m))
            {
                w.Write(40); w.Write(size); w.Write(size * 2); w.Write((short)1); w.Write((short)32); w.Write(new byte[24]);
                for (int y = size - 1; y >= 0; y--) for (int x = 0; x < size; x++) w.Write(small.GetPixel(x, y).ToArgb());
                w.Write(new byte[(size + 31) / 32 * 4 * size]);
                return m.ToArray();
            }
        }
    }
}
