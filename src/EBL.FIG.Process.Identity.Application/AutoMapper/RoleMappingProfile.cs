using AutoMapper;
using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Response.Role;
using EBL.FIG.Process.Identity.Domain.Entities;
using EBL.FIG.Process.Identity.Domain.Tools.Pagination;

namespace EBL.FIG.Process.Identity.Application.AutoMapper;

public class RoleMappingProfile : Profile
{
    public RoleMappingProfile()
    {
        ShouldUseConstructor = constructor => constructor.GetParameters().Length == 0;

        CreateMap<RoleEntity, RoleResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Tenant, opt => opt.MapFrom(src => src.Tenant.Name))
            .ForMember(dest => dest.Application, opt => opt.MapFrom(src => src.App.Name))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));

        CreateMap<RoleEntity, RoleDetailResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Tenant, opt => opt.MapFrom(src => src.Tenant.Name))
            .ForMember(dest => dest.Application, opt => opt.MapFrom(src => src.App.Name))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));

        CreateMap<ListPage<RoleEntity>, ListPageResponse<RoleResponse>>();
    }
}
