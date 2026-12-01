namespace AddressBook;

/// <summary>Учётная запись пользователя программы.</summary>
public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string Role { get; set; } = "User";   // "Admin" или "User"

    public bool IsAdmin => Role == "Admin";
    public string RoleTitle => IsAdmin ? "Администратор" : "Пользователь";
}

/// <summary>Группа контактов (Семья, Друзья, Работа ...).</summary>
public class ContactGroup
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public override string ToString() => Name;
}

/// <summary>Запись адресной книги.</summary>
public class Contact
{
    public int Id { get; set; }
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string MiddleName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string City { get; set; } = "";
    public string Street { get; set; } = "";
    public string House { get; set; } = "";
    public string Apartment { get; set; } = "";
    public int GroupId { get; set; }              // 0 = без группы
    public string GroupName { get; set; } = "";
    public string Notes { get; set; } = "";

    public string FullName =>
        string.Join(" ", new[] { LastName, FirstName, MiddleName }.Where(s => !string.IsNullOrWhiteSpace(s)));

    public string Address
    {
        get
        {
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(City)) parts.Add(City);
            if (!string.IsNullOrWhiteSpace(Street)) parts.Add(Street);
            if (!string.IsNullOrWhiteSpace(House)) parts.Add("д. " + House);
            if (!string.IsNullOrWhiteSpace(Apartment)) parts.Add("кв. " + Apartment);
            return string.Join(", ", parts);
        }
    }

    /// <summary>Строка, по которой работает поиск.</summary>
    public string SearchText =>
        string.Join(" ", LastName, FirstName, MiddleName, Phone, Email, City, Street, House, Apartment, GroupName, Notes);

    public Contact Clone() => (Contact)MemberwiseClone();
}

/// <summary>Текущий вошедший пользователь.</summary>
public static class Session
{
    public static User CurrentUser { get; set; }

    public static bool IsAdmin => CurrentUser != null && CurrentUser.IsAdmin;
}
