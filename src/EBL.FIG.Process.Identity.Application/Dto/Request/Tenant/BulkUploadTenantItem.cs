namespace EBL.FIG.Process.Identity.Application.Dto.Request.Tenant;

public record BulkUploadTenantItem(
    string Name,
    string Description,
    string Alias,
    string UrlImage,
    string Settings,
    string Remarks
);
