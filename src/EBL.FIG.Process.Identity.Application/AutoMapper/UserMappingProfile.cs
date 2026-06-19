using AutoMapper;
using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Response.User;
using EBL.FIG.Process.Identity.Domain.Entities;
using EBL.FIG.Process.Identity.Domain.Tools.Pagination;

namespace EBL.FIG.Process.Identity.Application.AutoMapper;

/// <summary>
/// Perfil de mapeamento do AutoMapper para UserEntity
/// </summary>
public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        ShouldUseConstructor = constructor => constructor.GetParameters().Length == 0;

        CreateMap<UserEntity, UserResponse>()
             .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
             .ForMember(dest => dest.Tenant, opt => opt.MapFrom(src => src.Tenant.Name))
             .ForMember(dest => dest.Application, opt => opt.MapFrom(src => src.UserRoles.FirstOrDefault().App.Name))
             .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
             .ForMember(dest => dest.LastAccessAt, opt => opt.MapFrom(src => src.LastAccessAt))
             .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
             .ForMember(dest => dest.PhoneNumber, opt => opt.Ignore());

        CreateMap<UserEntity, UserDetailResponse>()
             .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
             .ForMember(dest => dest.Tenant, opt => opt.MapFrom(src => src.Tenant.Name))
             .ForMember(dest => dest.Application, opt => opt.MapFrom(src => src.UserRoles.FirstOrDefault().App.Name))
             .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
             .ForMember(dest => dest.LastAccessAt, opt => opt.MapFrom(src => src.LastAccessAt))
             .ForMember(dest => dest.UrlImage, opt => opt.MapFrom(src => src.UrlImage))
             .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));

        CreateMap<ListPage<UserEntity>, ListPageResponse<UserResponse>>();
    }
}
