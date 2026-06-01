using ChatApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.API.Extensions;

public static class DevelopmentDatabaseExtensions
{
    public static async Task EnsureDevelopmentSchemaAsync(this ChatDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        await db.Database.ExecuteSqlRawAsync("""
            IF COL_LENGTH('Users', 'Role') IS NULL
            BEGIN
                ALTER TABLE [Users] ADD [Role] nvarchar(max) NOT NULL CONSTRAINT DF_Users_Role DEFAULT 'User';
            END
            """);

        await db.Database.ExecuteSqlRawAsync("""
            IF COL_LENGTH('Messages', 'AttachmentUrl') IS NULL
            BEGIN
                ALTER TABLE [Messages] ADD [AttachmentUrl] nvarchar(max) NULL;
            END
            """);

        await db.Database.ExecuteSqlRawAsync("""
            IF COL_LENGTH('Messages', 'AttachmentType') IS NULL
            BEGIN
                ALTER TABLE [Messages] ADD [AttachmentType] nvarchar(max) NULL;
            END
            """);

        await db.Database.ExecuteSqlRawAsync("""
            IF COL_LENGTH('Messages', 'ReadAt') IS NULL
            BEGIN
                ALTER TABLE [Messages] ADD [ReadAt] datetime2 NULL;
            END
            """);
    }
}
