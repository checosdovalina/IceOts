using Microsoft.EntityFrameworkCore;

namespace OtsEval.Infrastructure.Data;

/// <summary>
/// Aplica migraciones EF. No borra la base. SQLite legado (EnsureCreated) solo sella
/// la primera migración y deja aplicar las siguientes (ALTER).
/// </summary>
public static class SchemaUpgrade
{
    public static async Task ApplyAsync(AppDbContext db)
    {
        if (db.Database.IsSqlite() && await SqliteHasApplicationTablesAsync(db))
        {
            var applied = (await db.Database.GetAppliedMigrationsAsync()).ToList();
            if (applied.Count == 0)
            {
                var first = db.Database.GetMigrations().FirstOrDefault();
                if (first is not null)
                    await StampAppliedAsync(db, new[] { first });
            }
        }

        try
        {
            await db.Database.MigrateAsync();
        }
        catch (Exception ex) when (LooksLikePreexistingSchema(ex))
        {
            var pending = (await db.Database.GetPendingMigrationsAsync()).ToList();
            if (pending.Count > 0)
                await StampAppliedAsync(db, pending);
        }
    }

    private static async Task<bool> SqliteHasApplicationTablesAsync(AppDbContext db)
    {
        await db.Database.OpenConnectionAsync();
        var conn = db.Database.GetDbConnection();
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name IN ('AspNetRoles','OperatorProfiles')";
        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(result) > 0;
    }

    private static bool LooksLikePreexistingSchema(Exception ex)
    {
        var text = ex.ToString();
        return text.Contains("already exists", StringComparison.OrdinalIgnoreCase)
               || text.Contains("ya existe", StringComparison.OrdinalIgnoreCase);
    }

    private static async Task StampAppliedAsync(AppDbContext db, IReadOnlyList<string> pending)
    {
        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
                "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
                "ProductVersion" TEXT NOT NULL
            );
            """);

        foreach (var id in pending)
        {
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"""
                INSERT OR IGNORE INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
                VALUES ({id}, {"8.0.8"});
                """);
        }
    }
}
