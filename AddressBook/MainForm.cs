using System.Drawing;
using System.Windows.Forms;

namespace AddressBook;

/// <summary>
/// Главное окно: список контактов, поиск, фильтр по группам.
/// Внешний вид — в MainForm.Designer.cs (виден в конструкторе). Администратор видит кнопки изменения.
/// </summary>
public partial class MainForm : Form
{
    public bool LoggedOut { get; private set; }

    private List<Contact> _all = new List<Contact>();
    private List<ContactGroup> _groups = new List<ContactGroup>();
    private bool _loading;

    public MainForm()
    {
        InitializeComponent();
        if (Dpi.IsDesignTime || Session.CurrentUser == null) return;

        DoubleBuffered = true;

        var user = Session.CurrentUser;
        lblUser.Text = user.Login + "\n" + user.RoleTitle;
        btnAdd.Visible = Session.IsAdmin;
        btnEdit.Visible = Session.IsAdmin;
        btnDelete.Visible = Session.IsAdmin;
        btnUsers.Visible = Session.IsAdmin;

        Theme.StyleGrid(grid);

        pnlHeader.Resize += (s, e) => LayoutHeader();
        pnlToolbar.Resize += (s, e) => LayoutToolbar();
        btnLogout.Click += (s, e) => { LoggedOut = true; Close(); };

        txtSearch.TextChanged += (s, e) => { if (!_loading) ApplyFilter(); };
        ddGroup.SelectedIndexChanged += (s, e) => { if (!_loading) ApplyFilter(); };

        btnProfile.Click += (s, e) => ShowProfile();
        btnAdd.Click += (s, e) => AddContact();
        btnEdit.Click += (s, e) => EditContact();
        btnDelete.Click += (s, e) => DeleteContact();
        btnUsers.Click += (s, e) => ManageUsers();

        grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenSelected(); };
        grid.SelectionChanged += (s, e) => UpdateButtons();
        grid.KeyDown += Grid_KeyDown;

