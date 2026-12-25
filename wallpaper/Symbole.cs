// Liest und setzt die Lage der Desktopsymbole über die Schnittstelle des Explorers.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

static class DesktopIcons
{
    public sealed class Item { public string Name; public Point At; }

    [ComImport, Guid("85CB6900-4D95-11CF-960C-0080C7F4EE85"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
    interface IShellWindows
    {
        int Count { get; }
        void Item(); void NewEnum(); void Register(); void RegisterPending(); void Revoke(); void OnNavigate(); void OnActivated();
        [return: MarshalAs(UnmanagedType.IDispatch)]
        object FindWindowSW([In] ref object location, [In] ref object root, int type, out int window, int options);
    }
    [ComImport, Guid("6D5140C1-7436-11CE-8034-00AA006009FA"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IServiceProvider { [return: MarshalAs(UnmanagedType.IUnknown)] object QueryService([In] ref Guid service, [In] ref Guid type); }
    [ComImport, Guid("000214E2-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IShellBrowser
    {
        void GetWindow(); void ContextSensitiveHelp(); void InsertMenus(); void SetMenu(); void RemoveMenus(); void SetStatusText(); void EnableModeless();
        void TranslateAccelerator(); void BrowseObject(); void GetViewStateStream(); void GetControlWindow(); void SendControlMsg();
        [return: MarshalAs(UnmanagedType.IUnknown)] object QueryActiveShellView();
    }
    [ComImport, Guid("1AF3A467-214F-4298-908E-06B03E0B39F9"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IFolderView
    {
        void GetCurrentViewMode(); void SetCurrentViewMode();
        [return: MarshalAs(UnmanagedType.IUnknown)] object GetFolder([In] ref Guid type);
        IntPtr Item(int index);
        int ItemCount(int flags);
        void Items(); void GetSelectionMarkedItem(); void GetFocusedItem();
        Point GetItemPosition(IntPtr id);
        Point GetSpacing();
        void GetDefaultSpacing();
        [PreserveSig] int GetAutoArrange();
        void SelectItem();
        void SelectAndPositionItems(int count, [In, MarshalAs(UnmanagedType.LPArray)] IntPtr[] ids, [In, MarshalAs(UnmanagedType.LPArray)] Point[] places, int flags);
        void SetGroupBy(); void GetGroupBy(); void SetViewProperty(); void GetViewProperty(); void SetTileViewProperties(); void SetExtendedTileViewProperties(); void SetText();
        void SetCurrentFolderFlags(int mask, int flags);
        int GetCurrentFolderFlags();
    }
    [ComImport, Guid("43826D1E-E718-42EE-BC55-A1E261C37BFE"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IShellItem { void BindToHandler(); void GetParent(); IntPtr GetDisplayName(int kind); }

    [DllImport("shell32.dll", PreserveSig = false)]
    static extern void SHCreateItemWithParent(IntPtr parent, [MarshalAs(UnmanagedType.IUnknown)] object folder, IntPtr id, [In] ref Guid type, out IShellItem item);

    static IFolderView view;

    static IFolderView View()
    {
        if (view != null) return view;
        object shell = Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("9BA05972-F6A8-11CF-A442-00A0C90A8F39"))), here = 0, none = null;
        int window;
        var provider = (IServiceProvider)((IShellWindows)shell).FindWindowSW(ref here, ref none, 8, out window, 1);
        Guid top = new Guid("4C96BE40-915C-11CF-99D3-00AA004AE837"), browser = typeof(IShellBrowser).GUID;
        return view = (IFolderView)((IShellBrowser)provider.QueryService(ref top, ref browser)).QueryActiveShellView();
    }

    static string Name(object folder, IntPtr id)
    {
        IShellItem item; Guid type = typeof(IShellItem).GUID;
        SHCreateItemWithParent(IntPtr.Zero, folder, id, ref type, out item);
        IntPtr text = item.GetDisplayName(0);
        try { return Marshal.PtrToStringUni(text); } finally { Marshal.FreeCoTaskMem(text); }
    }

    // Rasterweite des Explorers
    public static Size Spacing() { var p = View().GetSpacing(); return new Size(p.X, p.Y); }
    public static bool Auto { get { return View().GetAutoArrange() == 0; } }

    public static List<Item> Read(bool names)
    {
        var list = new List<Item>();
        var v = View();
        Guid folderType = new Guid("000214E6-0000-0000-C000-000000000046");
        object folder = names ? v.GetFolder(ref folderType) : null;
        for (int i = 0, n = v.ItemCount(2); i < n; i++)
        {
            IntPtr id = v.Item(i);
            try { list.Add(new Item { At = v.GetItemPosition(id), Name = names ? Name(folder, id) : null }); } finally { Marshal.FreeCoTaskMem(id); }
        }
        return list;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string type, string title);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);

    // Benachbarte Symbole bilden eine Gruppe. Liefert je Gruppe die Fläche ihrer Rasterfelder, relativ zum Desktop.
    public static List<Rectangle> Groups()
    {
        var found = new List<Rectangle>();
        try
        {
            IntPtr host = FindWindowEx(IntPtr.Zero, IntPtr.Zero, "Progman", null), icons = FindWindowEx(host, IntPtr.Zero, "SHELLDLL_DefView", null);
            if (icons != IntPtr.Zero && !IsWindowVisible(FindWindowEx(icons, IntPtr.Zero, "SysListView32", null))) return found;   // Symbole ausgeblendet
            var cell = Spacing();
            var at = Read(false).Select(i => i.At).ToList();
            foreach (var g in Order.Groups(at, cell)) found.Add(g.Select(i => Order.Cell(at[i], cell)).Aggregate(Rectangle.Union));
            found.Sort((a, b) => a.Y != b.Y ? a.Y.CompareTo(b.Y) : a.X.CompareTo(b.X));
        }
        catch (Exception) { Forget(); found.Clear(); }
        return found;
    }

    // Am Raster ausrichten, wie im Menü des Desktops. Mit Raster lässt der Explorer nur feste Plätze zu.
    public static bool Snap
    {
        get { return (View().GetCurrentFolderFlags() & 4) != 0; }
        set { View().SetCurrentFolderFlags(4, value ? 4 : 0); }
    }

    static List<Point> tidy;         // Lage nach dem letzten Ausrichten

    // Flächen ausrichten, sobald sich etwas verschoben hat. areas: Arbeitsflächen, relativ zum Desktop.
    public static void Tidy(IList<Rectangle> areas, bool force)
    {
        var ids = new List<IntPtr>();
        try
        {
            if (Auto || GetAsyncKeyState(1) < 0) return;        // nicht mitten im Ziehen
            var v = View();
            var at = new List<Point>();
            for (int i = 0, n = v.ItemCount(2); i < n; i++) { ids.Add(v.Item(i)); at.Add(v.GetItemPosition(ids[i])); }
            if (at.Count == 0 || (!force && tidy != null && at.SequenceEqual(tidy))) return;
            var plan = Order.Plan(at, Spacing(), areas);
            tidy = at;
            if (plan == null || plan.SequenceEqual(at)) return;
            if (Snap) Snap = false;
            v.SelectAndPositionItems(ids.Count, ids.ToArray(), plan.ToArray(), 0x80);
            tidy = ids.Select(i => v.GetItemPosition(i)).ToList();
        }
        catch (Exception) { Forget(); }
        finally { foreach (var id in ids) Marshal.FreeCoTaskMem(id); }
    }

    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);

    // Nach einem Fehler, zum Beispiel einem Neustart des Explorers, die Verbindung neu suchen
    public static void Forget() { view = null; }

    // Eine Zeile je Symbol: x, y und Name, getrennt durch Tabulatoren
    public static void Save(string file)
    {
        var s = Spacing();
        File.WriteAllLines(file, new[] { "# Raster " + s.Width + " x " + s.Height + (Auto ? ", automatisch" : "") }.Concat(Read(true).Select(i => i.At.X + "\t" + i.At.Y + "\t" + i.Name)), Encoding.UTF8);
    }

    public static void Restore(string file)
    {
        var want = File.ReadAllLines(file, Encoding.UTF8).Where(l => !l.StartsWith("#")).Select(l => l.Split('\t')).Where(p => p.Length == 3)
            .GroupBy(p => p[2]).ToDictionary(g => g.Key, g => new Point(int.Parse(g.First()[0]), int.Parse(g.First()[1])));
        var v = View();
        Guid folderType = new Guid("000214E6-0000-0000-C000-000000000046");
        object folder = v.GetFolder(ref folderType);
        var ids = new List<IntPtr>(); var places = new List<Point>();
        try
        {
            for (int i = 0, n = v.ItemCount(2); i < n; i++)
            {
                IntPtr id = v.Item(i); Point p;
                if (want.TryGetValue(Name(folder, id), out p)) { ids.Add(id); places.Add(p); } else Marshal.FreeCoTaskMem(id);
            }
            if (ids.Count > 0) v.SelectAndPositionItems(ids.Count, ids.ToArray(), places.ToArray(), 0x80);
        }
        finally { foreach (var id in ids) Marshal.FreeCoTaskMem(id); }
    }
}
