namespace CalendarSyncAPI.Models;

public class SyncItem
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public string? ExchangeItemId { get; set; }
    public string? SalesforceItemId { get; set; }
    public string ItemType { get; set; } = string.Empty; // Event, Contact, Activity
    public DateTime LastModified { get; set; }
    public string SyncStatus { get; set; } = "Synced"; // Synced, Pending, Conflict, Error

    public Organization Organization { get; set; } = null!;
}