        Dpi.Apply(this);
        Load += (s, e) => { LayoutHeader(); LayoutToolbar(); LoadData(); };
    }

    // ---------- раскладка шапки и панели инструментов ----------

    private void LayoutHeader()
    {
        int pad = Dpi.S(28);
        int gap = Dpi.S(12);
        int w = pnlHeader.ClientSize.Width;
        int h = pnlHeader.ClientSize.Height;

        lblTitle.Location = new Point(pad, (h - lblTitle.Height) / 2);
        btnLogout.Location = new Point(w - pad - btnLogout.Width, (h - btnLogout.Height) / 2);
        lblUser.Location = new Point(btnLogout.Left - gap - lblUser.Width, (h - lblUser.Height) / 2);
    }

    private void LayoutToolbar()
    {
        int pad = Dpi.S(28);
        int gap = Dpi.S(10);
        int w = pnlToolbar.ClientSize.Width;
        int h = pnlToolbar.ClientSize.Height;

        // кнопки справа налево
        int x = w - pad;
        foreach (var b in new[] { btnUsers, btnDelete, btnEdit, btnAdd, btnProfile })
        {
            if (!b.Visible) continue;
            x -= b.Width;
            b.Location = new Point(x, (h - b.Height) / 2);
            x -= gap;
        }

        // всё оставшееся слева отдаём поиску и списку групп
        int free = x - pad;
        int searchWidth = Math.Min(Dpi.S(340), free - ddGroup.Width - gap);
        searchWidth = Math.Max(searchWidth, Dpi.S(140));
        txtSearch.Width = searchWidth;
        txtSearch.Location = new Point(pad, (h - txtSearch.Height) / 2);
        ddGroup.Location = new Point(txtSearch.Right + gap, (h - ddGroup.Height) / 2);
    }

    // ---------- данные ----------

    private void LoadData(int selectId = 0)
    {
        try
        {
            _groups = Db.GetGroups();
            _all = Db.GetContacts();
        }
        catch (Exception ex)
        {
            ShowError(ex);
            return;
        }

        int previousGroup = (ddGroup.SelectedItem as ContactGroup)?.Id ?? 0;

        _loading = true;
        ddGroup.Items.Clear();
        ddGroup.Items.Add(new ContactGroup { Id = 0, Name = "Все группы" });
        foreach (var g in _groups) ddGroup.Items.Add(g);

        int index = ddGroup.Items.FindIndex(o => ((ContactGroup)o).Id == previousGroup);
        ddGroup.SelectedIndex = index < 0 ? 0 : index;
        _loading = false;

        ApplyFilter(selectId);
    }

    private void ApplyFilter(int selectId = 0)
    {
        if (selectId == 0 && grid.CurrentRow?.Tag is Contact current)
            selectId = current.Id;

        int groupId = (ddGroup.SelectedItem as ContactGroup)?.Id ?? 0;
        string[] tokens = txtSearch.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        var rows = _all.Where(c =>
                (groupId == 0 || c.GroupId == groupId) &&
                tokens.All(t => c.SearchText.IndexOf(t, StringComparison.CurrentCultureIgnoreCase) >= 0))
            .ToList();

        grid.SuspendLayout();
        grid.Rows.Clear();
        foreach (var c in rows)
        {
            int i = grid.Rows.Add(c.FullName, c.Phone, c.Email, c.Address, c.GroupName);
            grid.Rows[i].Tag = c;
        }

        DataGridViewRow target = null;
        foreach (DataGridViewRow r in grid.Rows)
        {
            if (r.Tag is Contact c && c.Id == selectId) { target = r; break; }
        }
        if (target == null && grid.Rows.Count > 0) target = grid.Rows[0];
        if (target != null)
        {
            grid.CurrentCell = target.Cells[0];
            target.Selected = true;
        }
        grid.ResumeLayout();

        lblStatus.Text = rows.Count == _all.Count
            ? "Контактов: " + _all.Count
            : "Найдено " + rows.Count + " из " + _all.Count;
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        bool has = grid.CurrentRow != null;
        btnProfile.Enabled = has;
        btnEdit.Enabled = has;
        btnDelete.Enabled = has;
    }

    // ---------- действия ----------

    private void AddContact()
    {
        if (!Session.IsAdmin) return;
        OpenEditor(new Contact());
    }

    private void EditContact()
    {
        if (!Session.IsAdmin) return;
        if (grid.CurrentRow?.Tag is Contact c) OpenEditor(c);
    }

    /// <summary>Визитка: все данные выбранного контакта (доступна всем ролям).</summary>
    private void ShowProfile()
    {
        if (grid.CurrentRow?.Tag is not Contact c) return;
        using var form = new ProfileForm(c);
        form.ShowDialog(this);
    }

    /// <summary>Двойной клик или Enter: админу открывает редактирование, пользователю — визитку.</summary>
    private void OpenSelected()
    {
        if (Session.IsAdmin) EditContact();
        else ShowProfile();
    }

    private void OpenEditor(Contact source)
    {
        using var form = new ContactEditForm(source.Clone(), _groups, !Session.IsAdmin);
        if (form.ShowDialog(this) == DialogResult.OK)
            LoadData(form.SavedId);
    }

    private void DeleteContact()
    {
        if (!Session.IsAdmin) return;
        if (grid.CurrentRow?.Tag is not Contact c) return;

        var answer = MessageBox.Show(this,
            "Удалить контакт «" + c.FullName + "»?\nЭто действие нельзя отменить.",
            "Удаление контакта", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;

        try
        {
            Db.DeleteContact(c.Id);
            LoadData();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void ManageUsers()
    {
        if (!Session.IsAdmin) return;
        using var form = new UsersForm();
        form.ShowDialog(this);
    }

    private void Grid_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            OpenSelected();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Delete)
        {
            DeleteContact();
            e.Handled = true;
        }
    }

    private void ShowError(Exception ex)
    {
        MessageBox.Show(this, ex.Message, "Адресная книга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
