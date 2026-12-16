using MySqlConnector;

namespace CheckFix.Helpers;

internal static class MySqlHelpers
{
    public static string GetConnectionString()
    {
        string? value = Environment.GetEnvironmentVariable("CHECKFIX_MYSQL");
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException("Set CHECKFIX_MYSQL to a MySQL connection string before enabling database storage.");
<<<<<<< HEAD
        MySqlConnectionStringBuilder builder = new(value.Trim()) { Database = "checkfix" };
        return builder.ConnectionString;
=======
        return value.Trim();
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    }

    public static MySqlConnection CreateConnection() => new(GetConnectionString());
}
