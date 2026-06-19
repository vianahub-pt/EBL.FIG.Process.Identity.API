namespace EBL.FIG.Process.Identity.Application.Dto.Response.Role;

public record RoleResponse
{
    public int Id { get; init; }
    public string? Tenant { get; set; }
    public string? Application { get; set; }
    public string? Name { get; init; }
    public bool IsActive { get; init; }
}
