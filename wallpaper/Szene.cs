// Zeichnet das Wallpaper mit OpenGL. Kennt weder Desktop noch Einstellungen.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C3Ui;

static class GL
{
    [StructLayout(LayoutKind.Sequential)]
    struct Pfd
    {
        public short Size, Version; public int Flags; public byte Type, ColorBits;
        public byte R, Rs, G, Gs, B, Bs, A, As, Accum, Ar, Ag, Ab, Aa, Depth, Stencil, Aux, Layer, Reserved;
        public int LayerMask, VisibleMask, DamageMask;
    }
    [DllImport("gdi32.dll")] static extern int ChoosePixelFormat(IntPtr dc, ref Pfd p);
    [DllImport("gdi32.dll")] static extern bool SetPixelFormat(IntPtr dc, int format, ref Pfd p);
    [DllImport("gdi32.dll")] public static extern bool SwapBuffers(IntPtr dc);
    [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr h);
    [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr h, IntPtr dc);
    [DllImport("opengl32.dll")] static extern IntPtr wglCreateContext(IntPtr dc);
    [DllImport("opengl32.dll")] static extern bool wglMakeCurrent(IntPtr dc, IntPtr rc);
    [DllImport("opengl32.dll")] static extern bool wglDeleteContext(IntPtr rc);
    [DllImport("opengl32.dll")] static extern IntPtr wglGetProcAddress(string name);
    [DllImport("opengl32.dll")] public static extern void glViewport(int x, int y, int w, int h);
    [DllImport("opengl32.dll")] public static extern void glBegin(int mode);
    [DllImport("opengl32.dll")] public static extern void glEnd();
    [DllImport("opengl32.dll")] public static extern void glVertex2f(float x, float y);
    [DllImport("opengl32.dll")] public static extern void glGenTextures(int n, out int id);
    [DllImport("opengl32.dll")] public static extern void glDeleteTextures(int n, ref int id);
    [DllImport("opengl32.dll")] public static extern void glBindTexture(int target, int id);
    [DllImport("opengl32.dll")] public static extern void glTexParameteri(int target, int name, int value);
    [DllImport("opengl32.dll")] public static extern void glTexImage2D(int target, int level, int inner, int w, int h, int border, int format, int type, IntPtr data);
    [DllImport("opengl32.dll")] public static extern void glReadPixels(int x, int y, int w, int h, int format, int type, IntPtr data);
    [DllImport("opengl32.dll")] public static extern int glGetError();

    public delegate int IntInt(int a);
    public delegate int IntVoid();
    public delegate void VoidInt(int a);
    public delegate void VoidIntInt(int a, int b);
    public delegate void Source(int shader, int count, string[] text, int[] length);
    public delegate void Get(int id, int what, out int value);
    public delegate void Log(int id, int size, out int length, byte[] text);
    public delegate int Locate(int program, string name);
    public delegate void U1i(int l, int a);
    public delegate void U1f(int l, float a);
    public delegate void U3f(int l, float a, float b, float c);
    public delegate void U4i(int l, int a, int b, int c, int d);
    public delegate void U4f(int l, float a, float b, float c, float d);
    public delegate void U2fv(int l, int count, float[] v);
    public delegate void Gen(int n, out int id);
    public delegate void Del(int n, ref int id);
    public delegate void Attach(int target, int point, int kind, int texture, int level);

    public static IntInt CreateShader, SwapInterval, CheckFramebuffer;
    public static IntVoid CreateProgram;
    public static VoidInt CompileShader, LinkProgram, UseProgram, ActiveTexture;
    public static VoidIntInt AttachShader, BindFramebuffer;
    public static Source ShaderSource;
    public static Get GetShader, GetProgram;
    public static Log ShaderLog, ProgramLog;
    public static Locate Uniform;
    public static U1i Set1i; public static U1f Set1f; public static U3f Set3f; public static U4f Set4f; public static U4i Set4i; public static U2fv Set2fv;
    public static Gen GenFramebuffers; public static Del DeleteFramebuffers;
    public static Attach FramebufferTexture;

    static T Load<T>(string name) where T : class
    {
        IntPtr p = wglGetProcAddress(name);
        if (p.ToInt64() >= -1 && p.ToInt64() <= 3) throw new InvalidOperationException("Der Grafiktreiber kann " + name + " nicht.");
        return (T)(object)Marshal.GetDelegateForFunctionPointer(p, typeof(T));
    }

