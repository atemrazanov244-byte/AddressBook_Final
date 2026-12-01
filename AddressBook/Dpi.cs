using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AddressBook;

/// <summary>
/// Масштабирование под экраны с высоким DPI (125%, 150%, 200% ...).
/// Все размеры в коде заданы для 96 DPI (100%), а перед показом окна умножаются на коэффициент экрана.
/// </summary>
public static class Dpi
{
    private static float _factor;
    private static bool? _designTime;

    /// <summary>True, когда код выполняется внутри конструктора форм Visual Studio, а не в самой программе.</summary>
    public static bool IsDesignTime
    {
        get
        {
            if (_designTime == null)
            {
                bool design = LicenseManager.UsageMode == LicenseUsageMode.Designtime;
                if (!design)
                {
                    string name = System.Diagnostics.Process.GetCurrentProcess().ProcessName;
                    design = name.Equals("devenv", StringComparison.OrdinalIgnoreCase) ||
                             name.StartsWith("DesignToolsServer", StringComparison.OrdinalIgnoreCase);
                }
                _designTime = design;
            }
            return _designTime.Value;
        }
    }

    public static float Factor
    {
        get
        {
            if (IsDesignTime) return 1f;   // в конструкторе показываем размеры «как для 100%»
            if (_factor <= 0f)
            {
                using var g = Graphics.FromHwnd(IntPtr.Zero);
                _factor = g.DpiX / 96f;
            }
            return _factor;
        }
    }

    public static int S(int px) => (int)Math.Round(px * Factor);

    public static float S(float px) => px * Factor;

    private static Size Mul(Size s, float f) =>
        new Size((int)Math.Round(s.Width * f), (int)Math.Round(s.Height * f));

    /// <summary>Вызывается в конце конструктора окна, когда все элементы уже созданы.</summary>
    public static void Apply(Form form)
    {
        form.SuspendLayout();

        float f = Factor;
        if (Math.Abs(f - 1f) > 0.01f)
        {
            form.ClientSize = Mul(form.ClientSize, f);
            if (form.MinimumSize != Size.Empty)
                form.MinimumSize = Mul(form.MinimumSize, f);
            foreach (Control child in form.Controls)
                ScaleControl(child, f);
        }

        FitToScreen(form);
        form.ResumeLayout(true);
    }

    private static void ScaleControl(Control c, float f)
    {
        c.SuspendLayout();

        if (c.Dock == DockStyle.None)
        {
            if (c.AutoSize)
                c.Location = new Point((int)Math.Round(c.Left * f), (int)Math.Round(c.Top * f));
            else
                c.Bounds = new Rectangle((int)Math.Round(c.Left * f), (int)Math.Round(c.Top * f),
                                         (int)Math.Round(c.Width * f), (int)Math.Round(c.Height * f));
        }
        else if (c.Dock == DockStyle.Left || c.Dock == DockStyle.Right)
        {
            c.Width = (int)Math.Round(c.Width * f);
        }
        else if (c.Dock == DockStyle.Top || c.Dock == DockStyle.Bottom)
        {
            c.Height = (int)Math.Round(c.Height * f);
        }

        if (c.Padding != Padding.Empty)
        {
            var p = c.Padding;
            c.Padding = new Padding((int)Math.Round(p.Left * f), (int)Math.Round(p.Top * f),
                                    (int)Math.Round(p.Right * f), (int)Math.Round(p.Bottom * f));
        }

        if (c is TableLayoutPanel table)
        {
            foreach (RowStyle rs in table.RowStyles)
                if (rs.SizeType == SizeType.Absolute) rs.Height *= f;
            foreach (ColumnStyle cs in table.ColumnStyles)
                if (cs.SizeType == SizeType.Absolute) cs.Width *= f;
        }

        // Внутренности этих элементов управляются ими самими
        bool selfManaged = c is InputBox || c is DropdownBox || c is DataGridView;
        if (!selfManaged)
        {
            foreach (Control child in c.Controls)
                ScaleControl(child, f);
        }

        c.ResumeLayout(false);
    }

    /// <summary>Окно не должно выходить за пределы рабочей области экрана.</summary>
    private static void FitToScreen(Form form)
    {
        Rectangle wa = Screen.PrimaryScreen.WorkingArea;
        Size chrome = form.Size - form.ClientSize;
        Size client = form.ClientSize;

        client.Width = Math.Min(client.Width, wa.Width - chrome.Width);
        client.Height = Math.Min(client.Height, wa.Height - chrome.Height);
        form.ClientSize = client;

        Size min = form.MinimumSize;
        if (min.Width > wa.Width || min.Height > wa.Height)
            form.MinimumSize = new Size(Math.Min(min.Width, wa.Width), Math.Min(min.Height, wa.Height));
    }
}
