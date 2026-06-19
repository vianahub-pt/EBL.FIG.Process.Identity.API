namespace EBL.FIG.Process.Identity.Application.Dto.Response.Tenant;

public record TenantResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Alias { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}