    public static IntPtr Open(IntPtr dc)
    {
        var p = new Pfd { Size = (short)Marshal.SizeOf(typeof(Pfd)), Version = 1, Flags = 4 | 32 | 1, ColorBits = 32 };   // Fenster, OpenGL, doppelt gepuffert
        int f = ChoosePixelFormat(dc, ref p);
        IntPtr rc = f != 0 && SetPixelFormat(dc, f, ref p) ? wglCreateContext(dc) : IntPtr.Zero;
        if (rc == IntPtr.Zero || !wglMakeCurrent(dc, rc)) throw new InvalidOperationException("OpenGL lässt sich nicht starten.");
        CreateShader = Load<IntInt>("glCreateShader"); CreateProgram = Load<IntVoid>("glCreateProgram");
        CompileShader = Load<VoidInt>("glCompileShader"); LinkProgram = Load<VoidInt>("glLinkProgram");
        UseProgram = Load<VoidInt>("glUseProgram"); ActiveTexture = Load<VoidInt>("glActiveTexture");
        AttachShader = Load<VoidIntInt>("glAttachShader"); BindFramebuffer = Load<VoidIntInt>("glBindFramebuffer");
        ShaderSource = Load<Source>("glShaderSource"); GetShader = Load<Get>("glGetShaderiv"); GetProgram = Load<Get>("glGetProgramiv");
        ShaderLog = Load<Log>("glGetShaderInfoLog"); ProgramLog = Load<Log>("glGetProgramInfoLog");
        Uniform = Load<Locate>("glGetUniformLocation");
        Set1i = Load<U1i>("glUniform1i"); Set1f = Load<U1f>("glUniform1f"); Set3f = Load<U3f>("glUniform3f");
        Set4f = Load<U4f>("glUniform4f"); Set4i = Load<U4i>("glUniform4i"); Set2fv = Load<U2fv>("glUniform2fv");
        GenFramebuffers = Load<Gen>("glGenFramebuffers"); DeleteFramebuffers = Load<Del>("glDeleteFramebuffers");
        CheckFramebuffer = Load<IntInt>("glCheckFramebufferStatus"); FramebufferTexture = Load<Attach>("glFramebufferTexture2D");
        SwapInterval = Load<IntInt>("wglSwapIntervalEXT");
        return rc;
    }

    public static void Close(IntPtr rc) { wglMakeCurrent(IntPtr.Zero, IntPtr.Zero); wglDeleteContext(rc); }

    public static int Program(string fragment)
    {
        int p = CreateProgram();
        foreach (var part in new[] { new KeyValuePair<int, string>(0x8B31, "#version 130\nvoid main() { gl_Position = gl_Vertex; }"), new KeyValuePair<int, string>(0x8B30, fragment) })
        {
            int s = CreateShader(part.Key), ok, n; var log = new byte[4096];
            ShaderSource(s, 1, new[] { part.Value }, null); CompileShader(s); GetShader(s, 0x8B81, out ok);
            if (ok == 0) { ShaderLog(s, log.Length, out n, log); throw new InvalidOperationException(System.Text.Encoding.ASCII.GetString(log, 0, n)); }
            AttachShader(p, s);
        }
        int linked; LinkProgram(p); GetProgram(p, 0x8B82, out linked);
        if (linked == 0) throw new InvalidOperationException("Die Szene lässt sich nicht verbinden.");
        return p;
    }

    public static int Texture(int inner, int w, int h, int format, int type, IntPtr data, int filter)
    {
        int id; glGenTextures(1, out id); glBindTexture(0x0DE1, id);
        glTexParameteri(0x0DE1, 0x2801, filter); glTexParameteri(0x0DE1, 0x2800, filter);
        glTexParameteri(0x0DE1, 0x2802, 0x812F); glTexParameteri(0x0DE1, 0x2803, 0x812F);
        glTexImage2D(0x0DE1, 0, inner, w, h, 0, format, type, data);
        return id;
    }

    public static int Target(int texture)
    {
        int id; GenFramebuffers(1, out id); BindFramebuffer(0x8D40, id);
        FramebufferTexture(0x8D40, 0x8CE0, 0x0DE1, texture, 0);
        if (CheckFramebuffer(0x8D40) != 0x8CD5) throw new InvalidOperationException("Der Zwischenspeicher der Grafikkarte fehlt.");
        return id;
    }

    public static void Fill() { glBegin(4); glVertex2f(-1, -1); glVertex2f(3, -1); glVertex2f(-1, 3); glEnd(); }
}

