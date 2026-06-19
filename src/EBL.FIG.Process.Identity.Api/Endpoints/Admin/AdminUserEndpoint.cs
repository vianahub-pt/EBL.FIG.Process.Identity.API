using EBL.FIG.Common.Middleware.Lib.Notifications;
using EBL.FIG.Process.Identity.Api.Endpoints.Base;
using EBL.FIG.Process.Identity.Api.Helpers;
using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.User;
using EBL.FIG.Process.Identity.Application.Dto.Response.User;
using EBL.FIG.Process.Identity.Application.Interfaces.Admin;
using Microsoft.AspNetCore.Mvc;

namespace EBL.FIG.Process.Identity.Api.Endpoints.Admin;

[EndpointMapper]
public static class AdminUserEndpoint
{
    public static void MapAdminUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/v1/admin/tenants/{tenantId}/users")
            .WithTags("Admin - Users")
            .WithGroupName("v1")
            .RequireAuthorization();

        group.MapGet("/", async ([FromRoute] int tenantId, [FromServices] IAdminUserAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetAllAsync(tenantId, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Users", "Read")
        .WithName("AdminGetAllUsers")
        .WithSummary("Swagger.Endpoint.Admin.User.GetAll.Summary")
        .Produces<IEnumerable<UserResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapGet("/{id}", async ([FromRoute] int tenantId, [FromRoute] int id, [FromServices] IAdminUserAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetByIdAsync(tenantId, id, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Users", "Read")
        .WithName("AdminGetUserById")
        .WithSummary("Swagger.Endpoint.Admin.User.GetById.Summary")
        .Produces<UserResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapGet("/paged", async ([FromRoute] int tenantId, [AsParameters] PagedFilterRequest request, [FromServices] IAdminUserAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetPagedAsync(tenantId, request, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Users", "Read")
        .WithName("AdminGetUsersPaged")
        .WithSummary("Swagger.Endpoint.Admin.User.GetPaged.Summary")
        .Produces<ListPageResponse<UserResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapPost("/", async ([FromRoute] int tenantId, [FromBody] CreateUserRequest request, [FromServices] IAdminUserAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.CreateAsync(tenantId, request, ct);
            return notify.CustomResponse(201);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Users", "Create")
        .WithName("AdminCreateUser")
        .WithSummary("Swagger.Endpoint.Admin.User.Create.Summary")
        .Produces(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError)
        .WithValidation<CreateUserRequest>();

        group.MapPut("/{id}", async ([FromRoute] int tenantId, [FromRoute] int id, [FromBody] UpdateUserRequest request, [FromServices] IAdminUserAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.UpdateAsync(tenantId, id, request, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Users", "Update")
        .WithName("AdminUpdateUser")
        .WithSummary("Swagger.Endpoint.Admin.User.Update.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError)
        .WithValidation<UpdateUserRequest>();

        group.MapPatch("/{id}/activate", async ([FromRoute] int tenantId, [FromRoute] int id, [FromServices] IAdminUserAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.ActivateAsync(tenantId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Users", "Activate")
        .WithName("AdminActivateUser")
        .WithSummary("Swagger.Endpoint.Admin.User.Activate.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapPatch("/{id}/deactivate", async ([FromRoute] int tenantId, [FromRoute] int id, [FromServices] IAdminUserAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.DeactivateAsync(tenantId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Users", "Deactivate")
        .WithName("AdminDeactivateUser")
        .WithSummary("Swagger.Endpoint.Admin.User.Deactivate.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapDelete("/{id}", async ([FromRoute] int tenantId, [FromRoute] int id, [FromServices] IAdminUserAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.DeleteAsync(tenantId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Users", "Delete")
        .WithName("AdminDeleteUser")
        .WithSummary("Swagger.Endpoint.Admin.User.Delete.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}
