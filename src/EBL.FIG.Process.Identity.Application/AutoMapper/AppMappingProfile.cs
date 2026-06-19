using AutoMapper;
using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Response.App;
using EBL.FIG.Process.Identity.Domain.Entities;
using EBL.FIG.Process.Identity.Domain.Tools.Pagination;

namespace EBL.FIG.Process.Identity.Application.AutoMapper;

public class AppMappingProfile : Profile
{
    public AppMappingProfile()
    {
        ShouldUseConstructor = constructor => constructor.GetParameters().Length == 0;

        CreateMap<AppEntity, AppResponse>()
            .ForMember(dest => dest.Tenant, opt => opt.MapFrom(src => src.Tenant.Name));
        CreateMap<AppEntity, AppDetailResponse>()
            .ForMember(dest => dest.Tenant, opt => opt.MapFrom(src => src.Tenant.Name));

        CreateMap<ListPage<AppEntity>, ListPageResponse<AppResponse>>();
    }
}
