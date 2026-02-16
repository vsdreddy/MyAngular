namespace CalendarSyncAPI.Models;

public class Mailbox
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public string EmailAddress { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string MailboxType { get; set; } = "User"; // User, Shared, Room
    public string SyncStatus { get; set; } = "Active"; // Active, Paused, Error
    public DateTime? LastSyncTimestamp { get; set; }
    public int SyncFrequencyMinutes { get; set; } = 15;
    public string? LastErrorMessage { get; set; }
    public DateTime CreatedDate { get; set; }

    public Organization Organization { get; set; } = null!;
    public ICollection<SyncLog> SyncLogs { get; set; } = new List<SyncLog>();
}
