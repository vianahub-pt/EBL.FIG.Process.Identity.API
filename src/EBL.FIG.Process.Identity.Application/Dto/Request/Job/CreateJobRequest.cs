namespace EBL.FIG.Process.Identity.Application.Dto.Request.Job;

public record CreateJobRequest(
    string JobCategory,
    string JobName,
    string Description,
    string JobPurpose,
    string JobType,
    string JobMethod,
    string CronExpression,
    string TimeZoneId,
    bool ExecuteOnlyOnce,
    int TimeoutMinutes,
    int Priority,
    string Queue,
    int MaxRetries,
    string JobConfiguration,
    bool IsSystemJob
);
