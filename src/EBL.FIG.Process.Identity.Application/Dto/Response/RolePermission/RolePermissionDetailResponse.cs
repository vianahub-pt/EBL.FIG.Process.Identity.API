namespace EBL.FIG.Process.Identity.Application.Dto.Response.RolePermission;

public record RolePermissionDetailResponse
{
    public int Id { get; init; }
    public int RoleId { get; init; }
    public string Role { get; init; } = string.Empty;
    public int ResourceId { get; init; }
    public string Resource { get; init; } = string.Empty;
    public int ActionId { get; init; }
    public string Action { get; init; } = string.Empty;
}
