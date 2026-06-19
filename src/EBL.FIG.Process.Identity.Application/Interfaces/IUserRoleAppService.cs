using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.UserRole;
using EBL.FIG.Process.Identity.Application.Dto.Response.UserRole;
using Microsoft.AspNetCore.Http;

namespace EBL.FIG.Process.Identity.Application.Interfaces;

public interface IUserRoleAppService
{
    Task<IList<UserRoleResponse>> GetAllAsync(CancellationToken ct);
    Task<UserRoleDetailResponse> GetByIdAsync(int id, CancellationToken ct);
    Task<ListPageResponse<UserRoleResponse>> GetPagedAsync(PagedFilterRequest request, CancellationToken ct);

    Task<UserRoleResponse> CreateAsync(CreateUserRoleRequest request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
    Task<bool> BulkUploadAsync(IFormFile file, CancellationToken ct);
}
