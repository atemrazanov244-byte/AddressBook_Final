using System.Drawing;
using System.Windows.Forms;

namespace AddressBook;

/// <summary>Управление учётными записями (только для администратора). Внешний вид — в UsersForm.Designer.cs.</summary>
public partial class UsersForm : Form
{
    public UsersForm()
    {
        InitializeComponent();
        if (Dpi.IsDesignTime) return;

        DoubleBuffered = true;
        Theme.StyleGrid(grid);

        grid.SelectionChanged += (s, e) => UpdateButtons();
        btnAdd.Click += (s, e) => AddUser();
        btnPassword.Click += (s, e) => ChangePassword();
        btnRole.Click += (s, e) => ToggleRole();
        btnDelete.Click += (s, e) => DeleteUser();
        Load += (s, e) => LoadUsers();

        Dpi.Apply(this);
    }

    private User Selected => grid.CurrentRow?.Tag as User;

    private void LoadUsers(int selectId = 0)
    {
        List<User> users;
        try
        {
            users = Db.GetUsers();
        }
        catch (Exception ex)
        {
            ShowError(ex);
            return;
        }

        if (selectId == 0 && Selected != null) selectId = Selected.Id;

        grid.Rows.Clear();
        foreach (var u in users)
        {
            int i = grid.Rows.Add(u.Login, u.RoleTitle);
            grid.Rows[i].Tag = u;
            if (u.Id == selectId)
            {
                grid.CurrentCell = grid.Rows[i].Cells[0];
                grid.Rows[i].Selected = true;
            }
        }
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        bool has = Selected != null;
        btnPassword.Enabled = has;
        btnRole.Enabled = has;
        btnDelete.Enabled = has;
    }

    private void AddUser()
    {
        using var form = new UserEditForm(UserEditMode.Add, null);
        if (form.ShowDialog(this) == DialogResult.OK) LoadUsers();
    }

    private void ChangePassword()
    {
        var user = Selected;
        if (user == null) return;
        using var form = new UserEditForm(UserEditMode.Password, user);
        form.ShowDialog(this);
    }

    private void ToggleRole()
    {
        var user = Selected;
        if (user == null) return;

        if (user.Id == Session.CurrentUser.Id)
        {
            MessageBox.Show(this, "Нельзя менять роль своей учётной записи.", "Пользователи",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string newRole = user.IsAdmin ? "User" : "Admin";
        string newTitle = newRole == "Admin" ? "Администратор" : "Пользователь";
        var answer = MessageBox.Show(this, "Назначить пользователю «" + user.Login + "» роль «" + newTitle + "»?",
            "Смена роли", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        try
        {
            Db.SetRole(user.Id, newRole);
            LoadUsers(user.Id);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void DeleteUser()
    {
        var user = Selected;
        if (user == null) return;

        if (user.Id == Session.CurrentUser.Id)
        {
            MessageBox.Show(this, "Нельзя удалить свою учётную запись.", "Пользователи",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var answer = MessageBox.Show(this, "Удалить пользователя «" + user.Login + "»?",
            "Удаление пользователя", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;

        try
        {
            Db.DeleteUser(user.Id);
            LoadUsers();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void ShowError(Exception ex)
    {
        MessageBox.Show(this, ex.Message, "Пользователи", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
