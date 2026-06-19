namespace EBL.FIG.Process.Identity.Application.Dto.Response.Job;

public record JobDetailResponse
{
    public int Id { get; init; }
    public int TenantId { get; init; }
    public string? Tenant { get; init; }
    public string JobCategory { get; init; } = string.Empty;
    public string JobName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string JobPurpose { get; init; } = string.Empty;
    public string JobType { get; init; } = string.Empty;
    public string JobMethod { get; init; } = string.Empty;
    public string CronExpression { get; init; } = string.Empty;
    public string TimeZoneId { get; init; } = string.Empty;
    public bool ExecuteOnlyOnce { get; init; }
    public int TimeoutMinutes { get; init; }
    public int Priority { get; init; }
    public string Queue { get; init; } = string.Empty;
    public int MaxRetries { get; init; }
    public string JobConfiguration { get; init; } = string.Empty;
    public bool IsSystemJob { get; init; }
    public string? HangfireJobId { get; init; }
    public DateTime? LastRegisteredAt { get; init; }
    public DateTime? NextExecution { get; init; }
    public DateTime? LastExecution { get; init; }
    public string? LastExecutionStatus { get; init; }
    public int Status { get; init; }
    public bool IsActive { get; init; }
}
