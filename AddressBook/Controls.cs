using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AddressBook;

public enum ButtonKind { Primary, Secondary, Danger, Plain }

/// <summary>Белая скруглённая карточка с тонкой рамкой.</summary>
public class Card : Panel
{
    [DefaultValue(14)]
    public int Radius { get; set; } = 14;

    public Card()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Gfx.BackOf(this));
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = Gfx.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), Dpi.S(Radius));
        using var fill = new SolidBrush(Theme.Card);
        using var pen = new Pen(Theme.Separator, 1f);
        g.FillPath(fill, path);
        g.DrawPath(pen, path);
        base.OnPaint(e);
    }
}

/// <summary>Кнопка в стиле Apple: скруглённая, без рамки, меняет цвет при наведении.</summary>
public class RoundedButton : Button
{
    private bool _hover;
    private bool _down;
    private ButtonKind _kind = ButtonKind.Primary;

    [DefaultValue(ButtonKind.Primary)]
    public ButtonKind Kind
    {
        get => _kind;
        set { _kind = value; Invalidate(); }
    }

    [DefaultValue(10)]
    public int Radius { get; set; } = 10;

    protected override Size DefaultSize => new Size(110, 40);

    protected override Cursor DefaultCursor => Cursors.Hand;

    public RoundedButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        TabStop = true;
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) { _down = true; Invalidate(); }
        base.OnMouseDown(e);
    }
    protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Gfx.BackOf(this));
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Color? fill;
        Color fore;
        if (!Enabled)
        {
            fill = Kind == ButtonKind.Plain ? null : Theme.Separator;
            fore = Theme.Disabled;
        }
        else
        {
            switch (Kind)
            {
                case ButtonKind.Primary:
                    fill = _down ? Theme.AccentPressed : _hover ? Theme.AccentHover : Theme.Accent;
                    fore = Color.White;
                    break;
                case ButtonKind.Danger:
                    fill = _down ? Theme.DangerTintPressed : _hover ? Theme.DangerTintHover : Theme.DangerTint;
                    fore = Theme.Danger;
                    break;
                case ButtonKind.Plain:
                    fill = _down ? Theme.Separator : _hover ? Theme.HoverFill : (Color?)null;
                    fore = Theme.Accent;
                    break;
                default: // Secondary
                    fill = _down ? Theme.AccentTintPressed : _hover ? Theme.AccentTintHover : Theme.AccentTint;
                    fore = Theme.Accent;
                    break;
            }
        }

        if (fill.HasValue)
        {
            using var path = Gfx.RoundRect(new RectangleF(0, 0, Width, Height), Dpi.S(Radius));
            using var br = new SolidBrush(fill.Value);
            g.FillPath(br, path);
        }

        // Кольцо фокуса при навигации с клавиатуры
        if (Focused && ShowFocusCues)
        {
            using var path = Gfx.RoundRect(new RectangleF(1.5f, 1.5f, Width - 3, Height - 3), Dpi.S(Radius - 1));
            using var pen = new Pen(Color.FromArgb(120, Theme.Accent), 2f);
            g.DrawPath(pen, path);
        }

        TextRenderer.DrawText(g, Text, Theme.GetFont(10.5f, FontStyle.Bold), new Rectangle(0, 0, Width, Height), fore,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
    }
}

/// <summary>Поле ввода с белым фоном и скруглённой рамкой. При фокусе рамка становится синей.</summary>
public class InputBox : Control
{
    private readonly TextBox _tb = new TextBox();
    private bool _focused;

    protected override Size DefaultSize => new Size(240, 40);

