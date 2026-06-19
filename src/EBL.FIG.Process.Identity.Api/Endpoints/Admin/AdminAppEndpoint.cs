using EBL.FIG.Common.Middleware.Lib.Notifications;
using EBL.FIG.Process.Identity.Api.Endpoints.Base;
using EBL.FIG.Process.Identity.Api.Helpers;
using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.App;
using EBL.FIG.Process.Identity.Application.Dto.Response.App;
using EBL.FIG.Process.Identity.Application.Interfaces.Admin;
using Microsoft.AspNetCore.Mvc;

namespace EBL.FIG.Process.Identity.Api.Endpoints.Admin;

[EndpointMapper]
public static class AdminAppEndpoint
{
    public static void MapAdminAppEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/v1/admin/tenants/{tenantId}/apps")
            .WithTags("Admin - Apps")
            .WithGroupName("v1")
            .RequireAuthorization();

        group.MapGet("/", async ([FromRoute] int tenantId, [FromServices] IAdminAppAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetAllAsync(tenantId, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Apps", "Read")
        .WithName("AdminGetAllApps")
        .WithSummary("Swagger.Endpoint.Admin.App.GetAll.Summary")
        .Produces<IEnumerable<AppResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapGet("/{id}", async ([FromRoute] int tenantId, [FromRoute] int id, [FromServices] IAdminAppAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetByIdAsync(tenantId, id, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Apps", "Read")
        .WithName("AdminGetAppById")
        .WithSummary("Swagger.Endpoint.Admin.App.GetById.Summary")
        .Produces<AppDetailResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapGet("/paged", async ([FromRoute] int tenantId, [AsParameters] PagedFilterRequest request, [FromServices] IAdminAppAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetPagedAsync(tenantId, request, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Apps", "Read")
        .WithName("AdminGetAppsPaged")
        .WithSummary("Swagger.Endpoint.Admin.App.GetPaged.Summary")
        .Produces<ListPageResponse<AppResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapPost("/", async ([FromRoute] int tenantId, [FromBody] CreateAppRequest request, [FromServices] IAdminAppAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.CreateAsync(tenantId, request, ct);
            return notify.CustomResponse(201);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Apps", "Create")
        .WithName("AdminCreateApp")
        .WithSummary("Swagger.Endpoint.Admin.App.Create.Summary")
        .Produces(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError)
        .WithValidation<CreateAppRequest>();

        group.MapPut("/{id}", async ([FromRoute] int tenantId, [FromRoute] int id, [FromBody] UpdateAppRequest request, [FromServices] IAdminAppAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.UpdateAsync(tenantId, id, request, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Apps", "Update")
        .WithName("AdminUpdateApp")
        .WithSummary("Swagger.Endpoint.Admin.App.Update.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError)
        .WithValidation<UpdateAppRequest>();

        group.MapPatch("/{id}/activate", async ([FromRoute] int tenantId, [FromRoute] int id, [FromServices] IAdminAppAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.ActivateAsync(tenantId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Apps", "Activate")
        .WithName("AdminActivateApp")
        .WithSummary("Swagger.Endpoint.Admin.App.Activate.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapPatch("/{id}/deactivate", async ([FromRoute] int tenantId, [FromRoute] int id, [FromServices] IAdminAppAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.DeactivateAsync(tenantId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Apps", "Deactivate")
        .WithName("AdminDeactivateApp")
        .WithSummary("Swagger.Endpoint.Admin.App.Deactivate.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapDelete("/{id}", async ([FromRoute] int tenantId, [FromRoute] int id, [FromServices] IAdminAppAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.DeleteAsync(tenantId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Apps", "Delete")
        .WithName("AdminDeleteApp")
        .WithSummary("Swagger.Endpoint.Admin.App.Delete.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}
