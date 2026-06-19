namespace EBL.FIG.Process.Identity.Application.Dto.Request.User;

public record BulkUploadUserItem(string Name, string Secret, string? Email, string? UrlImage);
