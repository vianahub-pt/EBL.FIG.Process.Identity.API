using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.RolePermission;
using EBL.FIG.Process.Identity.Application.Dto.Response.RolePermission;

namespace EBL.FIG.Process.Identity.Application.Interfaces.Admin;

public interface IAdminRolePermissionAppService
{
    Task<IList<RolePermissionResponse>> GetAllAsync(int tenantId, int appId, CancellationToken ct);
    Task<RolePermissionDetailResponse> GetByIdAsync(int tenantId, int id, CancellationToken ct);
    Task<ListPageResponse<RolePermissionResponse>> GetPagedAsync(int tenantId, int appId, PagedFilterRequest request, CancellationToken ct);
    Task<RolePermissionResponse> CreateAsync(int tenantId, int appId, CreateRolePermissionRequest request, CancellationToken ct);
    Task DeleteAsync(int tenantId, int id, CancellationToken ct);
}
