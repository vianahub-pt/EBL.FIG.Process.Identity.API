namespace EBL.FIG.Process.Identity.Application.Dto.Request.User;

public record UpdatePasswordRequest(string CurrentPassword, string NewPassword);
