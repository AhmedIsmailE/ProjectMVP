using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Project.Application.Interfaces.Repositories;
using Project.Application.Interfaces.Services;

namespace Project.Infrastructure.Processing;

public sealed class ProcessingJobBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ProcessingJobBackgroundService> _logger;

    private static readonly TimeSpan PollingInterval =
        TimeSpan.FromSeconds(3);

    public ProcessingJobBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<ProcessingJobBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("Processing job background worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var jobRepository = scope.ServiceProvider
                    .GetRequiredService<IProcessingJobRepository>();

                var processingJobService = scope.ServiceProvider
                    .GetRequiredService<IProcessingJobService>();

                var pendingJob = await jobRepository.GetNextPendingAsync(
                    stoppingToken);

                if (pendingJob is null)
                {
                    await Task.Delay(PollingInterval, stoppingToken);
                    continue;
                }

                _logger.LogInformation(
                    "Background worker picked up processing job {JobId}.",
                    pendingJob.Id);

                var result = await processingJobService.ProcessAsync(
                    pendingJob.Id,
                    stoppingToken);

                _logger.LogInformation(
                    "Processing job {JobId} finished with status {Status}.",
                    result.Id,
                    result.Status);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "An unexpected error occurred in the processing job worker.");

                await Task.Delay(PollingInterval, stoppingToken);
            }
        }

        _logger.LogInformation("Processing job background worker stopped.");
    }
}