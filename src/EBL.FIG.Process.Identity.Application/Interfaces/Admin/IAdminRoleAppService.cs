using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.Role;
using EBL.FIG.Process.Identity.Application.Dto.Response.Role;

namespace EBL.FIG.Process.Identity.Application.Interfaces.Admin;

public interface IAdminRoleAppService
{
    Task<IEnumerable<RoleResponse>> GetAllAsync(int tenantId, int appId, CancellationToken ct);
    Task<RoleDetailResponse> GetByIdAsync(int tenantId, int appId, int id, CancellationToken ct);
    Task<ListPageResponse<RoleResponse>> GetPagedAsync(int tenantId, int appId, PagedFilterRequest request, CancellationToken ct);
    Task<bool> CreateAsync(int tenantId, int appId, CreateRoleRequest request, CancellationToken ct);
    Task<bool> UpdateAsync(int tenantId, int appId, int id, UpdateRoleRequest request, CancellationToken ct);
    Task<bool> ActivateAsync(int tenantId, int appId, int id, CancellationToken ct);
    Task<bool> DeactivateAsync(int tenantId, int appId, int id, CancellationToken ct);
    Task<bool> DeleteAsync(int tenantId, int appId, int id, CancellationToken ct);
}
