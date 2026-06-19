namespace EBL.FIG.Process.Identity.Application.Dto.Response.Jwt;

public record JwtKeyDetailResponse
{
    public int Id { get; init; }
    public int TenantId { get; init; }
    public string? Tenant { get; init; }
    public Guid KeyId { get; init; }
    public string PublicKey { get; init; } = string.Empty;
    public string Algorithm { get; init; } = string.Empty;
    public int KeySize { get; init; }
    public string KeyType { get; init; } = string.Empty;
    public string? RevokedReason { get; init; }
    public long UsageCount { get; init; }
    public DateTime? ActivatedAt { get; init; }
    public DateTime ExpiresAt { get; init; }
    public DateTime? LastUsedAt { get; init; }
    public DateTime NextRotationAt { get; init; }
    public DateTime? RevokedAt { get; init; }
    public DateTime? LastValidatedAt { get; init; }
    public long ValidationCount { get; init; }
    public int RotationPolicyDays { get; init; }
    public int OverlapPeriodDays { get; init; }
    public int MaxTokenLifetimeMinutes { get; init; }
    public bool IsActive { get; init; }
}
