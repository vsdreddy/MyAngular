namespace CalendarSyncAPI.Services;

/// <summary>
/// Phase 4: Bi-directional sync engine.
/// </summary>
public interface ISyncService
{
    Task StartSyncAsync(Guid organizationId, Guid? mailboxId, CancellationToken cancellationToken = default);
    // TODO: Field mapping, conflict resolution, logging
}
