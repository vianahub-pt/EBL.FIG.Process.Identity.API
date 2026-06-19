namespace EBL.FIG.Process.Identity.Application.Dto.Response.Job;

public record JobResponse
{
    public int Id { get; init; }
    public string JobCategory { get; init; } = string.Empty;
    public string JobName { get; init; } = string.Empty;
    public string CronExpression { get; init; } = string.Empty;
    public int Priority { get; init; }
    public bool IsActive { get; init; }
}
