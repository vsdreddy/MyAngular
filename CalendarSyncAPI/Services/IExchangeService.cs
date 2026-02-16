namespace CalendarSyncAPI.Services;

/// <summary>
/// Phase 2: Exchange/EWS or Microsoft Graph integration.
/// </summary>
public interface IExchangeService
{
    Task<bool> TestConnectionAsync(Guid organizationId, CancellationToken cancellationToken = default);
    // TODO: Calendar, contacts, email retrieval; mailbox monitoring
}
