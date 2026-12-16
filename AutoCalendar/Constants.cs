using SQLite;

namespace AutoCalendar.Configuration;

public static class Constants
{
    public const string DatabaseFilename = "AppDatabase.db3";

    public const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite |
        SQLiteOpenFlags.Create;

    public static string DatabasePath =>
        Path.Combine(
            FileSystem.AppDataDirectory,
            DatabaseFilename
        );
}