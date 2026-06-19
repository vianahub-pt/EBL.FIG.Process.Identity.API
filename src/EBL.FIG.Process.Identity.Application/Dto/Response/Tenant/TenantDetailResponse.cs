namespace EBL.FIG.Process.Identity.Application.Dto.Response.Tenant;

public record TenantDetailResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Alias { get; init; } = string.Empty;
    public string? UrlImage { get; init; }
    public string? Settings { get; init; }
    public string? Remarks { get; init; }
    public bool IsActive { get; init; }
}
