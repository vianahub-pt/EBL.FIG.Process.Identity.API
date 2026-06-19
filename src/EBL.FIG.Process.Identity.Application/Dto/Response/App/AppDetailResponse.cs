namespace EBL.FIG.Process.Identity.Application.Dto.Response.App;

public record AppDetailResponse
{
    public int Id { get; init; }
    public string? Tenant { get; set; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    public bool IsActive { get; init; }
}
