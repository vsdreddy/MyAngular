namespace CalendarSyncAPI.Models;

public class SalesforceConfiguration
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public string InstanceUrl { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string? EncryptedClientSecret { get; set; }
    public string? EncryptedAccessToken { get; set; }
    public string? EncryptedRefreshToken { get; set; }
    public DateTime? TokenExpiryUtc { get; set; }
    public string? ConnectedUserId { get; set; }
    public string? ConnectedUserEmail { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; }

    public Organization Organization { get; set; } = null!;
}
