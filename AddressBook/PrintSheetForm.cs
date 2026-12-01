using System.Drawing;
using System.Windows.Forms;

namespace AddressBook;

/// <summary>Окно «Распечатка»: данные контакта на белом листе, как будто они напечатаны.</summary>
public partial class PrintSheetForm : Form
{
    /// <summary>Нужен конструктору форм Visual Studio.</summary>
    public PrintSheetForm()
    {
        InitializeComponent();
    }

    public PrintSheetForm(Contact contact) : this()
    {
        Text = "Распечатка — " + contact.FullName;

        lblName.Text = contact.FullName;
        lblGroup.Text = "Группа: " + (string.IsNullOrWhiteSpace(contact.GroupName) ? "без группы" : contact.GroupName);

        Fill(valPhone, contact.Phone);
        Fill(valEmail, contact.Email);
        Fill(valAddress, contact.Address);
        Fill(valNotes, contact.Notes);

        lblPrinted.Text = "Распечатано: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");

        DoubleBuffered = true;
        Dpi.Apply(this);
    }

    private static void Fill(Label label, string value)
    {
        label.Text = string.IsNullOrWhiteSpace(value) ? "—" : value.Trim();
    }
}
