using AutoMapper;
using UserManager.Application.DTOs;
using UserManager.Domain.Entities;

namespace UserManager.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<UserCreateDto, User>();
        CreateMap<User, UserResponseDto>();
        CreateMap<Country, CountryDto>();
        CreateMap<Department, DepartmentDto>();
        CreateMap<Municipality, MunicipalityDto>();
    }
}