// Ein Kontext je Fenster. Alle Aufrufe kommen aus demselben Thread.
sealed class Scene : IDisposable
{
    // Lage und Größe wie in scripts/build-wallpapers.py, Bezug 3840 x 2160
    const float Mark = 900, Word = 620, Gap = 40, CenterPlain = .5f, CenterWord = .44f;
    static readonly Rectangle WordCrop = new Rectangle(200, 955, 854, 127);
    const float Glass = 16;             // Radius der Glasflächen, radius.lg
    const int VeilScale = 6;            // die Schleier sind weich, wenige Punkte genügen

    // Umlaufzeit in Sekunden und Radius der vier Bahnen. Die Zeiten teilen sich nicht, das Bild wiederholt sich praktisch nie.
    static readonly double[] Orbit = { 641, 743, 857, 977 };
    const double Radius = 2.6;
    static readonly double[] Pulse = { 7.1, 8.3, 9.7, 11.3 };   // Sekunden, die ein Signal für 1150 Punkte braucht

    sealed class View { public Rectangle Area; public int Veil, Target, Board, Near, Far, Plates; public int[] Still = new int[3]; public Size NearCell, FarCell; public float Unit, CenterY; }

    readonly IntPtr window, dc, rc;
    readonly int soft, still, light, code;
    int full;                           // das gewählte Motiv, light oder code
    readonly List<View> views = new List<View>();
    int height;

    public Scene(IntPtr window)
    {
        this.window = window;
        dc = GL.GetDC(window);
        rc = GL.Open(dc);
        GL.SwapInterval(0);             // den Takt gibt DwmFlush vor
        string text;
        using (var r = new StreamReader(Resource("szene.glsl"))) text = r.ReadToEnd();
        soft = GL.Program(text.Replace("#version 130", "#version 130\n#define PASS 0"));
        still = GL.Program(text.Replace("#version 130", "#version 130\n#define PASS 1"));
        light = GL.Program(text.Replace("#version 130", "#version 130\n#define PASS 2\n#define CODE 0"));
        code = GL.Program(text.Replace("#version 130", "#version 130\n#define PASS 2\n#define CODE 1"));
        var brand = (IDictionary)((IDictionary)C3Theme.Create()["Color"])["Brand"];
        var accent = (IDictionary)((IDictionary)C3Theme.Create()["Color"])["Accent"];
        foreach (int p in new[] { still, light, code })
        {
            GL.UseProgram(p);
            SetColor(p, "deep", (Color)brand["Deep"]); SetColor(p, "glow", (Color)brand["Glow"]);
            SetColor(p, "green", (Color)brand["Green"]); SetColor(p, "ice", (Color)brand["Ice"]);
            SetColor(p, "panel", (Color)((IDictionary)((IDictionary)C3Theme.Create()["Color"])["Glass"])["Panel"]);
            SetColor(p, "teal", (Color)brand["Teal"]); SetColor(p, "accent", (Color)accent["Default"]);
        }
        string[] names = { "veil", "logo", "ground", "grain", "board", "nearSigns", "farSigns", "plates" };
        foreach (int p in new[] { light, code })
        {
            GL.UseProgram(p);
            for (int i = 0; i < names.Length; i++) GL.Set1i(GL.Uniform(p, names[i]), i);
        }
        GL.UseProgram(still);
        GL.Set1i(GL.Uniform(still, "mark"), 0); GL.Set1i(GL.Uniform(still, "word"), 1);
    }

    static Stream Resource(string name) { return Assembly.GetExecutingAssembly().GetManifestResourceStream(name); }
    static void SetColor(int program, string name, Color c) { GL.Set3f(GL.Uniform(program, name), c.R / 255f, c.G / 255f, c.B / 255f); }

