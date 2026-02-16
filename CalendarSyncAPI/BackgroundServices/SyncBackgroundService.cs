namespace CalendarSyncAPI.BackgroundServices;

/// <summary>
/// Background service for periodic calendar sync. Phase 2/4: Implement polling and sync triggers.
/// </summary>
public class SyncBackgroundService : BackgroundService
{
    private readonly ILogger<SyncBackgroundService> _logger;

    public SyncBackgroundService(ILogger<SyncBackgroundService> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Sync background service started.");
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            // TODO: Query mailboxes by SyncFrequencyMinutes and trigger sync jobs
        }
    }
}
