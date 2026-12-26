// Version 3.0.0. Generiert aus tokens/tokens.json mit scripts/build-tokens.py. Nicht von Hand bearbeiten.
// Profil Desktop für C#. Verwendung: Theme.Load(C3Theme.Create());

using System.Collections;
using System.Drawing;

namespace C3Ui
{
    public static class C3Theme
    {
        public static Hashtable Create()
        {
            return new Hashtable
            {
                { "Color", new Hashtable {
                    { "Brand", new Hashtable {
                        { "TileTop", Color.FromArgb(255, 46, 54, 63) },
                        { "TileMid", Color.FromArgb(255, 22, 27, 33) },
                        { "Letter", Color.FromArgb(255, 203, 216, 223) },
                        { "MarkTop", Color.FromArgb(255, 111, 240, 244) },
                        { "MarkBottom", Color.FromArgb(255, 20, 188, 196) },
                        { "Ice", Color.FromArgb(255, 213, 253, 254) },
                        { "Deep", Color.FromArgb(255, 1, 7, 12) },
                        { "Cyan", Color.FromArgb(255, 7, 252, 253) },
                        { "Teal", Color.FromArgb(255, 6, 208, 196) },
                        { "Green", Color.FromArgb(255, 72, 247, 98) },
                        { "Glow", Color.FromArgb(255, 6, 59, 61) },
                    } },
                    { "Bg", new Hashtable {
                        { "Canvas", Color.FromArgb(255, 10, 13, 16) },
                        { "Subtle", Color.FromArgb(255, 14, 18, 21) },
                        { "Overlay", Color.FromArgb(184, 3, 5, 7) },
                    } },
                    { "Surface", new Hashtable {
                        { "Card", Color.FromArgb(255, 20, 24, 29) },
                        { "Input", Color.FromArgb(255, 26, 31, 37) },
                        { "Popover", Color.FromArgb(255, 28, 33, 39) },
                        { "Control", Color.FromArgb(255, 32, 38, 45) },
                        { "ControlHover", Color.FromArgb(255, 41, 48, 58) },
                        { "ControlPressed", Color.FromArgb(255, 28, 33, 40) },
                        { "Disabled", Color.FromArgb(255, 23, 27, 32) },
                    } },
                    { "Glass", new Hashtable {
                        { "Panel", Color.FromArgb(163, 20, 24, 29) },
                        { "Float", Color.FromArgb(235, 28, 33, 39) },
                        { "Field", Color.FromArgb(140, 10, 13, 16) },
                        { "Control", Color.FromArgb(204, 32, 38, 45) },
                        { "Active", Color.FromArgb(41, 25, 212, 220) },
                        { "Line", Color.FromArgb(23, 213, 253, 254) },
                        { "Edge", Color.FromArgb(31, 213, 253, 254) },
                        { "EdgeLow", Color.FromArgb(15, 213, 253, 254) },
                        { "Sheen", Color.FromArgb(10, 213, 253, 254) },
                    } },
                    { "Light", new Hashtable {
                        { "Accent", Color.FromArgb(46, 25, 212, 220) },
                        { "Secondary", Color.FromArgb(38, 31, 199, 182) },
                        { "Base", Color.FromArgb(89, 29, 106, 112) },
                    } },
                    { "Border", new Hashtable {
                        { "Subtle", Color.FromArgb(255, 35, 42, 49) },
                        { "Default", Color.FromArgb(255, 46, 54, 63) },
                        { "Strong", Color.FromArgb(255, 61, 71, 82) },
                        { "Control", Color.FromArgb(255, 75, 86, 97) },
                        { "Focus", Color.FromArgb(255, 77, 226, 232) },
                    } },
                    { "Text", new Hashtable {
                        { "Primary", Color.FromArgb(255, 230, 235, 239) },
                        { "Secondary", Color.FromArgb(255, 168, 178, 188) },
                        { "Muted", Color.FromArgb(255, 138, 148, 158) },
                        { "Disabled", Color.FromArgb(255, 94, 102, 112) },
                        { "OnAccent", Color.FromArgb(255, 4, 24, 26) },
                        { "Link", Color.FromArgb(255, 77, 226, 232) },
                    } },
                    { "Accent", new Hashtable {
                        { "Default", Color.FromArgb(255, 25, 212, 220) },
                        { "Hover", Color.FromArgb(255, 77, 226, 232) },
                        { "Pressed", Color.FromArgb(255, 18, 179, 186) },
                        { "Text", Color.FromArgb(255, 95, 230, 236) },
                        { "Subtle", Color.FromArgb(255, 14, 42, 46) },
                        { "SubtleHover", Color.FromArgb(255, 18, 54, 59) },
                        { "Border", Color.FromArgb(255, 29, 106, 112) },
                    } },
                    { "Secondary", new Hashtable {
                        { "Default", Color.FromArgb(255, 31, 199, 182) },
                        { "Subtle", Color.FromArgb(255, 13, 42, 39) },
                    } },
                    { "Status", new Hashtable {
                        { "Success", Color.FromArgb(255, 63, 217, 122) },
                        { "SuccessSubtle", Color.FromArgb(255, 15, 42, 26) },
                        { "SuccessBorder", Color.FromArgb(255, 31, 92, 54) },
                        { "Warning", Color.FromArgb(255, 245, 165, 36) },
                        { "WarningSubtle", Color.FromArgb(255, 46, 34, 12) },
                        { "WarningBorder", Color.FromArgb(255, 107, 74, 18) },
                        { "Danger", Color.FromArgb(255, 255, 107, 112) },
                        { "DangerSolid", Color.FromArgb(255, 200, 55, 62) },
                        { "DangerSolidHover", Color.FromArgb(255, 176, 46, 53) },
                        { "DangerSubtle", Color.FromArgb(255, 46, 19, 22) },
                        { "DangerBorder", Color.FromArgb(255, 110, 42, 46) },
                        { "Info", Color.FromArgb(255, 25, 212, 220) },
                        { "InfoSubtle", Color.FromArgb(255, 14, 42, 46) },
                        { "InfoBorder", Color.FromArgb(255, 29, 106, 112) },
                    } },
                } },
                { "Font", new Hashtable {
                    { "Family", new Hashtable {
                        { "Ui", "Segoe UI" },
                        { "Mono", "Consolas" },
                    } },
                    { "Weight", new Hashtable {
                        { "Regular", 400 },
                        { "Semibold", 600 },
                    } },
                    { "SizePt", new Hashtable {
                        { "Xs", 9 },
                        { "Sm", 9.75 },
                        { "Md", 10.5 },
                        { "Lg", 12 },
                        { "Xl", 15 },
                        { "2xl", 18 },
                        { "3xl", 21 },
                    } },
                    { "StylePt", new Hashtable {
                        { "Display", 15 },
                        { "Title", 15 },
                        { "Heading", 12 },
                        { "Label", 9.75 },
                        { "Body", 9.75 },
                        { "Small", 9 },
                        { "Caption", 9 },
                        { "Code", 9.75 },
                    } },
                } },
                { "Space", new Hashtable {
                    { "0", 0 },
                    { "1", 4 },
                    { "2", 8 },
                    { "3", 12 },
                    { "4", 16 },
                    { "5", 20 },
                    { "6", 24 },
                    { "8", 32 },
                    { "10", 40 },
                    { "12", 48 },
                    { "Card", 16 },
                    { "Gap", 12 },
                    { "Page", 16 },
                } },
                { "Radius", new Hashtable {
                    { "Xs", 4 },
                    { "Sm", 8 },
                    { "Md", 12 },
                    { "Lg", 16 },
                    { "Xl", 20 },
                    { "Control", 9999 },
                    { "Full", 9999 },
                } },
                { "Size", new Hashtable {
                    { "Control", new Hashtable {
                        { "Sm", 28 },
                        { "Md", 32 },
                        { "Lg", 40 },
                    } },
                    { "Icon", new Hashtable {
                        { "Sm", 16 },
                        { "Md", 20 },
                    } },
                    { "Row", new Hashtable {
                        { "Compact", 28 },
                        { "Default", 32 },
                    } },
                    { "Sidebar", 200 },
                    { "Titlebar", 32 },
                    { "FocusRing", 2 },
                } },
                { "Shadow", new Hashtable {
                    { "Sm", new Hashtable {
                        { "Color", Color.FromArgb(102, 0, 0, 0) },
                        { "Y", 1 },
                        { "Blur", 2 },
                    } },
                    { "Md", new Hashtable {
                        { "Color", Color.FromArgb(115, 0, 0, 0) },
                        { "Y", 8 },
                        { "Blur", 24 },
                    } },
                    { "Lg", new Hashtable {
                        { "Color", Color.FromArgb(140, 0, 0, 0) },
                        { "Y", 24 },
                        { "Blur", 64 },
                    } },
                } },
                { "Motion", new Hashtable {
                    { "DurationMs", new Hashtable {
                        { "Instant", 80 },
                        { "Fast", 120 },
                        { "Normal", 180 },
                        { "Slow", 250 },
                        { "Glide", 320 },
                        { "Stagger", 40 },
                        { "Hold", 1200 },
                        { "Loop", 1400 },
                        { "Spin", 900 },
                    } },
                    { "Easing", new Hashtable {
                        { "Standard", new double[] { 0.2, 0, 0, 1 } },
                        { "Enter", new double[] { 0.16, 1, 0.3, 1 } },
                        { "Exit", new double[] { 0.4, 0, 1, 1 } },
                        { "Liquid", new double[] { 0.32, 0.72, 0, 1 } },
                        { "Linear", new double[] { 0, 0, 1, 1 } },
                    } },
                    { "DistancePx", new Hashtable {
                        { "Lift", 2 },
                        { "Shift", 4 },
                        { "Enter", 8 },
                    } },
                    { "Scale", new Hashtable {
                        { "Press", 0.98 },
                        { "Enter", 0.97 },
                        { "Menu", 1 },
                        { "Squash", 0.8 },
                    } },
                } },
            };
        }
    }
}
