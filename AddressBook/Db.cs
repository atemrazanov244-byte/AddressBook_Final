using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace AddressBook;

/// <summary>
/// Слой работы с базой данных Microsoft SQL Server.
/// Имя сервера и базы берутся из файла dbconfig.txt рядом с программой.
/// При первом запуске база, таблицы и тестовые данные создаются автоматически.
/// </summary>
public static class Db
{
    public const string DefaultServer = @".\ADDRESSBOOK";
    public const string DefaultDatabase = "AddressBook";

    public static string ServerName { get; private set; } = DefaultServer;
    public static string DatabaseName { get; private set; } = DefaultDatabase;

    static Db()
    {
        LoadConfig();
    }

    // ---------- служебное ----------

    /// <summary>dbconfig.txt: 1-я строка — имя сервера, 2-я (необязательная) — имя базы. Строки с # игнорируются.</summary>
    private static void LoadConfig()
    {
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "dbconfig.txt");
            if (!File.Exists(path)) return;

            var values = File.ReadAllLines(path)
                .Select(l => l.Trim())
                .Where(l => l.Length > 0 && !l.StartsWith("#"))
                .ToList();

            if (values.Count > 0) ServerName = values[0];
            if (values.Count > 1 && Regex.IsMatch(values[1], @"^[A-Za-z0-9_]{1,60}$")) DatabaseName = values[1];
        }
        catch
        {
            // при любой ошибке чтения остаются значения по умолчанию
        }
    }

    private static string ConnectionString(string database) =>
        new SqlConnectionStringBuilder
        {
            DataSource = ServerName,
            InitialCatalog = database,
            IntegratedSecurity = true,          // вход под текущим пользователем Windows
            TrustServerCertificate = true,
            ConnectTimeout = 8
        }.ConnectionString;

    private static SqlConnection Open()
    {
        var conn = new SqlConnection(ConnectionString(DatabaseName));
        conn.Open();
        return conn;
    }

    private static SqlCommand Cmd(SqlConnection conn, string sql, params (string, object)[] ps)
    {
        var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (name, value) in ps)
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    private static void Exec(SqlConnection conn, string sql, params (string, object)[] ps)
    {
        using var cmd = Cmd(conn, sql, ps);
        cmd.ExecuteNonQuery();
    }

    private static string Str(SqlDataReader r, int i) => r.IsDBNull(i) ? "" : r.GetString(i);

    /// <summary>Права проверяются не только в интерфейсе, но и здесь, в слое данных.</summary>
    private static void RequireAdmin()
    {
        if (!Session.IsAdmin)
            throw new UnauthorizedAccessException("Недостаточно прав: действие доступно только администратору.");
    }

    // ---------- создание БД ----------

    private static void EnsureDatabase()
    {
        using var conn = new SqlConnection(ConnectionString("master"));
        conn.Open();
        Exec(conn, @"IF DB_ID(@db) IS NULL
                     BEGIN
                         DECLARE @sql NVARCHAR(MAX) = N'CREATE DATABASE ' + QUOTENAME(@db) + N' COLLATE Cyrillic_General_CI_AS';
                         EXEC (@sql);
                     END", ("@db", DatabaseName));
    }

    public static void Init()
    {
        EnsureDatabase();

        using var conn = Open();

        Exec(conn, @"IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
                     CREATE TABLE dbo.Users (
                         Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
                         Login        NVARCHAR(32)  NOT NULL CONSTRAINT UQ_Users_Login UNIQUE,
                         PasswordHash NVARCHAR(100) NOT NULL,
                         Salt         NVARCHAR(50)  NOT NULL,
                         Role         NVARCHAR(10)  NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'User'))
                     )");

        Exec(conn, @"IF OBJECT_ID(N'dbo.Groups', N'U') IS NULL
                     CREATE TABLE dbo.Groups (
                         Id   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Groups PRIMARY KEY,
                         Name NVARCHAR(50) NOT NULL CONSTRAINT UQ_Groups_Name UNIQUE
                     )");

        Exec(conn, @"IF OBJECT_ID(N'dbo.Contacts', N'U') IS NULL
                     CREATE TABLE dbo.Contacts (
                         Id         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Contacts PRIMARY KEY,
                         LastName   NVARCHAR(60)  NOT NULL,
                         FirstName  NVARCHAR(60)  NOT NULL,
                         MiddleName NVARCHAR(60)  NULL,
                         Phone      NVARCHAR(20)  NULL,
                         Email      NVARCHAR(80)  NULL,
                         City       NVARCHAR(60)  NULL,
                         Street     NVARCHAR(80)  NULL,
                         House      NVARCHAR(10)  NULL,
                         Apartment  NVARCHAR(10)  NULL,
                         GroupId    INT NULL CONSTRAINT FK_Contacts_Groups REFERENCES dbo.Groups(Id) ON DELETE SET NULL,
                         Notes      NVARCHAR(500) NULL
                     )");

        bool firstRun;
        using (var count = Cmd(conn, "SELECT COUNT(*) FROM dbo.Users"))
            firstRun = Convert.ToInt32(count.ExecuteScalar()) == 0;

        foreach (var g in new[] { "Семья", "Друзья", "Работа", "Другое" })
            Exec(conn, "IF NOT EXISTS (SELECT 1 FROM dbo.Groups WHERE Name = @n) INSERT INTO dbo.Groups (Name) VALUES (@n)", ("@n", g));

        if (!firstRun) return;

        // Первый запуск: тестовые учётные записи и контакты
        InsertUser(conn, "admin", "admin123", "Admin");
        InsertUser(conn, "user", "user123", "User");

        var groupIds = new Dictionary<string, int>();
        using (var cmd = Cmd(conn, "SELECT Id, Name FROM dbo.Groups"))
        using (var r = cmd.ExecuteReader())
            while (r.Read()) groupIds[r.GetString(1)] = r.GetInt32(0);

        void Seed(string last, string first, string middle, string phone, string email,
                  string city, string street, string house, string apt, string group, string notes)
        {
            InsertContact(conn, new Contact
            {
                LastName = last, FirstName = first, MiddleName = middle, Phone = phone, Email = email,
                City = city, Street = street, House = house, Apartment = apt,
                GroupId = groupIds[group], Notes = notes
            });
        }

        Seed("Иванов", "Иван", "Иванович", "+7 (900) 123-45-67", "ivanov@example.com", "Москва", "ул. Ленина", "12", "5", "Работа", "Руководитель отдела");
        Seed("Петрова", "Анна", "Сергеевна", "+7 (911) 222-33-44", "petrova@example.com", "Санкт-Петербург", "Невский пр.", "45", "12", "Друзья", "");
        Seed("Сидоров", "Алексей", "Петрович", "+7 (922) 555-66-77", "sidorov@example.com", "Казань", "ул. Баумана", "7", "31", "Семья", "Дядя");
        Seed("Кузнецова", "Мария", "Андреевна", "+7 (933) 111-22-33", "kuznetsova@example.com", "Москва", "ул. Тверская", "18", "40", "Работа", "Бухгалтерия");
        Seed("Смирнов", "Дмитрий", "Олегович", "+7 (944) 987-65-43", "smirnov@example.com", "Екатеринбург", "ул. Мира", "3", "", "Друзья", "");
        Seed("Попова", "Елена", "Викторовна", "+7 (955) 321-54-76", "popova@example.com", "Новосибирск", "Красный пр.", "25", "9", "Семья", "Сестра");
        Seed("Волков", "Сергей", "Николаевич", "+7 (966) 765-43-21", "volkov@example.com", "Самара", "ул. Победы", "14", "2", "Другое", "Сантехник");
        Seed("Морозова", "Ольга", "Игоревна", "+7 (977) 246-80-13", "morozova@example.com", "Москва", "Ленинский пр.", "60", "77", "Работа", "HR-менеджер");
        Seed("Новиков", "Павел", "Александрович", "+7 (988) 135-79-24", "novikov@example.com", "Краснодар", "ул. Красная", "100", "15", "Друзья", "");
        Seed("Фёдорова", "Наталья", "Ивановна", "+7 (999) 864-20-97", "fedorova@example.com", "Санкт-Петербург", "Лиговский пр.", "33", "8", "Семья", "Мама");
    }

    // ---------- пользователи ----------

    private static void InsertUser(SqlConnection conn, string login, string password, string role)
    {
        string salt = PasswordHasher.NewSalt();
        Exec(conn, "INSERT INTO dbo.Users (Login, PasswordHash, Salt, Role) VALUES (@l, @h, @s, @r)",
            ("@l", login), ("@h", PasswordHasher.Hash(password, salt)), ("@s", salt), ("@r", role));
    }

    /// <summary>Проверка логина и пароля. Возвращает пользователя или null.</summary>
    public static User Authenticate(string login, string password)
    {
        using var conn = Open();
        using var cmd = Cmd(conn, "SELECT Id, Login, PasswordHash, Salt, Role FROM dbo.Users WHERE Login = @l", ("@l", login));
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        string hash = r.GetString(2);
        string salt = r.GetString(3);
        if (!PasswordHasher.Verify(password, salt, hash)) return null;

        return new User { Id = r.GetInt32(0), Login = r.GetString(1), Role = r.GetString(4) };
    }

    public static List<User> GetUsers()
    {
        RequireAdmin();
        var list = new List<User>();
        using var conn = Open();
        using var cmd = Cmd(conn, "SELECT Id, Login, Role FROM dbo.Users ORDER BY Id");
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new User { Id = r.GetInt32(0), Login = r.GetString(1), Role = r.GetString(2) });
        return list;
    }

    public static void AddUser(string login, string password, string role)
    {
        RequireAdmin();
        using var conn = Open();
        using (var chk = Cmd(conn, "SELECT COUNT(*) FROM dbo.Users WHERE Login = @l", ("@l", login)))
            if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                throw new InvalidOperationException("Пользователь с таким логином уже существует.");
        InsertUser(conn, login, password, role);
    }

    public static void SetPassword(int userId, string newPassword)
    {
        RequireAdmin();
        string salt = PasswordHasher.NewSalt();
        using var conn = Open();
        Exec(conn, "UPDATE dbo.Users SET PasswordHash = @h, Salt = @s WHERE Id = @id",
            ("@h", PasswordHasher.Hash(newPassword, salt)), ("@s", salt), ("@id", userId));
    }

    public static void SetRole(int userId, string role)
    {
        RequireAdmin();
        using var conn = Open();
        if (role != "Admin" && IsLastAdmin(conn, userId))
            throw new InvalidOperationException("Нельзя снять права у последнего администратора.");
        Exec(conn, "UPDATE dbo.Users SET Role = @r WHERE Id = @id", ("@r", role), ("@id", userId));
    }

    public static void DeleteUser(int userId)
    {
        RequireAdmin();
        using var conn = Open();
        if (IsLastAdmin(conn, userId))
            throw new InvalidOperationException("Нельзя удалить последнего администратора.");
        Exec(conn, "DELETE FROM dbo.Users WHERE Id = @id", ("@id", userId));
    }

    private static bool IsLastAdmin(SqlConnection conn, int userId)
    {
        bool targetIsAdmin;
        using (var c1 = Cmd(conn, "SELECT COUNT(*) FROM dbo.Users WHERE Role = N'Admin' AND Id = @id", ("@id", userId)))
            targetIsAdmin = Convert.ToInt32(c1.ExecuteScalar()) > 0;
        if (!targetIsAdmin) return false;

        using var c2 = Cmd(conn, "SELECT COUNT(*) FROM dbo.Users WHERE Role = N'Admin' AND Id <> @id", ("@id", userId));
        return Convert.ToInt32(c2.ExecuteScalar()) == 0;
    }

    // ---------- группы ----------

    public static List<ContactGroup> GetGroups()
    {
        var list = new List<ContactGroup>();
        using var conn = Open();
        using var cmd = Cmd(conn, "SELECT Id, Name FROM dbo.Groups ORDER BY Id");
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new ContactGroup { Id = r.GetInt32(0), Name = r.GetString(1) });
        return list;
    }

    // ---------- контакты ----------

    public static List<Contact> GetContacts()
    {
        var list = new List<Contact>();
        using var conn = Open();
        using var cmd = Cmd(conn, @"SELECT c.Id, c.LastName, c.FirstName, c.MiddleName, c.Phone, c.Email,
                                           c.City, c.Street, c.House, c.Apartment, c.GroupId, g.Name, c.Notes
                                    FROM dbo.Contacts c
                                    LEFT JOIN dbo.Groups g ON g.Id = c.GroupId
                                    ORDER BY c.LastName, c.FirstName");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Contact
            {
                Id = r.GetInt32(0),
                LastName = Str(r, 1),
                FirstName = Str(r, 2),
                MiddleName = Str(r, 3),
                Phone = Str(r, 4),
                Email = Str(r, 5),
                City = Str(r, 6),
                Street = Str(r, 7),
                House = Str(r, 8),
                Apartment = Str(r, 9),
                GroupId = r.IsDBNull(10) ? 0 : r.GetInt32(10),
                GroupName = Str(r, 11),
                Notes = Str(r, 12)
            });
        }
        return list;
    }

    private static (string, object)[] ContactParams(Contact k) => new (string, object)[]
    {
        ("@ln", k.LastName), ("@fn", k.FirstName), ("@mn", k.MiddleName), ("@ph", k.Phone), ("@em", k.Email),
        ("@ci", k.City), ("@st", k.Street), ("@ho", k.House), ("@ap", k.Apartment),
        ("@gr", k.GroupId > 0 ? (object)k.GroupId : null), ("@no", k.Notes)
    };

    private static int InsertContact(SqlConnection conn, Contact k)
    {
        using var cmd = Cmd(conn, @"INSERT INTO dbo.Contacts (LastName, FirstName, MiddleName, Phone, Email, City, Street, House, Apartment, GroupId, Notes)
                                    VALUES (@ln, @fn, @mn, @ph, @em, @ci, @st, @ho, @ap, @gr, @no);
                                    SELECT CAST(SCOPE_IDENTITY() AS INT);", ContactParams(k));
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>Добавляет (Id = 0) или обновляет контакт. Возвращает Id записи.</summary>
    public static int SaveContact(Contact k)
    {
        RequireAdmin();
        using var conn = Open();
        if (k.Id == 0)
            return InsertContact(conn, k);

        var ps = ContactParams(k).Append(("@id", (object)k.Id)).ToArray();
        Exec(conn, @"UPDATE dbo.Contacts SET LastName = @ln, FirstName = @fn, MiddleName = @mn, Phone = @ph, Email = @em,
                                             City = @ci, Street = @st, House = @ho, Apartment = @ap, GroupId = @gr, Notes = @no
                     WHERE Id = @id", ps);
        return k.Id;
    }

    public static void DeleteContact(int id)
    {
        RequireAdmin();
        using var conn = Open();
        Exec(conn, "DELETE FROM dbo.Contacts WHERE Id = @id", ("@id", id));
    }
}
