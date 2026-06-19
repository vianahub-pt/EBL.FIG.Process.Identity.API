namespace EBL.FIG.Process.Identity.Application.Dto.Response.Dashboard;

public class DashboardResponse
{
    public int TotalUsers { get; set; }
    public int TotalRoles { get; set; }
    public int TotalActions { get; set; }
    public int TotalResources { get; set; }
    public int TotalApps { get; set; }
    public int? TotalTenants { get; set; }
    public int TotalPermissions { get; set; }
    public int TotalAssignedRoles { get; set; }

    public IEnumerable<ChartItemResponse> UsersByStatus { get; set; } = [];
    public IEnumerable<ChartItemResponse> AppsByStatus { get; set; } = [];
    public IEnumerable<ChartItemResponse> RolesDistribution { get; set; } = [];
    public IEnumerable<ChartItemResponse> RolesAndPermissions { get; set; } = [];
}
