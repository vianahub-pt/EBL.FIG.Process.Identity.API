namespace EBL.FIG.Process.Identity.Application.Dto.Response.Auth;

public record AuthDetailResponse
{
    public string? AccessToken { get; init; }
    public string? RefreshToken { get; init; }
    public DateTime AccessTokenExpiresAt { get; init; }
    public DateTime? RefreshTokenExpiresAt { get; init; }
    public int TenantId { get; init; }
    public string? TenantName { get; init; }
    public int AppId { get; init; }
    public string? AppName { get; init; }
    public int UserId { get; init; }
    public string? UserName { get; init; }
    public int RoleId { get; init; }
    public string? RoleName { get; init; }
}
