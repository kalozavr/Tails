using Microsoft.Extensions.Options;
using Tails.Application.Options;
using Tails.Application.Pets;

namespace Tails.API.BackgroundServices;

public class UnusedPetPhotosCleanupBackgroundService(
    IServiceScopeFactory serviceScopeFactory,
    IOptions<PetPhotosOptions> petPhotosOptions,
    ILogger<UnusedPetPhotosCleanupBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromHours(Math.Max(1, petPhotosOptions.Value.CleanupIntervalHours));
        logger.LogInformation(
            "Unused pet photos cleanup background service started. Interval is {IntervalHours} hours",
            interval.TotalHours);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = serviceScopeFactory.CreateScope();
                var cleanupHandler = scope.ServiceProvider.GetRequiredService<CleanUnusedPetPhotosHandler>();
                await cleanupHandler.ExecuteAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Unused pet photos cleanup failed");
            }

            await Task.Delay(interval, stoppingToken);
        }
    }
}
