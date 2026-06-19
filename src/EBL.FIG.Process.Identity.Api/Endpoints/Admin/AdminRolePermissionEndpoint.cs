using EBL.FIG.Common.Middleware.Lib.Notifications;
using EBL.FIG.Process.Identity.Api.Endpoints.Base;
using EBL.FIG.Process.Identity.Api.Helpers;
using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.RolePermission;
using EBL.FIG.Process.Identity.Application.Dto.Response.RolePermission;
using EBL.FIG.Process.Identity.Application.Interfaces.Admin;
using Microsoft.AspNetCore.Mvc;

namespace EBL.FIG.Process.Identity.Api.Endpoints.Admin;

[EndpointMapper]
public static class AdminRolePermissionEndpoint
{
    public static void MapAdminRolePermissionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/v1/admin/tenants/{tenantId}/apps/{appId}/role-permissions")
            .WithTags("Admin - RolePermissions")
            .WithGroupName("v1")
            .RequireAuthorization();

        group.MapGet("/", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromServices] IAdminRolePermissionAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetAllAsync(tenantId, appId, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "RolePermissions", "Read")
        .WithName("AdminGetAllRolePermissions")
        .WithSummary("Swagger.Endpoint.Admin.RolePermission.GetAll.Summary")
        .Produces<IList<RolePermissionResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapGet("/{id}", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminRolePermissionAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetByIdAsync(tenantId, id, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "RolePermissions", "Read")
        .WithName("AdminGetRolePermissionById")
        .WithSummary("Swagger.Endpoint.Admin.RolePermission.GetById.Summary")
        .Produces<RolePermissionDetailResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapGet("/paged", async ([FromRoute] int tenantId, [FromRoute] int appId, [AsParameters] PagedFilterRequest request, [FromServices] IAdminRolePermissionAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetPagedAsync(tenantId, appId, request, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "RolePermissions", "Read")
        .WithName("AdminGetRolePermissionsPaged")
        .WithSummary("Swagger.Endpoint.Admin.RolePermission.GetPaged.Summary")
        .Produces<ListPageResponse<RolePermissionResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapPost("/", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromBody] CreateRolePermissionRequest request, [FromServices] IAdminRolePermissionAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var created = await appService.CreateAsync(tenantId, appId, request, ct);
            return notify.CustomResponse(created, 201);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "RolePermissions", "Create")
        .WithName("AdminCreateRolePermission")
        .WithSummary("Swagger.Endpoint.Admin.RolePermission.Create.Summary")
        .Produces(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapDelete("/{id}", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminRolePermissionAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.DeleteAsync(tenantId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "RolePermissions", "Delete")
        .WithName("AdminDeleteRolePermission")
        .WithSummary("Swagger.Endpoint.Admin.RolePermission.Delete.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}
