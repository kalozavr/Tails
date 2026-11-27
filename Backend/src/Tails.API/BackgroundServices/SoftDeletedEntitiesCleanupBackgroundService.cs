using Tails.Application.Volunteers;

namespace Tails.API.BackgroundServices;

public class SoftDeletedEntitiesCleanupBackgroundService(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<SoftDeletedEntitiesCleanupBackgroundService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(24);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Soft delete cleanup background service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = serviceScopeFactory.CreateScope();
                var cleanupHandler = scope.ServiceProvider.GetRequiredService<ExpiredSoftDeleteCleanupHandler>();
                await cleanupHandler.ExecuteAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Soft delete cleanup failed");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }
}