    public InputBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.ContainerControl, true);

        _tb.BorderStyle = BorderStyle.None;
        _tb.BackColor = Theme.Card;
        _tb.ForeColor = Theme.Text;
        _tb.Font = Theme.GetFont(11f);
        _tb.GotFocus += (s, e) => { _focused = true; Invalidate(); };
        _tb.LostFocus += (s, e) => { _focused = false; Invalidate(); };
        _tb.TextChanged += (s, e) => OnTextChanged(EventArgs.Empty);
        Controls.Add(_tb);
        UpdateInner();
    }

    public override string Text
    {
        get => _tb.Text;
        set => _tb.Text = value ?? "";
    }

    [DefaultValue("")]
    public string PlaceholderText
    {
        get => _tb.PlaceholderText;
        set => _tb.PlaceholderText = value;
    }

    [DefaultValue(false)]
    public bool Password
    {
        get => _tb.UseSystemPasswordChar;
        set => _tb.UseSystemPasswordChar = value;
    }

    [DefaultValue(32767)]
    public int MaxLength
    {
        get => _tb.MaxLength;
        set => _tb.MaxLength = value;
    }

    [DefaultValue(false)]
    public bool ReadOnly
    {
        get => _tb.ReadOnly;
        set => _tb.ReadOnly = value;
    }

    [DefaultValue(false)]
    public bool Multiline
    {
        get => _tb.Multiline;
        set
        {
            _tb.Multiline = value;
            _tb.AcceptsReturn = value;
            _tb.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None;
            UpdateInner();
        }
    }

    public void SelectAllText() => _tb.SelectAll();

    public new bool Focus() => _tb.Focus();

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        UpdateInner();
    }

    // Размер меняется и тогда, когда раскладка приостановлена (например, при масштабировании окна),
    // поэтому внутреннее поле подгоняем и по событию изменения размера.
    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        UpdateInner();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        UpdateInner();
    }

    private void UpdateInner()
    {
        if (_tb.Multiline)
        {
            _tb.SetBounds(Dpi.S(12), Dpi.S(10), Math.Max(10, Width - Dpi.S(24)), Math.Max(10, Height - Dpi.S(20)));
        }
        else
        {
            int h = _tb.PreferredHeight;
            _tb.SetBounds(Dpi.S(12), Math.Max(0, (Height - h) / 2), Math.Max(10, Width - Dpi.S(24)), h);
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        _tb.Focus();
        base.OnMouseDown(e);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        _tb.Enabled = Enabled;
        base.OnEnabledChanged(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Gfx.BackOf(this));
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float inset = _focused ? 1f : 0.5f;
        using var path = Gfx.RoundRect(new RectangleF(inset, inset, Width - 2 * inset, Height - 2 * inset), Dpi.S(10));
        using var fill = new SolidBrush(Theme.Card);
        using var pen = new Pen(_focused ? Theme.Accent : Theme.Border, _focused ? 2f : 1f);
        g.FillPath(fill, path);
        g.DrawPath(pen, path);
        base.OnPaint(e);
    }
}

/// <summary>Выпадающий список в стиле Apple: поле с шевроном, при клике открывается лёгкое меню.</summary>
public class DropdownBox : Control
{
    private sealed class FlatColors : ProfessionalColorTable
    {
        public override Color MenuItemSelected => Theme.AccentTint;
        public override Color MenuItemBorder => Theme.AccentTint;
        public override Color MenuItemSelectedGradientBegin => Theme.AccentTint;
        public override Color MenuItemSelectedGradientEnd => Theme.AccentTint;
        public override Color MenuBorder => Theme.Border;
        public override Color ToolStripDropDownBackground => Theme.Card;
        public override Color ImageMarginGradientBegin => Theme.Card;
        public override Color ImageMarginGradientMiddle => Theme.Card;
        public override Color ImageMarginGradientEnd => Theme.Card;
    }

    private int _index = -1;
    private bool _open;
    private bool _hover;
    private ContextMenuStrip _menu;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public List<object> Items { get; } = new List<object>();

    [DefaultValue("")]
    public string PlaceholderText { get; set; } = "";

    [DefaultValue(false)]
    public bool ReadOnly { get; set; }

    protected override Size DefaultSize => new Size(200, 40);

    protected override Cursor DefaultCursor => Cursors.Hand;

    public event EventHandler SelectedIndexChanged;

