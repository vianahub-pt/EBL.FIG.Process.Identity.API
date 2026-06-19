namespace EBL.FIG.Process.Identity.Application.Dto.Response.UserRole;

public record UserRoleDetailResponse
{
    public int Id { get; init; }
    public int TenantId { get; init; }
    public string? Tenant { get; init; }
    public int UserId { get; init; }
    public string? User { get; init; }
    public int RoleId { get; init; }
    public string? Role { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string RoleName { get; init; } = string.Empty;
}
