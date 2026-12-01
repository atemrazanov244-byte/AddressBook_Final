using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AddressBook;

/// <summary>
/// Карточка контакта. Для администратора — редактирование, для пользователя — только просмотр.
/// Внешний вид — в ContactEditForm.Designer.cs (виден в конструкторе).
/// </summary>
public partial class ContactEditForm : Form
{
    private Contact _c;
    private bool _readOnly;

    public int SavedId { get; private set; }

    /// <summary>Нужен конструктору форм Visual Studio.</summary>
    public ContactEditForm()
    {
        InitializeComponent();
    }

    public ContactEditForm(Contact contact, List<ContactGroup> groups, bool readOnly) : this()
    {
        _c = contact;
        _readOnly = readOnly;

        string title = readOnly ? _c.FullName : (contact.Id == 0 ? "Новый контакт" : "Изменение контакта");
        Text = readOnly ? "Контакт" : title;
        lblTitle.Text = title;

        txtLast.Text = _c.LastName;
        txtFirst.Text = _c.FirstName;
        txtMiddle.Text = _c.MiddleName;
        txtPhone.Text = _c.Phone;
        txtEmail.Text = _c.Email;
        txtCity.Text = _c.City;
        txtStreet.Text = _c.Street;
        txtHouse.Text = _c.House;
        txtApt.Text = _c.Apartment;
        txtNotes.Text = _c.Notes ?? "";

        foreach (var box in new[] { txtLast, txtFirst, txtMiddle, txtPhone, txtEmail, txtCity, txtStreet, txtHouse, txtApt, txtNotes })
            box.ReadOnly = readOnly;

        ddGroup.ReadOnly = readOnly;
        ddGroup.Items.Add(new ContactGroup { Id = 0, Name = "Без группы" });
        foreach (var g in groups) ddGroup.Items.Add(g);
        int gi = ddGroup.Items.FindIndex(o => ((ContactGroup)o).Id == _c.GroupId);
        ddGroup.SelectedIndex = gi < 0 ? 0 : gi;

        if (readOnly)
        {
            // Просмотр: одна кнопка «Закрыть» на месте «Сохранить»
            btnSave.Visible = false;
            btnCancel.Text = "Закрыть";
            btnCancel.Kind = ButtonKind.Primary;
            btnCancel.Bounds = btnSave.Bounds;
            AcceptButton = btnCancel;
        }
        btnSave.Click += (s, e) => Save();

        Shown += (s, e) => { if (!_readOnly) txtLast.Focus(); };

        DoubleBuffered = true;
        Dpi.Apply(this);
    }

    private void Fail(string message, InputBox focus)
    {
        lblError.Text = message;
        focus?.Focus();
    }

    private void Save()
    {
        if (_readOnly) return;
        lblError.Text = "";

        string last = txtLast.Text.Trim();
        string first = txtFirst.Text.Trim();
        string phone = txtPhone.Text.Trim();
        string email = txtEmail.Text.Trim();

        if (last.Length == 0) { Fail("Укажите фамилию", txtLast); return; }
        if (first.Length == 0) { Fail("Укажите имя", txtFirst); return; }
        if (phone.Length > 0 && !Regex.IsMatch(phone, @"^\+?[0-9\-\s()]{5,20}$"))
        {
            Fail("Телефон: только цифры, пробелы, скобки, дефис и + в начале", txtPhone);
            return;
        }
        if (email.Length > 0 && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            Fail("Email указан неверно. Пример: name@example.com", txtEmail);
            return;
        }
        if (phone.Length == 0 && email.Length == 0)
        {
            Fail("Укажите телефон или email, чтобы с контактом можно было связаться", txtPhone);
            return;
        }

        _c.LastName = last;
        _c.FirstName = first;
        _c.MiddleName = txtMiddle.Text.Trim();
        _c.Phone = phone;
        _c.Email = email;
        _c.City = txtCity.Text.Trim();
        _c.Street = txtStreet.Text.Trim();
        _c.House = txtHouse.Text.Trim();
        _c.Apartment = txtApt.Text.Trim();
        _c.Notes = txtNotes.Text.Trim();
        _c.GroupId = (ddGroup.SelectedItem as ContactGroup)?.Id ?? 0;

        try
        {
            SavedId = Db.SaveContact(_c);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            Fail(ex.Message, null);
        }
    }
}
