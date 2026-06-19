namespace EBL.FIG.Process.Identity.Application.Dto.Response.User;

public record UserDetailResponse
{
    public int Id { get; init; }
    public string? Tenant { get; init; }
    public string? Application { get; set; }
    public string? Name { get; init; }
    public string? Email { get; init; }
    public string? UrlImage { get; init; }
    public DateTime? LastAccessAt { get; init; }
    public bool IsActive { get; init; }
}
