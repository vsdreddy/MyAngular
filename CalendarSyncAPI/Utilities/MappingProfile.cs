using AutoMapper;
using CalendarSyncAPI.Models;
using CalendarSyncAPI.Models.DTOs;

namespace CalendarSyncAPI.Utilities;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Organization, OrganizationDto>()
            .ForMember(d => d.Settings, o => o.MapFrom(s => s.Settings));
    }
}