    public DropdownBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        TabStop = true;
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int SelectedIndex
    {
        get => _index;
        set
        {
            if (value < -1 || value >= Items.Count) value = -1;
            if (_index == value) return;
            _index = value;
            Invalidate();
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public object SelectedItem
    {
        get => _index >= 0 && _index < Items.Count ? Items[_index] : null;
        set => SelectedIndex = value == null ? -1 : Items.IndexOf(value);
    }

    private void ShowMenu()
    {
        if (ReadOnly || Items.Count == 0) return;

        _menu?.Dispose();
        _menu = new ContextMenuStrip
        {
            ShowImageMargin = false,
            ShowCheckMargin = false,
            Font = Theme.GetFont(10.5f),
            BackColor = Theme.Card,
            ForeColor = Theme.Text,
            Renderer = new ToolStripProfessionalRenderer(new FlatColors()) { RoundedEdges = false }
        };

        for (int i = 0; i < Items.Count; i++)
        {
            int idx = i;
            var item = new ToolStripMenuItem(Items[i].ToString()) { Padding = new Padding(Dpi.S(8), Dpi.S(6), Dpi.S(8), Dpi.S(6)) };
            if (i == _index) item.Font = Theme.GetFont(10.5f, FontStyle.Bold);
            item.Click += (s, e) => SelectedIndex = idx;
            _menu.Items.Add(item);
        }

        _menu.MinimumSize = new Size(Width, 0);
        _menu.Closed += (s, e) => { _open = false; Invalidate(); };
        _open = true;
        Invalidate();
        _menu.Show(this, new Point(0, Height + 4));
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        Focus();
        if (e.Button == MouseButtons.Left) ShowMenu();
        base.OnMouseDown(e);
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    protected override bool IsInputKey(Keys keyData) => keyData == Keys.Down || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Down || e.KeyCode == Keys.F4)
        {
            ShowMenu();
            e.Handled = true;
        }
        base.OnKeyDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Gfx.BackOf(this));
        g.SmoothingMode = SmoothingMode.AntiAlias;

        bool active = Focused || _open;
        float inset = active ? 1f : 0.5f;
        using (var path = Gfx.RoundRect(new RectangleF(inset, inset, Width - 2 * inset, Height - 2 * inset), Dpi.S(10)))
        using (var fill = new SolidBrush(Theme.Card))
        using (var pen = new Pen(active ? Theme.Accent : (_hover && !ReadOnly ? Theme.Secondary : Theme.Border), active ? 2f : 1f))
        {
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }

        object selected = SelectedItem;
        string text = selected != null ? selected.ToString() : PlaceholderText;
        Color color = selected != null ? Theme.Text : Theme.Disabled;
        TextRenderer.DrawText(g, text, Theme.GetFont(11f), new Rectangle(Dpi.S(12), 0, Width - Dpi.S(40), Height), color,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

        if (!ReadOnly)
        {
            // шеврон
            float k = Dpi.Factor;
            float cx = Width - 20 * k, cy = Height / 2f;
            using var chevron = new Pen(Theme.Secondary, 1.8f * k) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            g.DrawLines(chevron, new[] { new PointF(cx - 5 * k, cy - 2.5f * k), new PointF(cx, cy + 2.5f * k), new PointF(cx + 5 * k, cy - 2.5f * k) });
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _menu?.Dispose();
        base.Dispose(disposing);
    }
}

/// <summary>Круглая «аватарка» с инициалами контакта.</summary>
public class Avatar : Control
{
    private string _initials = "";

    public Avatar()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
    }

    protected override Size DefaultSize => new Size(84, 84);

    [DefaultValue("")]
    public string Initials
    {
        get => _initials;
        set { _initials = value ?? ""; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Gfx.BackOf(this));
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(0, 0, Math.Max(2, Width - 1), Math.Max(2, Height - 1));
        using (var brush = new LinearGradientBrush(rect, Color.FromArgb(70, 170, 255), Theme.Accent, 90f))
            g.FillEllipse(brush, rect);

        TextRenderer.DrawText(g, _initials, Theme.GetFont(26f, FontStyle.Bold), new Rectangle(0, 0, Width, Height),
            Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                         TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
    }
}
