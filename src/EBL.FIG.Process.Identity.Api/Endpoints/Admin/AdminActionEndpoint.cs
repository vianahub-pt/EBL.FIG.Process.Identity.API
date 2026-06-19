using EBL.FIG.Common.Middleware.Lib.Notifications;
using EBL.FIG.Process.Identity.Api.Endpoints.Base;
using EBL.FIG.Process.Identity.Api.Helpers;
using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.Action;
using EBL.FIG.Process.Identity.Application.Dto.Response.Action;
using EBL.FIG.Process.Identity.Application.Interfaces.Admin;
using Microsoft.AspNetCore.Mvc;

namespace EBL.FIG.Process.Identity.Api.Endpoints.Admin;

[EndpointMapper]
public static class AdminActionEndpoint
{
    public static void MapAdminActionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/v1/admin/tenants/{tenantId}/apps/{appId}/actions")
            .WithTags("Admin - Actions")
            .WithGroupName("v1")
            .RequireAuthorization();

        group.MapGet("/", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromServices] IAdminActionAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetAllAsync(tenantId, appId, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Actions", "Read")
        .WithName("AdminGetAllActions")
        .WithSummary("Swagger.Endpoint.Admin.Action.GetAll.Summary")
        .Produces<IEnumerable<ActionResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapGet("/{id}", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminActionAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetByIdAsync(tenantId, appId, id, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Actions", "Read")
        .WithName("AdminGetActionById")
        .WithSummary("Swagger.Endpoint.Admin.Action.GetById.Summary")
        .Produces<ActionDetailResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapGet("/paged", async ([FromRoute] int tenantId, [FromRoute] int appId, [AsParameters] PagedFilterRequest request, [FromServices] IAdminActionAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetPagedAsync(tenantId, appId, request, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Actions", "Read")
        .WithName("AdminGetActionsPaged")
        .WithSummary("Swagger.Endpoint.Admin.Action.GetPaged.Summary")
        .Produces<ListPageResponse<ActionResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapPost("/", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromBody] CreateActionRequest request, [FromServices] IAdminActionAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.CreateAsync(tenantId, appId, request, ct);
            return notify.CustomResponse(201);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Actions", "Create")
        .WithName("AdminCreateAction")
        .WithSummary("Swagger.Endpoint.Admin.Action.Create.Summary")
        .Produces(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError)
        .WithValidation<CreateActionRequest>();

        group.MapPut("/{id}", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromBody] UpdateActionRequest request, [FromServices] IAdminActionAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.UpdateAsync(tenantId, appId, id, request, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Actions", "Update")
        .WithName("AdminUpdateAction")
        .WithSummary("Swagger.Endpoint.Admin.Action.Update.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError)
        .WithValidation<UpdateActionRequest>();

        group.MapPatch("/{id}/activate", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminActionAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.ActivateAsync(tenantId, appId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Actions", "Activate")
        .WithName("AdminActivateAction")
        .WithSummary("Swagger.Endpoint.Admin.Action.Activate.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapPatch("/{id}/deactivate", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminActionAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.DeactivateAsync(tenantId, appId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Actions", "Deactivate")
        .WithName("AdminDeactivateAction")
        .WithSummary("Swagger.Endpoint.Admin.Action.Deactivate.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapDelete("/{id}", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminActionAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.DeleteAsync(tenantId, appId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Actions", "Delete")
        .WithName("AdminDeleteAction")
        .WithSummary("Swagger.Endpoint.Admin.Action.Delete.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}