    // Monitore relativ zum Fenster, y von oben
    public void Layout(IList<Rectangle> areas, int height, bool word, bool rain, IList<Rectangle> groups)
    {
        Clear();
        full = rain ? code : light;
        this.height = height;
        foreach (var a in areas)
        {
            var v = new View { Area = a };
            float scale = Math.Min(a.Width / 3840f, a.Height / 2160f), center = word ? CenterWord : CenterPlain, cy = a.Height * center;
            int size = (int)Math.Round(Mark * scale), mark = Art("mark.jpg", Rectangle.Empty, size, size), text = 0;
            GL.UseProgram(still);
            Box("area", 0, 0, a.Width, a.Height);
            GL.Set1f(GL.Uniform(still, "centerY"), center);
            Box("markBox", (a.Width - size) / 2, (int)(cy - size / 2f), size, size);
            Box("wordBox", 0, 0, 0, 0);
            if (word)
            {
                int w = (int)Math.Round(Word * scale), h = (int)Math.Round((double)WordCrop.Height * w / WordCrop.Width);
                text = Art("logo.png", WordCrop, w, h);
                Box("wordBox", (a.Width - w) / 2, (int)(cy + size / 2f + Gap * scale), w, h);
            }
            for (int i = 0; i < 3; i++)
            {
                v.Still[i] = GL.Texture(0x881A, a.Width, a.Height, 0x1908, 0x1406, IntPtr.Zero, 0x2600);
                int target = GL.Target(v.Still[i]);
                GL.glViewport(0, 0, a.Width, a.Height);
                GL.ActiveTexture(0x84C1); GL.glBindTexture(0x0DE1, text);
                GL.ActiveTexture(0x84C0); GL.glBindTexture(0x0DE1, mark);
                GL.Set1i(GL.Uniform(still, "layer"), i);
                GL.Fill();
                GL.DeleteFramebuffers(1, ref target);
            }
            GL.glDeleteTextures(1, ref mark);
            if (text != 0) GL.glDeleteTextures(1, ref text);
            v.Veil = GL.Texture(0x881A, Math.Max(1, a.Width / VeilScale), Math.Max(1, a.Height / VeilScale), 0x1908, 0x1406, IntPtr.Zero, 0x2601);
            v.Target = GL.Target(v.Veil);
            v.CenterY = center;
            v.Unit = Math.Min(a.Width / 1920f, a.Height / 1080f);
            if (rain)
            {
                v.NearCell = Cell(13, 21, v.Unit); v.FarCell = Cell(8, 13, v.Unit);
                v.Near = Glyphs.Texture(v.NearCell.Width, v.NearCell.Height); v.Far = Glyphs.Texture(v.FarCell.Width, v.FarCell.Height);
            }
            views.Add(v);
        }
        Groups(groups);
    }

    // Symbolgruppen übernehmen, relativ zum Fenster. Nur was von ihnen abhängt, entsteht neu.
    public void Groups(IList<Rectangle> groups)
    {
        foreach (var v in views)
        {
            var fit = global::Plates.Fit(groups, v.Area, v.Area.Height * v.CenterY, v.Unit);
            if (v.Plates != 0) GL.glDeleteTextures(1, ref v.Plates);
            v.Plates = global::Plates.Texture(v.Area.Width, v.Area.Height, fit, (full == code ? global::Board.Corner : Glass) * v.Unit, full == code);
            if (full != code) continue;
            if (v.Board != 0) GL.glDeleteTextures(1, ref v.Board);
            v.Board = global::Board.Texture(v.Area.Width, v.Area.Height, v.Area.Height * v.CenterY, fit);
        }
    }

    static Size Cell(float w, float h, float unit) { return new Size(Math.Max(5, (int)Math.Round(w * unit)), Math.Max(8, (int)Math.Round(h * unit))); }

