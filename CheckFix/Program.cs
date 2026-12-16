using CheckFix.DBContext;
using CheckFix.Services;

namespace CheckFix
{
<<<<<<< HEAD
    /// <summary>Configures persistence, authenticates the user, and launches the main workspace.</summary>
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static async Task Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
<<<<<<< HEAD
            if (!MySqlPersistence.IsConfigured)
            {
                MessageBox.Show("Set CHECKFIX_MYSQL to a MySQL connection string for the checkfix database before starting the app.",
                    "MySQL configuration required", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            CheckFixManager manager = new(new MySqlCheckFixContext());
=======
            CheckFixStore.EnsureSeeded();

            CheckFixManager manager = MySqlPersistence.IsConfigured
                ? new CheckFixManager(new MySqlCheckFixContext())
                : new CheckFixManager(new InMemoryCheckFixRepository());
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
            try
            {
                await manager.InitializeAsync();
            }
            catch (Exception ex)
            {
                MySqlPersistence.MarkReady(false);
<<<<<<< HEAD
                MessageBox.Show("MySQL could not be initialized. The application cannot continue without the checkfix database.\n\n" + ex.Message,
                    "MySQL connection failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (CheckFixStore.Users.Count == 0 && !await CreateFirstManagerAsync()) return;
=======
                if (manager.IsPersistent)
                {
                    MessageBox.Show("MySQL could not be initialized. The app will continue in temporary in-memory mode.\n\n" + ex.Message,
                        "MySQL connection failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    manager = new CheckFixManager(new InMemoryCheckFixRepository());
                    await manager.InitializeAsync();
                }
            }
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
            CheckFixManager.Use(manager);

            using LoginForm login = new();
            if (login.ShowDialog() == DialogResult.OK && login.SignedInUser is UserAccount signedInUser)
                Application.Run(new Form1(signedInUser));
            if (manager.IsPersistent)
            {
                try { await manager.SaveChangesAsync(); }
                catch (Exception ex) { MessageBox.Show("The latest changes could not be saved to MySQL.\n\n" + ex.Message, "Database save failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
<<<<<<< HEAD

        private static async Task<bool> CreateFirstManagerAsync()
        {
            while (CheckFixStore.Users.Count == 0)
            {
                if (!EntryDialogForm.TryShow(null!, "Set up the first shop manager", out Dictionary<string, string> values,
                    new EntryField("username", "Username", "text"),
                    new EntryField("display", "Manager name", "text"),
                    new EntryField("department", "Department", "text"),
                    new EntryField("password", "Password — use at least 8 characters", "password"),
                    new EntryField("confirm", "Confirm password", "password")))
                    return false;

                string username = values["username"].Trim();
                string displayName = values["display"].Trim();
                string department = values["department"].Trim();
                string password = values["password"];
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(displayName) ||
                    string.IsNullOrWhiteSpace(department) || password.Length < 8 || password != values["confirm"])
                {
                    MessageBox.Show("Enter a username, manager name, department, matching passwords, and a password with at least 8 characters.",
                        "Manager setup incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    continue;
                }

                UserAccount account = UserAccount.Create("U-001", username, password, displayName, "Admin / Shop Manager", department);
                try
                {
                    await MySqlPersistence.CreateInitialManagerAsync(account);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("The manager account could not be created.\n\n" + ex.Message,
                        "Manager setup failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return true;
        }
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    }
}
