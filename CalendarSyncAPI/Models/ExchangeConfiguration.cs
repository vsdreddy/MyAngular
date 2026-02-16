namespace CalendarSyncAPI.Models;

public class ExchangeConfiguration
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public string ServerUrl { get; set; } = string.Empty;
    public string AuthType { get; set; } = "OAuth2"; // OAuth2, Basic
    public string? EncryptedCredentials { get; set; }
    public int ConnectionTimeoutSeconds { get; set; } = 30;
    public string? ApiVersion { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; }
    public DateTime? LastValidatedDate { get; set; }

    public Organization Organization { get; set; } = null!;
}
