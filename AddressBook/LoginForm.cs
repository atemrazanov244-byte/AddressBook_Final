using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AddressBook;

/// <summary>Окно входа: логин и пароль. Внешний вид — в LoginForm.Designer.cs (виден в конструкторе).</summary>
public partial class LoginForm : Form
{
    private int _failed;

    public LoginForm()
    {
        InitializeComponent();
        if (Dpi.IsDesignTime) return;

        DoubleBuffered = true;
        btnLogin.Click += (s, e) => DoLogin();
        Shown += (s, e) => txtLogin.Focus();
        Dpi.Apply(this);
    }

    private void DoLogin()
    {
        lblError.Text = "";
        string login = txtLogin.Text.Trim();
        string password = txtPassword.Text;

        if (login.Length == 0 || password.Length == 0)
        {
            lblError.Text = "Введите логин и пароль";
            return;
        }

        try
        {
            User user = Db.Authenticate(login, password);
            if (user == null)
            {
                _failed++;
                lblError.Text = "Неверный логин или пароль";
                txtPassword.Text = "";
                txtPassword.Focus();
                if (_failed % 5 == 0) LockTemporarily();
                return;
            }

            Session.CurrentUser = user;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Ошибка доступа к базе данных:\n\n" + ex.Message, "Адресная книга",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>После 5 неудачных попыток кнопка блокируется на 10 секунд.</summary>
    private void LockTemporarily()
    {
        btnLogin.Enabled = false;
        lblError.Text = "Слишком много попыток. Подождите 10 секунд";
        var timer = new System.Windows.Forms.Timer { Interval = 10000 };
        timer.Tick += (s, e) =>
        {
            timer.Stop();
            timer.Dispose();
            btnLogin.Enabled = true;
            lblError.Text = "";
        };
        timer.Start();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        // Иконка приложения: синяя скруглённая плитка с силуэтом человека
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float scale = Dpi.Factor;
        int size = (int)(76 * scale);
        var rect = new Rectangle((ClientSize.Width - size) / 2, (int)(44 * scale), size, size);

        using (var path = Gfx.RoundRect(rect, 18 * scale))
        using (var brush = new LinearGradientBrush(rect, Color.FromArgb(70, 170, 255), Theme.Accent, 90f))
            g.FillPath(brush, path);

        if (Theme.HasFont("Segoe MDL2 Assets"))
        {
            using var iconFont = new Font("Segoe MDL2 Assets", 30f, FontStyle.Regular, GraphicsUnit.Point);
            TextRenderer.DrawText(g, "\uE77B", iconFont, rect, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
        else
        {
            TextRenderer.DrawText(g, "A", Theme.GetFont(28f, FontStyle.Bold), rect, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
