using Identity.Data;

namespace Identity.Extensions;

public static class SeedExtensions
{
    public static async Task SeedDatabaseAsync(this WebApplication app)
    {
        var seedEnabled = app.Configuration
            .GetValue<bool>("SeedData:Enabled");

        if (!seedEnabled)
        {
            return;
        }

        using var scope = app.Services.CreateScope();

        var logger = scope.ServiceProvider
            .GetRequiredService<ILogger<IdentitySeedData>>();

        try
        {
            var seedData = scope.ServiceProvider
                .GetRequiredService<IdentitySeedData>();

            await seedData.SeedAsync();

            logger.LogInformation("Database seed completed successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database seed failed.");
            throw;
        }
    }
}
