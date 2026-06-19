namespace EBL.FIG.Process.Identity.Application.Dto.Response.Resource;

public record ResourceResponse
{
    public int Id { get; init; }
    public string? Tenant { get; set; }
    public string? Application { get; init; }
    public string? Name { get; init; }
    public bool IsActive { get; init; }
}
