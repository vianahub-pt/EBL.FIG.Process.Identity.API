namespace EBL.FIG.Process.Identity.Application.Dto.Response.Action;

public record ActionResponse
{
    public int Id { get; init; }
    public string? Tenant { get; init; }
    public string? Application { get; init; }
    public string? Name { get; init; }
    public bool IsActive { get; init; }
}
