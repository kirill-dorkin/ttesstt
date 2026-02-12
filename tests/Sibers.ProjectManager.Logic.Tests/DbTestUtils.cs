using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Sibers.ProjectManager.Data.Persistence;

namespace Sibers.ProjectManager.Logic.Tests;

internal static class DbTestUtils
{
    public static async Task<(SqliteConnection Connection, AppDbContext Db)> CreateSqliteInMemoryDbAsync()
    {
        var connection = new SqliteConnection("Filename=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .EnableSensitiveDataLogging()
            .Options;

        var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        return (connection, db);
    }
}

