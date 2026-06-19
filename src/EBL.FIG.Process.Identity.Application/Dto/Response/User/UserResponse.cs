namespace EBL.FIG.Process.Identity.Application.Dto.Response.User;

public record UserResponse
{
    public int Id { get; init; }
    public string? Tenant { get; set; }
    public string? Application { get; set; }
    public string? Name { get; init; }
    public string? PhoneNumber { get; init; }
    public DateTime? LastAccessAt { get; init; }
    public bool IsActive { get; init; }
}
