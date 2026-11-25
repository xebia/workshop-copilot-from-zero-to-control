using Microsoft.Data.Sqlite;

namespace FlightDispatch.Web.Data;

public static class SqliteConnectionStringResolver
{
    public static string ResolveToContentRoot(string connectionString, string contentRootPath)
    {
        var sqliteBuilder = new SqliteConnectionStringBuilder(connectionString);
        if (!Path.IsPathRooted(sqliteBuilder.DataSource))
        {
            sqliteBuilder.DataSource = Path.GetFullPath(Path.Combine(contentRootPath, sqliteBuilder.DataSource));
        }

        var directory = Path.GetDirectoryName(sqliteBuilder.DataSource);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        return sqliteBuilder.ToString();
    }

    public static string GetDataSourcePath(string connectionString)
        => new SqliteConnectionStringBuilder(connectionString).DataSource;
}
