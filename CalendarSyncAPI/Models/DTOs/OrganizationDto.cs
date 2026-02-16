namespace CalendarSyncAPI.Models.DTOs;

public record OrganizationDto(
    Guid Id,
    string Name,
    string SubscriptionTier,
    DateTime CreatedDate,
    bool IsActive,
    string? Settings
);

public record CreateOrganizationRequest(
    string Name,
    string SubscriptionTier,
    string? Settings
);

public record UpdateOrganizationRequest(
    string? Name,
    string? SubscriptionTier,
    bool? IsActive,
    string? Settings
);
