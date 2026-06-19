using AutoMapper;
using EBL.FIG.Common.Middleware.Lib.Notifications;
using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.Action;
using EBL.FIG.Process.Identity.Application.Dto.Response.Action;
using EBL.FIG.Process.Identity.Application.Interfaces.Admin;
using EBL.FIG.Process.Identity.Domain.Entities;
using EBL.FIG.Process.Identity.Domain.Interfaces;
using EBL.FIG.Process.Identity.Domain.Interfaces.Base;
using EBL.FIG.Process.Identity.Domain.ReadModels;

namespace EBL.FIG.Process.Identity.Application.Services.Admin;

public class AdminActionAppService : IAdminActionAppService
{
    private readonly IActionDataRepository _repo;
    private readonly IActionDomainService _domain;
    private readonly ICurrentUserService _currentUser;
    private readonly INotify _notify;
    private readonly IMapper _mapper;
    private readonly ILocalizationService _localization;
    private readonly IAdminTenantContext _adminContext;

    public AdminActionAppService(
        IActionDataRepository repo,
        IActionDomainService domain,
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

    public async Task<IEnumerable<ActionResponse>> GetAllAsync(int tenantId, int appId, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var entities = await _repo.GetAllAsync(tenantId, appId, ct);
        return _mapper.Map<IEnumerable<ActionResponse>>(entities);
    }

    public async Task<ActionDetailResponse> GetByIdAsync(int tenantId, int appId, int id, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var entity = await _repo.GetByIdAsync(tenantId, appId, id, ct);
        if (entity == null)
        {
            _notify.Add(_localization.GetMessage("Application.Service.Action.GetById.Gone"), 410);
            return null;
        }
        return _mapper.Map<ActionDetailResponse>(entity);
    }

    public async Task<ListPageResponse<ActionResponse>> GetPagedAsync(int tenantId, int appId, PagedFilterRequest request, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var filter = new PagedFilter(request.Search, request.IsActive, request.PageNumber, request.PageSize, request.SortBy, request.SortDirection);
        return _mapper.Map<ListPageResponse<ActionResponse>>(await _repo.GetPagedAsync(tenantId, appId, filter, ct));
    }

    public async Task<bool> CreateAsync(int tenantId, int appId, CreateActionRequest request, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var exists = await _repo.ExistsByNameAsync(tenantId, appId, request.Name, ct);
        if (exists)
        {
            _notify.Add(_localization.GetMessage("Application.Service.Action.Create.ResourceAlreadyExists"), 400);
            return false;
        }

        var entity = new ActionEntity(tenantId, appId, request.Name, request.Description, _currentUser.GetUserId());
        return await _domain.CreateAsync(entity, ct);
    }

    public async Task<bool> UpdateAsync(int tenantId, int appId, int id, UpdateActionRequest request, CancellationToken ct)
    {
        _adminContext.Activate(tenantId, appId);
        var entity = await _repo.GetByIdAsync(tenantId, appId, id, ct);
        if (entity == null)
        {
            _notify.Add(_localization.GetMessage("Application.Service.Action.Update.Gone"), 410);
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
            _notify.Add(_localization.GetMessage("Application.Service.Action.Activate.Gone"), 410);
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
            _notify.Add(_localization.GetMessage("Application.Service.Action.Deactivate.Gone"), 410);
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
            _notify.Add(_localization.GetMessage("Application.Service.Action.Delete.Gone"), 410);
            return false;
        }

        entity.Delete(_currentUser.GetUserId());
        return await _domain.DeleteAsync(entity, ct);
    }
}