    // Logo einmal in der Zielgröße rechnen, danach Punkt für Punkt anzeigen
    static int Art(string name, Rectangle crop, int w, int h)
    {
        w = Math.Max(1, w); h = Math.Max(1, h);
        using (var s = Resource(name))
        using (var src = new Bitmap(s))
        using (var b = new Bitmap(w, h, PixelFormat.Format32bppRgb))
        {
            if (crop.IsEmpty) crop = new Rectangle(0, 0, src.Width, src.Height);
            using (var g = Graphics.FromImage(b))
            using (var wrap = new ImageAttributes())
            {
                wrap.SetWrapMode(WrapMode.TileFlipXY);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(src, new Rectangle(0, 0, w, h), crop.X, crop.Y, crop.Width, crop.Height, GraphicsUnit.Pixel, wrap);
            }
            var d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppRgb);
            try { return GL.Texture(0x8058, w, h, 0x80E1, 0x1401, d.Scan0, 0x2600); } finally { b.UnlockBits(d); }
        }
    }

    // time in Sekunden, mouse relativ zum Fenster, light von 0 bis 1
    public void Draw(int target, double time, PointF mouse, float light, float shown)
    {
        var drift = new float[8];
        for (int i = 0; i < 4; i++)
        {
            double a = 2 * Math.PI * (time / Orbit[i] + i * .27) * (i % 2 == 0 ? 1 : -1);
            drift[2 * i] = (float)(Radius * Math.Cos(a)); drift[2 * i + 1] = (float)(Radius * Math.Sin(a));
        }
        foreach (var v in views)
        {
            int vw = Math.Max(1, v.Area.Width / VeilScale), vh = Math.Max(1, v.Area.Height / VeilScale);
            GL.BindFramebuffer(0x8D40, v.Target);
            GL.glViewport(0, 0, vw, vh);
            GL.UseProgram(soft);
            GL.Set4f(GL.Uniform(soft, "area"), 0, 0, vw, vh);
            GL.Set2fv(GL.Uniform(soft, "drift"), 4, drift);
            GL.Fill();

            int y = height - v.Area.Bottom;
            GL.BindFramebuffer(0x8D40, target);
            GL.glViewport(v.Area.X, y, v.Area.Width, v.Area.Height);
            GL.UseProgram(full);
            GL.Set4f(GL.Uniform(full, "area"), v.Area.X, y, v.Area.Width, v.Area.Height);
            GL.Set3f(GL.Uniform(full, "mouse"), mouse.X - v.Area.X, mouse.Y - v.Area.Y, light);
            GL.Set1f(GL.Uniform(full, "shown"), shown);
            GL.ActiveTexture(0x84C7); GL.glBindTexture(0x0DE1, v.Plates);
            if (full == code)
            {
                GL.Set1f(GL.Uniform(code, "centerY"), v.CenterY); GL.Set1f(GL.Uniform(code, "unit"), v.Unit);
                GL.Set1f(GL.Uniform(code, "tick"), (float)(time % 65536));
                GL.Set4i(GL.Uniform(code, "cells"), v.NearCell.Width, v.NearCell.Height, v.FarCell.Width, v.FarCell.Height);
                for (int i = 0; i < 4; i++) GL.Set1f(GL.Uniform(code, "phase[" + i + "]"), (float)(time / Pulse[i] % 1024));
                GL.ActiveTexture(0x84C4); GL.glBindTexture(0x0DE1, v.Board);
                GL.ActiveTexture(0x84C5); GL.glBindTexture(0x0DE1, v.Near);
                GL.ActiveTexture(0x84C6); GL.glBindTexture(0x0DE1, v.Far);
            }
            for (int i = 0; i < 3; i++) { GL.ActiveTexture(0x84C1 + i); GL.glBindTexture(0x0DE1, v.Still[i]); }
            GL.ActiveTexture(0x84C0); GL.glBindTexture(0x0DE1, v.Veil);
            GL.Fill();
        }
    }

    void Box(string name, float x, float y, float w, float h) { GL.Set4f(GL.Uniform(still, name), x, y, w, h); }
    public void Show() { GL.SwapBuffers(dc); }

    void Clear()
    {
        foreach (var v in views)
        {
            GL.DeleteFramebuffers(1, ref v.Target); GL.glDeleteTextures(1, ref v.Veil);
            if (v.Plates != 0) GL.glDeleteTextures(1, ref v.Plates);
            if (v.Board != 0) { GL.glDeleteTextures(1, ref v.Board); GL.glDeleteTextures(1, ref v.Near); GL.glDeleteTextures(1, ref v.Far); }
            for (int i = 0; i < 3; i++) GL.glDeleteTextures(1, ref v.Still[i]);
        }
        views.Clear();
    }

    public void Dispose() { Clear(); GL.Close(rc); GL.ReleaseDC(window, dc); }

    // Einzelnes Bild ohne sichtbares Fenster, für das Standbild und zum Prüfen
    public static void Picture(string file, int w, int h, bool word, bool rain, IList<Rectangle> groups, double time, PointF mouse, float light)
    {
        var hidden = new NativeWindow();
        hidden.CreateHandle(new CreateParams { ClassStyle = 0x20, Width = 8, Height = 8, Style = unchecked((int)0x80000000) });
        try
        {
            using (var s = new Scene(hidden.Handle))
            using (var b = new Bitmap(w, h, PixelFormat.Format32bppRgb))
            {
                s.Layout(new[] { new Rectangle(0, 0, w, h) }, h, word, rain, groups);
                int tex = GL.Texture(0x8058, w, h, 0x80E1, 0x1401, IntPtr.Zero, 0x2600), target = GL.Target(tex);
                s.Draw(target, time, mouse, light, 1);
                var d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
                GL.glReadPixels(0, 0, w, h, 0x80E1, 0x1401, d.Scan0);
                b.UnlockBits(d);
                GL.DeleteFramebuffers(1, ref target); GL.glDeleteTextures(1, ref tex);
                b.RotateFlip(RotateFlipType.RotateNoneFlipY);
                using (var opaque = b.Clone(new Rectangle(0, 0, w, h), PixelFormat.Format24bppRgb)) opaque.Save(file, ImageFormat.Png);
            }
        }
        finally { hidden.DestroyHandle(); }
    }
}
