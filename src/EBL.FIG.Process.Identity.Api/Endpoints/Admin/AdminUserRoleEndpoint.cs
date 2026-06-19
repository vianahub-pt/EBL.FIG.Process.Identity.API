using EBL.FIG.Common.Middleware.Lib.Notifications;
using EBL.FIG.Process.Identity.Api.Endpoints.Base;
using EBL.FIG.Process.Identity.Api.Helpers;
using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.UserRole;
using EBL.FIG.Process.Identity.Application.Dto.Response.UserRole;
using EBL.FIG.Process.Identity.Application.Interfaces.Admin;
using Microsoft.AspNetCore.Mvc;

namespace EBL.FIG.Process.Identity.Api.Endpoints.Admin;

[EndpointMapper]
public static class AdminUserRoleEndpoint
{
    public static void MapAdminUserRoleEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/v1/admin/tenants/{tenantId}/apps/{appId}/user-roles")
            .WithTags("Admin - UserRoles")
            .WithGroupName("v1")
            .RequireAuthorization();

        group.MapGet("/", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromServices] IAdminUserRoleAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetAllAsync(tenantId, appId, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "UserRoles", "Read")
        .WithName("AdminGetAllUserRoles")
        .WithSummary("Swagger.Endpoint.Admin.UserRole.GetAll.Summary")
        .Produces<IList<UserRoleResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapGet("/{id}", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminUserRoleAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetByIdAsync(tenantId, id, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "UserRoles", "Read")
        .WithName("AdminGetUserRoleById")
        .WithSummary("Swagger.Endpoint.Admin.UserRole.GetById.Summary")
        .Produces<UserRoleDetailResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapGet("/paged", async ([FromRoute] int tenantId, [FromRoute] int appId, [AsParameters] PagedFilterRequest request, [FromServices] IAdminUserRoleAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetPagedAsync(tenantId, appId, request, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "UserRoles", "Read")
        .WithName("AdminGetUserRolesPaged")
        .WithSummary("Swagger.Endpoint.Admin.UserRole.GetPaged.Summary")
        .Produces<ListPageResponse<UserRoleResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapPost("/", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromBody] CreateUserRoleRequest request, [FromServices] IAdminUserRoleAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var created = await appService.CreateAsync(tenantId, appId, request, ct);
            return notify.CustomResponse(created, 201);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "UserRoles", "Create")
        .WithName("AdminCreateUserRole")
        .WithSummary("Swagger.Endpoint.Admin.UserRole.Create.Summary")
        .Produces(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError)
        .WithValidation<CreateUserRoleRequest>();

        group.MapDelete("/{id}", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminUserRoleAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.DeleteAsync(tenantId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "UserRoles", "Delete")
        .WithName("AdminDeleteUserRole")
        .WithSummary("Swagger.Endpoint.Admin.UserRole.Delete.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}
