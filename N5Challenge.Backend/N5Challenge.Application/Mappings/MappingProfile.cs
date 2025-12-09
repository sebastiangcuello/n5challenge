using AutoMapper;
using N5Challenge.Application.DTOs;
using N5Challenge.Domain.Entities;

namespace N5Challenge.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Permission, PermissionDto>();
            CreateMap<PermissionType, PermissionTypeDto>();
            CreateMap<CreatePermissionDto, Permission>()
                .ForMember(dest => dest.NombreEmpleado, opt => opt.MapFrom(src => src.NombreEmpleado != null ? src.NombreEmpleado.Trim() : null))
                .ForMember(dest => dest.ApellidoEmpleado, opt => opt.MapFrom(src => src.ApellidoEmpleado != null ? src.ApellidoEmpleado.Trim() : null));

            CreateMap<UpdatePermissionDto, Permission>()
                .ForMember(dest => dest.NombreEmpleado, opt => opt.MapFrom(src => src.NombreEmpleado != null ? src.NombreEmpleado.Trim() : null))
                .ForMember(dest => dest.ApellidoEmpleado, opt => opt.MapFrom(src => src.ApellidoEmpleado != null ? src.ApellidoEmpleado.Trim() : null));
        }
    }
}
