using AutoMapper;
using EBL.FIG.Common.Middleware.Lib.Notifications;
using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.User;
using EBL.FIG.Process.Identity.Application.Dto.Response.User;
using EBL.FIG.Process.Identity.Application.Interfaces.Admin;
using EBL.FIG.Process.Identity.Domain.Entities;
using EBL.FIG.Process.Identity.Domain.Helpers;
using EBL.FIG.Process.Identity.Domain.Interfaces;
using EBL.FIG.Process.Identity.Domain.Interfaces.Base;
using EBL.FIG.Process.Identity.Domain.ReadModels;

namespace EBL.FIG.Process.Identity.Application.Services.Admin;

public class AdminUserAppService : IAdminUserAppService
{
    private readonly IUserDataRepository _repo;
    private readonly IUserDomainService _domain;
    private readonly ICurrentUserService _currentUser;
    private readonly INotify _notify;
    private readonly IMapper _mapper;
    private readonly ILocalizationService _localization;
    private readonly IAdminTenantContext _adminContext;

    public AdminUserAppService(
        IUserDataRepository repo,
        IUserDomainService domain,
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

    public async Task<IEnumerable<UserResponse>> GetAllAsync(int tenantId, CancellationToken ct)
    {
        _adminContext.Activate(tenantId);
        var entities = await _repo.GetAllAsync(tenantId, ct);
        return _mapper.Map<IEnumerable<UserResponse>>(entities);
    }

    public async Task<UserResponse> GetByIdAsync(int tenantId, int id, CancellationToken ct)
    {
        _adminContext.Activate(tenantId);
        var entity = await _repo.GetByIdAsync(tenantId, id, ct);
        if (entity == null)
        {
            _notify.Add(_localization.GetMessage("Application.Service.User.GetById.Gone"), 410);
            return null;
        }
        return _mapper.Map<UserResponse>(entity);
    }

    public async Task<ListPageResponse<UserResponse>> GetPagedAsync(int tenantId, PagedFilterRequest request, CancellationToken ct)
    {
        _adminContext.Activate(tenantId);
        var filter = new PagedFilter(request.Search, request.IsActive, request.PageNumber, request.PageSize, request.SortBy, request.SortDirection);
        var paged = await _repo.GetPagedAsync(tenantId, filter, ct);
        return _mapper.Map<ListPageResponse<UserResponse>>(paged);
    }

    public async Task<bool> CreateAsync(int tenantId, CreateUserRequest request, CancellationToken ct)
    {
        _adminContext.Activate(tenantId);
        var exists = await _repo.ExistsByNameAsync(tenantId, request.Name, ct);
        if (exists)
        {
            _notify.Add(_localization.GetMessage("Application.Service.User.Create.ResourceAlreadyExists"), 400);
            return false;
        }

        var passwordHash = DomainExtensions.HashClientSecret(request.Secret);
        var entity = new UserEntity(tenantId, request.Name, request.Name, passwordHash, request.Email, request.UrlImage, _currentUser.GetUserId());
        return await _domain.CreateAsync(entity, ct);
    }

    public async Task<bool> UpdateAsync(int tenantId, int id, UpdateUserRequest request, CancellationToken ct)
    {
        _adminContext.Activate(tenantId);
        var entity = await _repo.GetByIdAsync(tenantId, id, ct);
        if (entity == null)
        {
            _notify.Add(_localization.GetMessage("Application.Service.User.Update.ResourceNotFound"), 410);
            return false;
        }

        entity.Update(request.Name, request.UrlImage, _currentUser.GetUserId());
        return await _domain.UpdateAsync(entity, ct);
    }

    public async Task<bool> ActivateAsync(int tenantId, int id, CancellationToken ct)
    {
        _adminContext.Activate(tenantId);
        var entity = await _repo.GetByIdAsync(tenantId, id, ct);
        if (entity == null)
        {
            _notify.Add(_localization.GetMessage("Application.Service.User.Activate.ResourceNotFound"), 410);
            return false;
        }

        entity.Activate(_currentUser.GetUserId());
        return await _domain.ActivateAsync(entity, ct);
    }

    public async Task<bool> DeactivateAsync(int tenantId, int id, CancellationToken ct)
    {
        _adminContext.Activate(tenantId);
        var entity = await _repo.GetByIdAsync(tenantId, id, ct);
        if (entity == null)
        {
            _notify.Add(_localization.GetMessage("Application.Service.User.Deactivate.ResourceNotFound"), 410);
            return false;
        }

        entity.Deactivate(_currentUser.GetUserId());
        return await _domain.DeactivateAsync(entity, ct);
    }

    public async Task<bool> DeleteAsync(int tenantId, int id, CancellationToken ct)
    {
        _adminContext.Activate(tenantId);
        var entity = await _repo.GetByIdAsync(tenantId, id, ct);
        if (entity == null)
        {
            _notify.Add(_localization.GetMessage("Application.Service.User.Delete.ResourceNotFound"), 410);
            return false;
        }

        entity.Delete(_currentUser.GetUserId());
        return await _domain.DeleteAsync(entity, ct);
    }
}
