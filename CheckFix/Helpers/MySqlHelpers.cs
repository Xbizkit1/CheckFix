using MySqlConnector;

namespace CheckFix.Helpers;

internal static class MySqlHelpers
{
    public static string GetConnectionString()
    {
        string? value = Environment.GetEnvironmentVariable("CHECKFIX_MYSQL");
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException("Set CHECKFIX_MYSQL to a MySQL connection string before enabling database storage.");
        return value.Trim();
    }

    public static MySqlConnection CreateConnection() => new(GetConnectionString());
}
