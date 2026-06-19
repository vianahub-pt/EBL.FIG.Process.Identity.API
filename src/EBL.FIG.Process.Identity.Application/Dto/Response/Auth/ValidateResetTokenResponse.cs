namespace EBL.FIG.Process.Identity.Application.Dto.Response.Auth;

public record ValidateResetTokenResponse
{
    public bool IsValid { get; init; }
}
