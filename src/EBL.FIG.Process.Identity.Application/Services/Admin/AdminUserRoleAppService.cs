using AutoMapper;
using EBL.FIG.Common.Middleware.Lib.Notifications;
using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.UserRole;
using EBL.FIG.Process.Identity.Application.Dto.Response.UserRole;
using EBL.FIG.Process.Identity.Application.Interfaces.Admin;
using EBL.FIG.Process.Identity.Domain.Entities;
using EBL.FIG.Process.Identity.Domain.Interfaces;
using EBL.FIG.Process.Identity.Domain.Interfaces.Base;
using EBL.FIG.Process.Identity.Domain.ReadModels;

namespace EBL.FIG.Process.Identity.Application.Services.Admin;

public class AdminUserRoleAppService : IAdminUserRoleAppService
{
    private readonly IUserRoleDataRepository _repo;
    private readonly IUserRoleDomainService _domain;
    private readonly INotify _notify;
    private readonly IMapper _mapper;
    private readonly ILocalizationService _localization;
    private readonly IAdminTenantContext _adminContext;

    public AdminUserRoleAppService(
        IUserRoleDataRepository repo,
        IUserRoleDomainService domain,
        INotify notify,
        IMapper mapper,
        ILocalizationService localization,
        IAdminTenantContext adminContext)
    {
        _repo = repo;
        _domain = domain;
        _notify = notify;
        _mapper = mapper;
        _localization = localization;
        _adminContext = adminContext;
    }

    public async Task<IList<UserRoleResponse>> GetAllAsync(int tenantId, int appId, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var list = await _repo.GetAllAsync(tenantId, appId, ct);
        return _mapper.Map<IList<UserRoleResponse>>(list);
    }

    public async Task<UserRoleDetailResponse> GetByIdAsync(int tenantId, int id, CancellationToken ct)
    {
        _adminContext.Activate(tenantId);
        var entity = await _repo.GetByIdAsync(id, ct);
        if (entity == null)
        {
            _notify.Add(_localization.GetMessage("Application.Service.UserRole.GetById.Gone"), 410);
            return null;
        }
        return _mapper.Map<UserRoleDetailResponse>(entity);
    }

    public async Task<ListPageResponse<UserRoleResponse>> GetPagedAsync(int tenantId, int appId, PagedFilterRequest request, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var filter = new PagedFilter(request.Search, request.IsActive, request.PageNumber, request.PageSize, request.SortBy, request.SortDirection);
        return _mapper.Map<ListPageResponse<UserRoleResponse>>(await _repo.GetPagedAsync(tenantId, appId, filter, ct));
    }

    public async Task<UserRoleResponse> CreateAsync(int tenantId, int appId, CreateUserRoleRequest request, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var exists = await _repo.ExistsAsync(tenantId, appId, request.UserId, request.RoleId, ct);
        if (exists)
        {
            _notify.Add(_localization.GetMessage("Application.Service.UserRole.Create.Exists"), 400);
            return null;
        }

        var entity = new UserRoleEntity(tenantId, appId, request.UserId, request.RoleId);
        return _mapper.Map<UserRoleResponse>(await _domain.CreateAsync(entity, ct));
    }

    public async Task DeleteAsync(int tenantId, int id, CancellationToken ct)
    {
        _adminContext.Activate(tenantId);
        var entity = await _repo.GetByIdAsync(id, ct);
        if (entity == null)
        {
            _notify.Add(_localization.GetMessage("Application.Service.UserRole.Delete.ResourceNotFound"), 410);
            return;
        }

        await _repo.DeleteAsync(entity, ct);
    }
}
