using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.UserRole;
using EBL.FIG.Process.Identity.Application.Dto.Response.UserRole;

namespace EBL.FIG.Process.Identity.Application.Interfaces.Admin;

public interface IAdminUserRoleAppService
{
    Task<IList<UserRoleResponse>> GetAllAsync(int tenantId, int appId, CancellationToken ct);
    Task<UserRoleDetailResponse> GetByIdAsync(int tenantId, int id, CancellationToken ct);
    Task<ListPageResponse<UserRoleResponse>> GetPagedAsync(int tenantId, int appId, PagedFilterRequest request, CancellationToken ct);
    Task<UserRoleResponse> CreateAsync(int tenantId, int appId, CreateUserRoleRequest request, CancellationToken ct);
    Task DeleteAsync(int tenantId, int id, CancellationToken ct);
}
