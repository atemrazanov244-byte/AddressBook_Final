using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AddressBook;

public enum UserEditMode { Add, Password }

/// <summary>Диалог: создание пользователя или смена пароля. Внешний вид — в UserEditForm.Designer.cs.</summary>
public partial class UserEditForm : Form
{
    private UserEditMode _mode;
    private User _target;

    /// <summary>Нужен конструктору форм Visual Studio.</summary>
    public UserEditForm()
    {
        InitializeComponent();
    }

    public UserEditForm(UserEditMode mode, User target) : this()
    {
        _mode = mode;
        _target = target;
        bool add = mode == UserEditMode.Add;

        Text = add ? "Новый пользователь" : "Смена пароля";
        lblTitle.Text = add ? "Новый пользователь" : "Новый пароль для «" + target.Login + "»";

        ddRole.Items.Add("Пользователь (только просмотр)");
        ddRole.Items.Add("Администратор (полный доступ)");
        ddRole.SelectedIndex = 0;

        if (!add)
        {
            // Смена пароля: остаётся только одно поле
            lblLogin.Visible = false;
            txtLogin.Visible = false;
            lblRole.Visible = false;
            ddRole.Visible = false;

            lblPassword.Text = "Новый пароль";
            lblPassword.Top = 18;
            txtPassword.Top = 38;

            int cardHeight = 18 + 72;
            cardFields.Height = cardHeight;
            int bottom = 76 + cardHeight;
            lblError.Top = bottom + 8;
            btnSave.Top = bottom + 36;
            btnCancel.Top = bottom + 36;
            ClientSize = new Size(440, 76 + cardHeight + 90);
        }

        btnSave.Click += (s, e) => Save();
        Shown += (s, e) => { if (add) txtLogin.Focus(); else txtPassword.Focus(); };

        DoubleBuffered = true;
        Dpi.Apply(this);
    }

    private void Save()
    {
        lblError.Text = "";
        string password = txtPassword.Text;

        if (_mode == UserEditMode.Add)
        {
            string login = txtLogin.Text.Trim();
            if (!Regex.IsMatch(login, @"^[A-Za-z0-9._\-]{3,32}$"))
            {
                lblError.Text = "Логин: 3–32 символа, латиница, цифры, точка, дефис, подчёркивание";
                txtLogin.Focus();
                return;
            }
            if (password.Length < 6)
            {
                lblError.Text = "Пароль должен содержать не менее 6 символов";
                txtPassword.Focus();
                return;
            }

            try
            {
                Db.AddUser(login, password, ddRole.SelectedIndex == 1 ? "Admin" : "User");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }
        else
        {
            if (password.Length < 6)
            {
                lblError.Text = "Пароль должен содержать не менее 6 символов";
                txtPassword.Focus();
                return;
            }

            try
            {
                Db.SetPassword(_target.Id, password);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }
    }
}
