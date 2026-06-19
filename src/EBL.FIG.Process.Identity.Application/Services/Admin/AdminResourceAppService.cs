using AutoMapper;
using EBL.FIG.Common.Middleware.Lib.Notifications;
using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.Resource;
using EBL.FIG.Process.Identity.Application.Dto.Response.Resource;
using EBL.FIG.Process.Identity.Application.Interfaces.Admin;
using EBL.FIG.Process.Identity.Domain.Entities;
using EBL.FIG.Process.Identity.Domain.Interfaces;
using EBL.FIG.Process.Identity.Domain.Interfaces.Base;
using EBL.FIG.Process.Identity.Domain.ReadModels;

namespace EBL.FIG.Process.Identity.Application.Services.Admin;

public class AdminResourceAppService : IAdminResourceAppService
{
    private readonly IResourceDataRepository _repo;
    private readonly IResourceDomainService _domain;
    private readonly ICurrentUserService _currentUser;
    private readonly INotify _notify;
    private readonly IMapper _mapper;
    private readonly ILocalizationService _localization;
    private readonly IAdminTenantContext _adminContext;

    public AdminResourceAppService(
        IResourceDataRepository repo,
        IResourceDomainService domain,
        INotify notify,
        IMapper mapper,
        ICurrentUserService currentUser,
        ILocalizationService localization,
        IAdminTenantContext adminContext)
    {
        _repo = repo;
        _domain = domain;
        _notify = notify;
        _mapper = mapper;
        _currentUser = currentUser;
        _localization = localization;
        _adminContext = adminContext;
    }

    public async Task<IEnumerable<ResourceResponse>> GetAllAsync(int tenantId, int appId, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var entities = await _repo.GetAllAsync(tenantId, appId, ct);
        return _mapper.Map<IEnumerable<ResourceResponse>>(entities);
    }

    public async Task<ResourceDetailResponse> GetByIdAsync(int tenantId, int appId, int id, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var entity = await _repo.GetByIdAsync(tenantId, appId, id, ct);
        if (entity == null)
        {
            _notify.Add(_localization.GetMessage("Application.Service.Resource.GetById.Gone"), 410);
            return null;
        }
        return _mapper.Map<ResourceDetailResponse>(entity);
    }

    public async Task<ListPageResponse<ResourceResponse>> GetPagedAsync(int tenantId, int appId, PagedFilterRequest request, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var filter = new PagedFilter(request.Search, request.IsActive, request.PageNumber, request.PageSize, request.SortBy, request.SortDirection);
        return _mapper.Map<ListPageResponse<ResourceResponse>>(await _repo.GetPagedAsync(tenantId, appId, filter, ct));
    }

    public async Task<bool> CreateAsync(int tenantId, int appId, CreateResourceRequest request, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var exists = await _repo.ExistsByNameAsync(tenantId, appId, request.Name, ct);
        if (exists)
        {
            _notify.Add(_localization.GetMessage("Application.Service.Resource.Create.ResourceAlreadyExists"), 400);
            return false;
        }

        var entity = new ResourceEntity(tenantId, appId, request.Name, request.Description, _currentUser.GetUserId());
        return await _domain.CreateAsync(entity, ct);
    }

    public async Task<bool> UpdateAsync(int tenantId, int appId, int id, UpdateResourceRequest request, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var entity = await _repo.GetByIdAsync(tenantId, appId, id, ct);
        if (entity == null)
        {
            _notify.Add(_localization.GetMessage("Application.Service.Resource.Update.Gone"), 410);
            return false;
        }

        entity.Update(request.Name, request.Description, _currentUser.GetUserId());
        return await _domain.UpdateAsync(entity, ct);
    }

    public async Task<bool> ActivateAsync(int tenantId, int appId, int id, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var entity = await _repo.GetByIdAsync(tenantId, appId, id, ct);
        if (entity == null)
        {
            _notify.Add(_localization.GetMessage("Application.Service.Resource.Activate.Gone"), 410);
            return false;
        }

        entity.Activate(_currentUser.GetUserId());
        return await _domain.ActivateAsync(entity, ct);
    }

    public async Task<bool> DeactivateAsync(int tenantId, int appId, int id, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var entity = await _repo.GetByIdAsync(tenantId, appId, id, ct);
        if (entity == null)
        {
            _notify.Add(_localization.GetMessage("Application.Service.Resource.Deactivate.Gone"), 410);
            return false;
        }

        entity.Deactivate(_currentUser.GetUserId());
        return await _domain.DeactivateAsync(entity, ct);
    }

    public async Task<bool> DeleteAsync(int tenantId, int appId, int id, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var entity = await _repo.GetByIdAsync(tenantId, appId, id, ct);
        if (entity == null)
        {
            _notify.Add(_localization.GetMessage("Application.Service.Resource.Delete.Gone"), 410);
            return false;
        }

        entity.Delete(_currentUser.GetUserId());
        return await _domain.DeleteAsync(entity, ct);
    }
}
