using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.Action;
using EBL.FIG.Process.Identity.Application.Dto.Response.Action;

namespace EBL.FIG.Process.Identity.Application.Interfaces.Admin;

public interface IAdminActionAppService
{
    Task<IEnumerable<ActionResponse>> GetAllAsync(int tenantId, int appId, CancellationToken ct);
    Task<ActionDetailResponse> GetByIdAsync(int tenantId, int appId, int id, CancellationToken ct);
    Task<ListPageResponse<ActionResponse>> GetPagedAsync(int tenantId, int appId, PagedFilterRequest request, CancellationToken ct);
    Task<bool> CreateAsync(int tenantId, int appId, CreateActionRequest request, CancellationToken ct);
    Task<bool> UpdateAsync(int tenantId, int appId, int id, UpdateActionRequest request, CancellationToken ct);
    Task<bool> ActivateAsync(int tenantId, int appId, int id, CancellationToken ct);
    Task<bool> DeactivateAsync(int tenantId, int appId, int id, CancellationToken ct);
    Task<bool> DeleteAsync(int tenantId, int appId, int id, CancellationToken ct);
}
