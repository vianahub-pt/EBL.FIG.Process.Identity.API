using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.User;
using EBL.FIG.Process.Identity.Application.Dto.Response.User;

namespace EBL.FIG.Process.Identity.Application.Interfaces.Admin;

public interface IAdminUserAppService
{
    Task<IEnumerable<UserResponse>> GetAllAsync(int tenantId, CancellationToken ct);
    Task<UserResponse> GetByIdAsync(int tenantId, int id, CancellationToken ct);
    Task<ListPageResponse<UserResponse>> GetPagedAsync(int tenantId, PagedFilterRequest request, CancellationToken ct);
    Task<bool> CreateAsync(int tenantId, CreateUserRequest request, CancellationToken ct);
    Task<bool> UpdateAsync(int tenantId, int id, UpdateUserRequest request, CancellationToken ct);
    Task<bool> ActivateAsync(int tenantId, int id, CancellationToken ct);
    Task<bool> DeactivateAsync(int tenantId, int id, CancellationToken ct);
    Task<bool> DeleteAsync(int tenantId, int id, CancellationToken ct);
}
