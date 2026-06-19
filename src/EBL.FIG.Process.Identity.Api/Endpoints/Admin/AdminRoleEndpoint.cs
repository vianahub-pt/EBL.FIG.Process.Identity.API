using EBL.FIG.Common.Middleware.Lib.Notifications;
using EBL.FIG.Process.Identity.Api.Endpoints.Base;
using EBL.FIG.Process.Identity.Api.Helpers;
using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.Role;
using EBL.FIG.Process.Identity.Application.Dto.Response.Role;
using EBL.FIG.Process.Identity.Application.Interfaces.Admin;
using Microsoft.AspNetCore.Mvc;

namespace EBL.FIG.Process.Identity.Api.Endpoints.Admin;

[EndpointMapper]
public static class AdminRoleEndpoint
{
    public static void MapAdminRoleEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/v1/admin/tenants/{tenantId}/apps/{appId}/roles")
            .WithTags("Admin - Roles")
            .WithGroupName("v1")
            .RequireAuthorization();

        group.MapGet("/", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromServices] IAdminRoleAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetAllAsync(tenantId, appId, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Roles", "Read")
        .WithName("AdminGetAllRoles")
        .WithSummary("Swagger.Endpoint.Admin.Role.GetAll.Summary")
        .Produces<IEnumerable<RoleResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapGet("/{id}", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminRoleAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetByIdAsync(tenantId, appId, id, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Roles", "Read")
        .WithName("AdminGetRoleById")
        .WithSummary("Swagger.Endpoint.Admin.Role.GetById.Summary")
        .Produces<RoleDetailResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapGet("/paged", async ([FromRoute] int tenantId, [FromRoute] int appId, [AsParameters] PagedFilterRequest request, [FromServices] IAdminRoleAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetPagedAsync(tenantId, appId, request, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Roles", "Read")
        .WithName("AdminGetRolesPaged")
        .WithSummary("Swagger.Endpoint.Admin.Role.GetPaged.Summary")
        .Produces<ListPageResponse<RoleResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapPost("/", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromBody] CreateRoleRequest request, [FromServices] IAdminRoleAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.CreateAsync(tenantId, appId, request, ct);
            return notify.CustomResponse(201);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Roles", "Create")
        .WithName("AdminCreateRole")
        .WithSummary("Swagger.Endpoint.Admin.Role.Create.Summary")
        .Produces(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError)
        .WithValidation<CreateRoleRequest>();

        group.MapPut("/{id}", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromBody] UpdateRoleRequest request, [FromServices] IAdminRoleAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.UpdateAsync(tenantId, appId, id, request, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Roles", "Update")
        .WithName("AdminUpdateRole")
        .WithSummary("Swagger.Endpoint.Admin.Role.Update.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError)
        .WithValidation<UpdateRoleRequest>();

        group.MapPatch("/{id}/activate", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminRoleAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.ActivateAsync(tenantId, appId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Roles", "Activate")
        .WithName("AdminActivateRole")
        .WithSummary("Swagger.Endpoint.Admin.Role.Activate.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapPatch("/{id}/deactivate", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminRoleAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.DeactivateAsync(tenantId, appId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Roles", "Deactivate")
        .WithName("AdminDeactivateRole")
        .WithSummary("Swagger.Endpoint.Admin.Role.Deactivate.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapDelete("/{id}", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminRoleAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.DeleteAsync(tenantId, appId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Roles", "Delete")
        .WithName("AdminDeleteRole")
        .WithSummary("Swagger.Endpoint.Admin.Role.Delete.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}
