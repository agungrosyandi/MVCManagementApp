using Microsoft.EntityFrameworkCore;
using Plugin.Datastore.SQL.Database;

namespace MVCApp.Extensions;

public static class DatabaseExtensions
{
    public static async Task ApplyMigrationsAsync(this WebApplication app)
    {
        using IServiceScope scope = app.Services.CreateScope();

        await using AppDbContext applicationDbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await using AppIdentityDbContext identityDbContext = scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>();

        try
        {
            await applicationDbContext.Database.MigrateAsync();
            app.Logger.LogInformation("Application Database system migration applied successfullly");

            await identityDbContext.Database.MigrateAsync();
            app.Logger.LogInformation("Identiity Database migration applied successfullly");
        }
        catch (Exception e)
        {
            app.Logger.LogError(e, "error while apply database migrations");
        }
    }
}
