namespace EBL.FIG.Process.Identity.Application.Dto.Response.Jwt;

public record JwtKeyResponse
{
    public int Id { get; init; }
    public int TenantId { get; init; }
    public Guid KeyId { get; init; }
    public string PublicKey { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}
