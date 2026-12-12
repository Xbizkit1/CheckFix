using CheckFix.DBContext;
using CheckFix.Services;

namespace CheckFix
{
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
            CheckFixStore.EnsureSeeded();

            CheckFixManager manager = MySqlPersistence.IsConfigured
                ? new CheckFixManager(new MySqlCheckFixContext())
                : new CheckFixManager(new InMemoryCheckFixRepository());
            try
            {
                await manager.InitializeAsync();
            }
            catch (Exception ex)
            {
                MySqlPersistence.MarkReady(false);
                if (manager.IsPersistent)
                {
                    MessageBox.Show("MySQL could not be initialized. The app will continue in temporary in-memory mode.\n\n" + ex.Message,
                        "MySQL connection failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    manager = new CheckFixManager(new InMemoryCheckFixRepository());
                    await manager.InitializeAsync();
                }
            }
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
    }
}
