using EBL.FIG.Process.Identity.Application.Dto.Response.Dashboard;

namespace EBL.FIG.Process.Identity.Application.Interfaces;

public interface IDashboardAppService
{
    Task<DashboardResponse> GetDashboardAsync(CancellationToken ct);
}
