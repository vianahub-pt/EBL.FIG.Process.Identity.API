namespace EBL.FIG.Process.Identity.Application.Dto.Response.Auth;

public record AuthResponse
{
    public string TenantName { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string RoleName { get; init; } = string.Empty;
    public DateTime AccessTokenExpiresAt { get; init; }
}
