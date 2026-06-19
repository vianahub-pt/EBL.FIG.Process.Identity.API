namespace EBL.FIG.Process.Identity.Application.Dto.Request.RolePermission;

public record CreateRolePermissionRequest(int RoleId, int ResourceId, int ActionId);
