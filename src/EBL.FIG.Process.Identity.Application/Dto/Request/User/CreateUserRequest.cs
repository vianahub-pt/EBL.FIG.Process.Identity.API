namespace EBL.FIG.Process.Identity.Application.Dto.Request.User;

public record CreateUserRequest(string Name, string Secret, string ConfirmSecret, string? Email, string? UrlImage);
