namespace EBL.FIG.Process.Identity.Application.Dto.Response.RolePermission;

public record RolePermissionResponse
{
    public int Id { get; init; }
    public string Role { get; init; } = string.Empty;
    public string Resource { get; init; } = string.Empty;
    public string Action { get; init; } = string.Empty;
}
