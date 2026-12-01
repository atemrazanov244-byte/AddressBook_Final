using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace AddressBook;

/// <summary>Цвета, шрифты и стили в духе Apple: светлый фон, белые карточки, синий акцент, скруглённые углы.</summary>
public static class Theme
{
    // Палитра
    public static readonly Color Bg = Color.FromArgb(245, 245, 247);
    public static readonly Color Card = Color.White;
    public static readonly Color Text = Color.FromArgb(29, 29, 31);
    public static readonly Color Secondary = Color.FromArgb(110, 110, 115);
    public static readonly Color Disabled = Color.FromArgb(174, 174, 178);
    public static readonly Color Accent = Color.FromArgb(0, 113, 227);
    public static readonly Color AccentHover = Color.FromArgb(0, 125, 250);
    public static readonly Color AccentPressed = Color.FromArgb(0, 98, 204);
    public static readonly Color AccentTint = Color.FromArgb(232, 241, 252);
    public static readonly Color AccentTintHover = Color.FromArgb(218, 232, 250);
    public static readonly Color AccentTintPressed = Color.FromArgb(203, 222, 246);
    public static readonly Color Danger = Color.FromArgb(255, 59, 48);
    public static readonly Color DangerTint = Color.FromArgb(255, 236, 234);
    public static readonly Color DangerTintHover = Color.FromArgb(255, 224, 221);
    public static readonly Color DangerTintPressed = Color.FromArgb(255, 211, 207);
    public static readonly Color Border = Color.FromArgb(210, 210, 215);
    public static readonly Color Separator = Color.FromArgb(235, 235, 240);
    public static readonly Color HoverFill = Color.FromArgb(240, 240, 245);

    // Шрифты: на Windows 11 есть Segoe UI Variable, иначе Segoe UI
    private static readonly string Family = PickFamily();
    private static readonly Dictionary<string, Font> FontCache = new();

    private static string PickFamily()
    {
        return HasFont("Segoe UI Variable Text") ? "Segoe UI Variable Text" : "Segoe UI";
    }

    public static bool HasFont(string name)
    {
        foreach (var f in FontFamily.Families)
            if (string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    public static Font GetFont(float size, FontStyle style = FontStyle.Regular)
    {
        string key = size + "|" + (int)style;
        if (!FontCache.TryGetValue(key, out var font))
        {
            font = new Font(Family, size, style, GraphicsUnit.Point);
            FontCache[key] = font;
        }
        return font;
    }

    /// <summary>Единый вид таблиц: без рамок, тонкие разделители, мягкое выделение строки.</summary>
    public static void StyleGrid(DataGridView g)
    {
        g.BorderStyle = BorderStyle.None;
        g.BackgroundColor = Card;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = Dpi.S(40);

        var hs = g.ColumnHeadersDefaultCellStyle;
        hs.BackColor = Card;
        hs.ForeColor = Secondary;
        hs.Font = GetFont(9f, FontStyle.Bold);
        hs.SelectionBackColor = Card;
        hs.SelectionForeColor = Secondary;
        hs.Padding = new Padding(Dpi.S(8), 0, Dpi.S(8), 0);
        hs.Alignment = DataGridViewContentAlignment.MiddleLeft;

        g.RowHeadersVisible = false;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Separator;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.ReadOnly = true;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.RowTemplate.Height = Dpi.S(44);

        var ds = g.DefaultCellStyle;
        ds.BackColor = Card;
        ds.ForeColor = Text;
        ds.Font = GetFont(10.5f);
        ds.SelectionBackColor = AccentTint;
        ds.SelectionForeColor = Text;
        ds.Padding = new Padding(Dpi.S(8), 0, Dpi.S(8), 0);

        // Плавная отрисовка (DoubleBuffered у DataGridView закрытое свойство)
        typeof(DataGridView)
            .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(g, true);
    }
}

/// <summary>Рисование скруглённых прямоугольников.</summary>
public static class Gfx
{
    /// <summary>Цвет фона, на котором лежит элемент (нужен, чтобы закрасить углы скруглённых элементов).</summary>
    public static Color BackOf(Control c)
    {
        for (Control p = c.Parent; p != null; p = p.Parent)
        {
            if (p is Card) return Theme.Card;
            if (p.BackColor.A == 255) return p.BackColor;
        }
        return Theme.Bg;
    }

    public static GraphicsPath RoundRect(RectangleF r, float radius)
    {
        float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        var p = new GraphicsPath();
        if (d <= 0)
        {
            p.AddRectangle(r);
            return p;
        }
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}
