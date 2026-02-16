namespace CalendarSyncAPI.Services;

/// <summary>
/// Phase 3: Salesforce OAuth and API client.
/// </summary>
public interface ISalesforceService
{
    Task<bool> ValidateConnectionAsync(Guid organizationId, CancellationToken cancellationToken = default);
    // TODO: OAuth flow, Events/Contacts/Activities CRUD, token refresh
}
