using AutoMapper;
using CalendarSyncAPI.Data.Repositories;
using CalendarSyncAPI.Models;
using CalendarSyncAPI.Models.DTOs;

namespace CalendarSyncAPI.Services;

public class OrganizationService : IOrganizationService
{
    private readonly IOrganizationRepository _repository;
    private readonly IMapper _mapper;

    public OrganizationService(IOrganizationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<OrganizationDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var org = await _repository.GetByIdAsync(id, cancellationToken);
        return org == null ? null : _mapper.Map<OrganizationDto>(org);
    }

    public async Task<IReadOnlyList<OrganizationDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var list = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<OrganizationDto>>(list);
    }

    public async Task<OrganizationDto> CreateAsync(CreateOrganizationRequest request, CancellationToken cancellationToken = default)
    {
        var org = new Organization
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            SubscriptionTier = request.SubscriptionTier ?? "Standard",
            CreatedDate = DateTime.UtcNow,
            IsActive = true,
            Settings = request.Settings
        };
        var created = await _repository.AddAsync(org, cancellationToken);
        return _mapper.Map<OrganizationDto>(created);
    }

    public async Task<OrganizationDto?> UpdateAsync(Guid id, UpdateOrganizationRequest request, CancellationToken cancellationToken = default)
    {
        var org = await _repository.GetByIdAsync(id, cancellationToken);
        if (org == null) return null;

        // Re-attach for update (repository used AsNoTracking for get)
        var forUpdate = new Organization
        {
            Id = org.Id,
            Name = request.Name ?? org.Name,
            SubscriptionTier = request.SubscriptionTier ?? org.SubscriptionTier,
            CreatedDate = org.CreatedDate,
            IsActive = request.IsActive ?? org.IsActive,
            Settings = request.Settings ?? org.Settings
        };
        await _repository.UpdateAsync(forUpdate, cancellationToken);
        return _mapper.Map<OrganizationDto>(forUpdate);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var org = await _repository.GetByIdAsync(id, cancellationToken);
        if (org == null) return false;
        await _repository.DeleteAsync(org, cancellationToken);
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _repository.ExistsAsync(id, cancellationToken);
    }
}
