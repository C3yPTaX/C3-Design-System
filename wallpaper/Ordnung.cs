// Richtet die Gruppen der Desktopsymbole aus: überall derselbe Rand und gleiche Abstände.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

static class Order
{
    sealed class Group { public List<int> Items; public Point[] Slot; public Rectangle Plate; public int Side; }

    // Glasfläche um die Rasterfelder einer Gruppe
    public static Rectangle Plate(Rectangle cells) { return Rectangle.FromLTRB(cells.Left - 6, cells.Top - 8, cells.Right + 6, cells.Bottom + 4); }

    // Der Explorer meldet die Ecke des Bildes. Es steht mittig in seinem Feld und ist halb so breit.
    public static Rectangle Cell(Point at, Size cell) { return new Rectangle(at.X - cell.Width / 4, at.Y - 2, cell.Width, cell.Height); }

    // Symbole, deren Felder sich fast berühren, gehören zusammen
    public static List<List<int>> Groups(IList<Point> at, Size cell)
    {
        var all = new List<List<int>>();
        var open = new List<int>(Enumerable.Range(0, at.Count));
        while (open.Count > 0)
        {
            var group = new List<int> { open[0] }; open.RemoveAt(0);
            for (int i = 0; i < group.Count; i++)
            {
                var near = Rectangle.Inflate(Cell(at[group[i]], cell), cell.Width / 4, cell.Height / 4);
                foreach (int k in open.Where(o => near.IntersectsWith(Cell(at[o], cell))).ToList()) { group.Add(k); open.Remove(k); }
            }
            all.Add(group);
        }
        return all;
    }

    // Neue Lage aller Symbole. Bleibt dort alles gleich, war schon alles ausgerichtet. null: kein Platz.
    public static List<Point> Plan(IList<Point> at, Size cell, IList<Rectangle> areas)
    {
        // Rückt dabei etwas zu einer neuen Gruppe zusammen, folgt ein weiterer Durchgang
        List<Point> now = Once(at, cell, areas);
        for (int i = 0; i < 5 && now != null; i++)
        {
            var next = Once(now, cell, areas);
            if (next == null || next.SequenceEqual(now)) return next;
            now = next;
        }
        return now;
    }

    static List<Point> Once(IList<Point> at, Size cell, IList<Rectangle> areas)
    {
        int gap = cell.Width / 5;       // 24 Punkte bei 100 Prozent, entspricht space.6
        var result = at.ToList();
        var groups = Groups(at, cell).Select(g => Grid(g, at, cell)).ToList();
        foreach (var area in areas)
        {
            var free = Rectangle.Inflate(area, -gap, -gap);
            var mine = groups.Where(g => area.Contains(g.Plate.X + g.Plate.Width / 2, g.Plate.Y + g.Plate.Height / 2)).ToList();
            foreach (var g in mine)
            {
                if (g.Plate.Width > free.Width || g.Plate.Height > free.Height) return null;
                int left = Math.Abs(g.Plate.Left - area.Left), right = Math.Abs(area.Right - g.Plate.Right);
                g.Side = Math.Min(left, right) > cell.Width * 3 / 2 ? 0 : left <= right ? -1 : 1;
                if (g.Side != 0) g.Plate.X = g.Side < 0 ? free.Left : free.Right - g.Plate.Width;
            }
            if (!Column(mine.Where(g => g.Side < 0), free, area, cell, gap) || !Column(mine.Where(g => g.Side > 0), free, area, cell, gap)) return null;
            var set = mine.Where(g => g.Side != 0).ToList();
            for (int a = 0; a < set.Count; a++) for (int b = a + 1; b < set.Count; b++) if (Close(set[a].Plate, set[b].Plate, gap)) return null;
            foreach (var g in mine.Where(g => g.Side == 0).OrderBy(g => g.Plate.Y).ThenBy(g => g.Plate.X))
            {
                if (g.Plate.Top - area.Top < cell.Height * 3 / 2) g.Plate.Y = free.Top;
                else if (area.Bottom - g.Plate.Bottom < cell.Height * 3 / 2) g.Plate.Y = free.Bottom - g.Plate.Height;
                if (!Nearest(g, set, free, gap)) return null;
                set.Add(g);
            }
        }
        foreach (var g in groups)
            for (int i = 0; i < g.Items.Count; i++)
                result[g.Items[i]] = new Point(g.Plate.X + 6 + g.Slot[i].X * cell.Width + cell.Width / 4, g.Plate.Y + 8 + g.Slot[i].Y * cell.Height + 2);
        return result;
    }

    static bool Close(Rectangle a, Rectangle b, int gap) { return Rectangle.Inflate(a, gap, gap).IntersectsWith(b); }

