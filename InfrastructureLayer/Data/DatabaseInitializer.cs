using InfrastructureLayer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace InfrastructureLayer.Data;

public static class DatabaseInitializer
{
    /// <summary>
    /// Applies pending migrations at startup. Intended for local development and demo
    /// environments - production deployments should apply migrations as a separate step.
    /// </summary>
    public static async Task ApplyMigrationsAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseInitializer");

        try
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var pending = await context.Database.GetPendingMigrationsAsync(cancellationToken);

            if (pending.Any())
            {
                logger.LogInformation("Applying {Count} pending migration(s)...", pending.Count());
                await context.Database.MigrateAsync(cancellationToken);
            }
            else
            {
                logger.LogInformation("Database is up to date.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database migration failed. Check the connection string and that SQL Server is reachable.");
            throw;
        }
    }
}
