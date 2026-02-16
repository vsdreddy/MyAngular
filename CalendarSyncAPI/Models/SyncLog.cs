namespace CalendarSyncAPI.Models;

public class SyncLog
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid? MailboxId { get; set; }
    public string SyncType { get; set; } = string.Empty; // Events, Contacts, Emails
    public string Status { get; set; } = string.Empty; // Success, Failed, Partial
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int ItemsProcessed { get; set; }
    public string? ErrorMessage { get; set; }

    public Organization Organization { get; set; } = null!;
    public Mailbox? Mailbox { get; set; }
}
