// Grundgerüst für ein Windows-Programm in C# nach dem C3yPTaX Design System.
// Start: dotnet run. Alle Bausteine: ui/winforms.md im Design-System.

using System;
using System.Drawing;
using System.Windows.Forms;
using C3Ui;

static class Program
{
    // Alle Maße gelten für 96 dpi
    static int S(double px) { return Theme.S(px); }

    static C3Text Text(Control parent, string text, Font font, string tone, int x, int y, int w, int h)
    {
        var t = new C3Text { Text = text, Font = font, Tone = tone };
        t.SetBounds(S(x), S(y), S(w), S(h));
        parent.Controls.Add(t);
        return t;
    }

    [STAThread]
    static void Main()
    {
        Native.EnableDpi();                 // vor dem ersten Fenster
        Application.EnableVisualStyles();
        Theme.Load(C3Theme.Create());

        var form = new C3Window { Text = "C3-Beispiel", ClientSize = new Size(S(520), S(208)) };
        form.MinimumSize = form.Size;

        var card = new C3Card { Title = "Neues Profil", Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        card.SetBounds(S(16), S(16), S(488), S(176));
        form.Controls.Add(card);

        Text(card, "Name", Theme.Label, "secondary", 16, 48, 456, 18);
        var name = new C3Field { Placeholder = "Zum Beispiel Turnier" };
        name.SetBounds(S(16), S(70), S(456), Theme.ControlMd);
        name.Box.AccessibleName = "Name";
        name.Box.TextChanged += delegate { name.Error = false; };
        card.Controls.Add(name);

        var save = new C3Button { Text = "Speichern", Kind = C3Kind.Primary };
        save.Place(S(16), S(128), save.FitWidth(Theme.ControlMd), Theme.ControlMd);
        save.Click += delegate
        {
            string text = name.Box.Text.Trim();
            if (text == "") { name.Error = true; name.Box.Focus(); return; }
            C3Toast.Show(form, "ok", "Gespeichert", text + " wurde angelegt.");
            name.Box.Clear();
        };
        card.Controls.Add(save);

        Application.Run(form);
    }
}
