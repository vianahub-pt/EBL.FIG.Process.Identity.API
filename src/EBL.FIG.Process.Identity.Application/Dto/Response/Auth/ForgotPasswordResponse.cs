namespace EBL.FIG.Process.Identity.Application.Dto.Response.Auth;

public record ForgotPasswordResponse
{
    public string Message { get; init; } = string.Empty;
}
