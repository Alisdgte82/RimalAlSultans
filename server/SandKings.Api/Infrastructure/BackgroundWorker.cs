using System.Text.Json;
using SandKings.Api.Services;

namespace SandKings.Api.Infrastructure;

public sealed class BackgroundWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<BackgroundWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = scopeFactory.CreateScope();
            var jobs = scope.ServiceProvider.GetRequiredService<IBackgroundJobService>();
            var building = scope.ServiceProvider.GetRequiredService<IBuildingService>();
            var army = scope.ServiceProvider.GetRequiredService<IArmyService>();

            var owner = $"worker-{Environment.MachineName}-{Environment.ProcessId}";
            var job = await jobs.ClaimNextAsync(owner, TimeSpan.FromMinutes(5), stoppingToken);

            if (job is null)
            {
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                continue;
            }

            try
            {
                using var payload = JsonDocument.Parse(job.PayloadJson);
                var root = payload.RootElement;

                if (job.JobType == "building.complete")
                {
                    var playerId = root.GetProperty("playerId").GetGuid();
                    var buildingId = root.GetProperty("buildingId").GetGuid();
                    var result = await building.CompleteUpgradeAsync(playerId, buildingId, stoppingToken);
                    await jobs.CompleteAsync(job.Id, owner, stoppingToken);
                    if (!result.Applied)
                        logger.LogInformation("Building job {JobId} complete returned {Error}", job.Id, result.Error);
                }
                else if (job.JobType == "army.complete")
                {
                    var playerId = root.GetProperty("playerId").GetGuid();
                    var queueId = root.GetProperty("queueId").GetGuid();
                    var result = await army.CompleteTrainingAsync(playerId, queueId, stoppingToken);
                    await jobs.CompleteAsync(job.Id, owner, stoppingToken);
                    if (!result.Applied)
                        logger.LogInformation("Army job {JobId} complete returned {Error}", job.Id, result.Error);
                }
                else
                {
                    await jobs.ReleaseAsync(job.Id, owner, false, stoppingToken);
                    logger.LogWarning("Unknown background job type {JobType}", job.JobType);
                }
            }
            catch (Exception exception)
            {
                await jobs.ReleaseAsync(job.Id, owner, true, stoppingToken);
                logger.LogError(exception, "Background job {JobId} failed", job.Id);
            }

            await Task.Delay(TimeSpan.FromMilliseconds(100), stoppingToken);
        }
    }
}
