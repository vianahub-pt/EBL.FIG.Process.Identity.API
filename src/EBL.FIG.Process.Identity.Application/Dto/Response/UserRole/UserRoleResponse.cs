namespace EBL.FIG.Process.Identity.Application.Dto.Response.UserRole;

public record UserRoleResponse
{
    public int Id { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string RoleName { get; init; } = string.Empty;
}
