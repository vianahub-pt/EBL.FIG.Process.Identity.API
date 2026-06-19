using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.App;
using EBL.FIG.Process.Identity.Application.Dto.Response.App;

namespace EBL.FIG.Process.Identity.Application.Interfaces.Admin;

public interface IAdminAppAppService
{
    Task<IEnumerable<AppResponse>> GetAllAsync(int tenantId, CancellationToken ct);
    Task<AppDetailResponse> GetByIdAsync(int tenantId, int id, CancellationToken ct);
    Task<ListPageResponse<AppResponse>> GetPagedAsync(int tenantId, PagedFilterRequest request, CancellationToken ct);
    Task<bool> CreateAsync(int tenantId, CreateAppRequest request, CancellationToken ct);
    Task<bool> UpdateAsync(int tenantId, int id, UpdateAppRequest request, CancellationToken ct);
    Task<bool> ActivateAsync(int tenantId, int id, CancellationToken ct);
    Task<bool> DeactivateAsync(int tenantId, int id, CancellationToken ct);
    Task<bool> DeleteAsync(int tenantId, int id, CancellationToken ct);
}
