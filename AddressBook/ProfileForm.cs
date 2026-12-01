using System.Drawing;
using System.Windows.Forms;

namespace AddressBook;

/// <summary>Визитка контакта: все данные выбранного человека в одном окне (только просмотр).</summary>
public partial class ProfileForm : Form
{
    private Contact _contact;

    /// <summary>Нужен конструктору форм Visual Studio.</summary>
    public ProfileForm()
    {
        InitializeComponent();
    }

    public ProfileForm(Contact contact) : this()
    {
        _contact = contact;
        btnPrint.Click += (s, e) =>
        {
            using var sheet = new PrintSheetForm(_contact);
            sheet.ShowDialog(this);
        };

        Text = "Визитка — " + contact.FullName;

        avatar.Initials = Initials(contact);
        lblName.Text = contact.FullName;
        lblGroup.Text = string.IsNullOrWhiteSpace(contact.GroupName) ? "Без группы" : contact.GroupName;

        Fill(valPhone, contact.Phone);
        Fill(valEmail, contact.Email);
        Fill(valAddress, contact.Address);
        Fill(valNotes, contact.Notes);

        DoubleBuffered = true;
        Dpi.Apply(this);
    }

    /// <summary>Пустые поля показываются серым прочерком.</summary>
    private static void Fill(Label label, string value)
    {
        bool empty = string.IsNullOrWhiteSpace(value);
        label.Text = empty ? "—" : value.Trim();
        label.ForeColor = empty ? Theme.Disabled : Theme.Text;
    }

    private static string Initials(Contact c)
    {
        string a = string.IsNullOrWhiteSpace(c.LastName) ? "" : c.LastName.Trim().Substring(0, 1);
        string b = string.IsNullOrWhiteSpace(c.FirstName) ? "" : c.FirstName.Trim().Substring(0, 1);
        return (a + b).ToUpper();
    }
}
