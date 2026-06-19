using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.Resource;
using EBL.FIG.Process.Identity.Application.Dto.Response.Resource;

namespace EBL.FIG.Process.Identity.Application.Interfaces.Admin;

public interface IAdminResourceAppService
{
    Task<IEnumerable<ResourceResponse>> GetAllAsync(int tenantId, int appId, CancellationToken ct);
    Task<ResourceDetailResponse> GetByIdAsync(int tenantId, int appId, int id, CancellationToken ct);
    Task<ListPageResponse<ResourceResponse>> GetPagedAsync(int tenantId, int appId, PagedFilterRequest request, CancellationToken ct);
    Task<bool> CreateAsync(int tenantId, int appId, CreateResourceRequest request, CancellationToken ct);
    Task<bool> UpdateAsync(int tenantId, int appId, int id, UpdateResourceRequest request, CancellationToken ct);
    Task<bool> ActivateAsync(int tenantId, int appId, int id, CancellationToken ct);
    Task<bool> DeactivateAsync(int tenantId, int appId, int id, CancellationToken ct);
    Task<bool> DeleteAsync(int tenantId, int appId, int id, CancellationToken ct);
}
