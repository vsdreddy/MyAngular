namespace CalendarSyncAPI.Models;

public class FieldMapping
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public string SourceField { get; set; } = string.Empty;
    public string TargetField { get; set; } = string.Empty;
    public string MappingType { get; set; } = string.Empty; // Event, Contact, Activity
    public string? TransformationRule { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; }

    public Organization Organization { get; set; } = null!;
}
