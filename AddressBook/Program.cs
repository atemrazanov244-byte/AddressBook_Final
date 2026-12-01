namespace AddressBook;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            Db.Init();   // создаёт базу, таблицы и тестовые данные при первом запуске
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Не удалось подключиться к базе данных.\n\n" +
                "Сервер: " + Db.ServerName + "\nБаза: " + Db.DatabaseName + "\n\n" + ex.Message + "\n\n" +
                "Проверьте, что служба SQL Server запущена и что имя сервера указано верно " +
                "(файл dbconfig.txt рядом с программой).",
                "Адресная книга", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Цикл: вход -> работа -> выход из учётной записи -> снова вход
        while (true)
        {
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK) return;
            }

            var main = new MainForm();
            Application.Run(main);
            bool logout = main.LoggedOut;
            main.Dispose();
            Session.CurrentUser = null;
            if (!logout) return;
        }
    }
}
