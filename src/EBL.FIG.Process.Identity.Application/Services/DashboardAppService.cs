using EBL.FIG.Common.Middleware.Lib.Notifications;
using EBL.FIG.Process.Identity.Application.Dto.Response.Dashboard;
using EBL.FIG.Process.Identity.Application.Interfaces;
using EBL.FIG.Process.Identity.Domain.Interfaces;
using EBL.FIG.Process.Identity.Domain.Interfaces.Base;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace EBL.FIG.Process.Identity.Application.Services;

public class DashboardAppService : IDashboardAppService
{
    private readonly IUserDataRepository _userRepo;
    private readonly IAppDataRepository _appRepo;
    private readonly IRoleDataRepository _roleRepo;
    private readonly IActionDataRepository _actionRepo;
    private readonly IResourceDataRepository _resourceRepo;
    private readonly ITenantDataRepository _tenantRepo;
    private readonly IRolePermissionDataRepository _rolePermissionRepo;
    private readonly IUserRoleDataRepository _userRoleRepo;
    private readonly ICurrentUserService _currentUser;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly INotify _notify;

    private int TenantId { get; }
    private int UserId { get; }

    public DashboardAppService(
        IUserDataRepository userRepo,
        IAppDataRepository appRepo,
        IRoleDataRepository roleRepo,
        IActionDataRepository actionRepo,
        IResourceDataRepository resourceRepo,
        ITenantDataRepository tenantRepo,
        IRolePermissionDataRepository rolePermissionRepo,
        IUserRoleDataRepository userRoleRepo,
        ICurrentUserService currentUser,
        IHttpContextAccessor httpContextAccessor,
        INotify notify)
    {
        _userRepo = userRepo;
        _appRepo = appRepo;
        _roleRepo = roleRepo;
        _actionRepo = actionRepo;
        _resourceRepo = resourceRepo;
        _tenantRepo = tenantRepo;
        _rolePermissionRepo = rolePermissionRepo;
        _userRoleRepo = userRoleRepo;
        _currentUser = currentUser;
        _httpContextAccessor = httpContextAccessor;
        _notify = notify;
        TenantId = _currentUser.GetTenantId();
        UserId = _currentUser.GetUserId();
    }

    public async Task<DashboardResponse> GetDashboardAsync(CancellationToken ct)
    {
        // ── Contagens e dados base em paralelo ────────────────────
        // Cada COUNT é uma query SQL simples — sem materialização de entidades
        var usersTask       = _userRepo.GetAllAsync(TenantId, ct);
        var appsTask        = _appRepo.GetAllAsync(TenantId, ct);
        var rolesTask       = _roleRepo.CountByTenantAsync(TenantId, ct);
        var actionsTask     = _actionRepo.CountByTenantAsync(TenantId, ct);
        var resourcesTask   = _resourceRepo.CountByTenantAsync(TenantId, ct);
        var permissionsTask = _rolePermissionRepo.CountByTenantAsync(TenantId, ct);
        var assignedTask    = _userRoleRepo.CountByTenantAsync(TenantId, ct);

        await Task.WhenAll(usersTask, appsTask, rolesTask, actionsTask, resourcesTask, permissionsTask, assignedTask);

        var users = usersTask.Result.ToList();
        var apps  = appsTask.Result.ToList();

        var totalRoles       = rolesTask.Result;
        var totalActions     = actionsTask.Result;
        var totalResources   = resourcesTask.Result;
        var totalPermissions = permissionsTask.Result;
        var totalAssigned    = assignedTask.Result;

        // ── TotalTenants: apenas Admin e BackOffice ───────────────
        int? totalTenants = null;
        if (IsAdminOrBackOffice())
        {
            var tenants = await _tenantRepo.GetAllAsync(ct);
            totalTenants = tenants.Count();
        }

        // ── Gráficos ──────────────────────────────────────────────
        var usersByStatus = new[]
        {
            new ChartItemResponse("Ativo",   users.Count(u => u.IsActive)),
            new ChartItemResponse("Inativo", users.Count(u => !u.IsActive))
        };

        var appsByStatus = new[]
        {
            new ChartItemResponse("Ativo",   apps.Count(a => a.IsActive)),
            new ChartItemResponse("Inativo", apps.Count(a => !a.IsActive))
        };

        var rolesDistribution = new[]
        {
            new ChartItemResponse("Funções",               totalRoles),
            new ChartItemResponse("Ações",                 totalActions),
            new ChartItemResponse("Recursos",              totalResources),
            new ChartItemResponse("Permissões de Função",  totalPermissions)
        };

        var rolesAndPermissions = new[]
        {
            new ChartItemResponse("Utilizadores",      users.Count),
            new ChartItemResponse("Inquilinos",        totalTenants ?? 0),
            new ChartItemResponse("Funções de Utilizador", totalAssigned),
            new ChartItemResponse("Aplicações",        apps.Count)
        };

        return new DashboardResponse
        {
            TotalUsers          = users.Count,
            TotalRoles          = totalRoles,
            TotalActions        = totalActions,
            TotalResources      = totalResources,
            TotalApps           = apps.Count,
            TotalTenants        = totalTenants,
            TotalPermissions    = totalPermissions,
            TotalAssignedRoles  = totalAssigned,
            UsersByStatus       = usersByStatus,
            AppsByStatus        = appsByStatus,
            RolesDistribution   = rolesDistribution,
            RolesAndPermissions = rolesAndPermissions
        };
    }

    // ── Helper ────────────────────────────────────────────────────
    private bool IsAdminOrBackOffice()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user is null) return false;

        var roles = user.FindAll(ClaimTypes.Role)
                        .Select(c => c.Value.ToLowerInvariant())
                        .ToList();

        if (!roles.Any())
            roles = user.FindAll("role")
                        .Select(c => c.Value.ToLowerInvariant())
                        .ToList();

        return roles.Contains("admin") || roles.Contains("backoffice");
    }
}