    // Symbole einer Gruppe in Reihen und Spalten einpassen. Maßgeblich ist die Flucht, die die meisten schon haben.
    static Group Grid(List<int> items, IList<Point> at, Size cell)
    {
        Func<int, int, int> off = (d, size) => { int r = ((d % size) + size) % size; return Math.Min(r, size - r); };
        Func<int, int, int> miss = (a, b) => off(at[a].X - at[b].X, cell.Width) + off(at[a].Y - at[b].Y, cell.Height);
        int lead = items.OrderByDescending(a => items.Count(b => miss(a, b) <= 2)).ThenBy(a => at[a].Y).ThenBy(a => at[a].X).First();
        var slots = new Dictionary<int, Point>(); var used = new HashSet<Point>();
        foreach (int i in items.OrderBy(b => miss(lead, b)).ThenBy(b => at[b].Y).ThenBy(b => at[b].X))
        {
            double x = (at[i].X - at[lead].X) / (double)cell.Width, y = (at[i].Y - at[lead].Y) / (double)cell.Height;
            int cx = (int)Math.Round(x), cy = (int)Math.Round(y);
            Point best = new Point(cx, cy); double least = double.MaxValue;
            for (int reach = 0; least == double.MaxValue; reach++)
                for (int u = cx - reach; u <= cx + reach; u++)
                    for (int v = cy - reach; v <= cy + reach; v++)
                    {
                        double far = (u - x) * (u - x) + (v - y) * (v - y);
                        if (far < least && !used.Contains(new Point(u, v))) { least = far; best = new Point(u, v); }
                    }
            used.Add(best); slots[i] = best;
        }
        int left = used.Min(p => p.X), top = used.Min(p => p.Y);
        var first = Cell(new Point(at[lead].X + left * cell.Width, at[lead].Y + top * cell.Height), cell);
        return new Group
        {
            Items = items, Slot = items.Select(i => new Point(slots[i].X - left, slots[i].Y - top)).ToArray(),
            Plate = Plate(new Rectangle(first.X, first.Y, (used.Max(p => p.X) - left + 1) * cell.Width, (used.Max(p => p.Y) - top + 1) * cell.Height))
        };
    }

    // Gruppen am linken oder rechten Rand. Oben und unten rasten sie ein, dazwischen werden die Lücken gleich groß.
    static bool Column(IEnumerable<Group> groups, Rectangle free, Rectangle area, Size cell, int gap)
    {
        var g = groups.OrderBy(x => x.Plate.Top + x.Plate.Bottom).ThenBy(x => x.Plate.X).ToList();
        if (g.Count == 0) return true;
        int room = free.Height - g.Sum(x => x.Plate.Height), n = g.Count - 1;
        if (room < n * gap) return false;
        bool top = g[0].Plate.Top - area.Top < cell.Height * 3 / 2, bottom = area.Bottom - g[n].Plate.Bottom < cell.Height * 3 / 2;
        if (top && bottom && n > 0)
        {
            int used = 0;
            for (int i = 0; i <= n; i++) { g[i].Plate.Y = free.Top + used + room * i / n; used += g[i].Plate.Height; }
            return true;
        }
        if (top) g[0].Plate.Y = free.Top;
        else if (bottom) g[n].Plate.Y = free.Bottom - g[n].Plate.Height;
        int least = free.Top;
        foreach (var x in g) { x.Plate.Y = Math.Max(x.Plate.Y, least); least = x.Plate.Bottom + gap; }
        int most = free.Bottom;
        for (int i = n; i >= 0; i--) { g[i].Plate.Y = Math.Min(g[i].Plate.Y, most - g[i].Plate.Height); most = g[i].Plate.Top - gap; }
        return true;
    }

    // Freie Gruppen bleiben, wo sie sind, oder weichen auf den nächsten freien Platz aus
    static bool Nearest(Group g, List<Group> set, Rectangle free, int gap)
    {
        var p = g.Plate;
        p.X = Math.Max(free.Left, Math.Min(free.Right - p.Width, p.X)); p.Y = Math.Max(free.Top, Math.Min(free.Bottom - p.Height, p.Y));
        var xs = new List<int> { p.X, free.Left, free.Right - p.Width }; var ys = new List<int> { p.Y, free.Top, free.Bottom - p.Height };
        // Der nächste freie Platz liegt immer an einer Kante
        foreach (var s in set) { xs.Add(s.Plate.Left - gap - p.Width); xs.Add(s.Plate.Right + gap); ys.Add(s.Plate.Top - gap - p.Height); ys.Add(s.Plate.Bottom + gap); }
        long least = long.MaxValue;
        foreach (int x in xs) foreach (int y in ys)
        {
            var r = new Rectangle(x, y, p.Width, p.Height);
            long far = (long)(x - p.X) * (x - p.X) + (long)(y - p.Y) * (y - p.Y);
            if (far >= least || !free.Contains(r) || set.Any(s => Close(s.Plate, r, gap))) continue;
            least = far; g.Plate = r;
        }
        return least != long.MaxValue;
    }
}
