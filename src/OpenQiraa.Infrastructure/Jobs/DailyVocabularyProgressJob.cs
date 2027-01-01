using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenQiraa.Application.Vocabulary.Progress;

namespace OpenQiraa.Infrastructure.Jobs;

public sealed class DailyVocabularyProgressJob : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DailyVocabularyProgressJob> _logger;

    public DailyVocabularyProgressJob(
        IServiceScopeFactory scopeFactory,
        ILogger<DailyVocabularyProgressJob> logger
    )
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var handler =
                    scope.ServiceProvider.GetRequiredService<CreateDailyVocabularyProgressHandler>();
                int createdCount = await handler.HandleAsync(stoppingToken);
                _logger.LogInformation(
                    "Daily vocabulary progress job: {CreatedCount} snapshots created",
                    createdCount
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Daily vocabulary progress job failed");
            }
        }
    }
}
