namespace CalendarSyncAPI.Models;

public class Organization
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SubscriptionTier { get; set; } = "Standard"; // e.g. Free, Standard, Enterprise
    public DateTime CreatedDate { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Settings { get; set; } // JSON for tenant-specific configuration

    // Navigation properties
    public ICollection<ExchangeConfiguration> ExchangeConfigurations { get; set; } = new List<ExchangeConfiguration>();
    public ICollection<Mailbox> Mailboxes { get; set; } = new List<Mailbox>();
    public ICollection<SalesforceConfiguration> SalesforceConfigurations { get; set; } = new List<SalesforceConfiguration>();
    public ICollection<SyncLog> SyncLogs { get; set; } = new List<SyncLog>();
    public ICollection<FieldMapping> FieldMappings { get; set; } = new List<FieldMapping>();
    public ICollection<SyncItem> SyncItems { get; set; } = new List<SyncItem>();
}
