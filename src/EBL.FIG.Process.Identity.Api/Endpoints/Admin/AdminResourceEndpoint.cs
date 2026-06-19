using EBL.FIG.Common.Middleware.Lib.Notifications;
using EBL.FIG.Process.Identity.Api.Endpoints.Base;
using EBL.FIG.Process.Identity.Api.Helpers;
using EBL.FIG.Process.Identity.Application.Dto.Base;
using EBL.FIG.Process.Identity.Application.Dto.Request.Resource;
using EBL.FIG.Process.Identity.Application.Dto.Response.Resource;
using EBL.FIG.Process.Identity.Application.Interfaces.Admin;
using Microsoft.AspNetCore.Mvc;

namespace EBL.FIG.Process.Identity.Api.Endpoints.Admin;

[EndpointMapper]
public static class AdminResourceEndpoint
{
    public static void MapAdminResourceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/v1/admin/tenants/{tenantId}/apps/{appId}/resources")
            .WithTags("Admin - Resources")
            .WithGroupName("v1")
            .RequireAuthorization();

        group.MapGet("/", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromServices] IAdminResourceAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetAllAsync(tenantId, appId, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Resources", "Read")
        .WithName("AdminGetAllResources")
        .WithSummary("Swagger.Endpoint.Admin.Resource.GetAll.Summary")
        .Produces<IEnumerable<ResourceResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapGet("/{id}", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminResourceAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetByIdAsync(tenantId, appId, id, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Resources", "Read")
        .WithName("AdminGetResourceById")
        .WithSummary("Swagger.Endpoint.Admin.Resource.GetById.Summary")
        .Produces<ResourceDetailResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapGet("/paged", async ([FromRoute] int tenantId, [FromRoute] int appId, [AsParameters] PagedFilterRequest request, [FromServices] IAdminResourceAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetPagedAsync(tenantId, appId, request, ct);
            return notify.CustomResponse(result);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Resources", "Read")
        .WithName("AdminGetResourcesPaged")
        .WithSummary("Swagger.Endpoint.Admin.Resource.GetPaged.Summary")
        .Produces<ListPageResponse<ResourceResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapPost("/", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromBody] CreateResourceRequest request, [FromServices] IAdminResourceAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.CreateAsync(tenantId, appId, request, ct);
            return notify.CustomResponse(201);
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Resources", "Create")
        .WithName("AdminCreateResource")
        .WithSummary("Swagger.Endpoint.Admin.Resource.Create.Summary")
        .Produces(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError)
        .WithValidation<CreateResourceRequest>();

        group.MapPut("/{id}", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromBody] UpdateResourceRequest request, [FromServices] IAdminResourceAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.UpdateAsync(tenantId, appId, id, request, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Resources", "Update")
        .WithName("AdminUpdateResource")
        .WithSummary("Swagger.Endpoint.Admin.Resource.Update.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError)
        .WithValidation<UpdateResourceRequest>();

        group.MapPatch("/{id}/activate", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminResourceAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.ActivateAsync(tenantId, appId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Resources", "Activate")
        .WithName("AdminActivateResource")
        .WithSummary("Swagger.Endpoint.Admin.Resource.Activate.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapPatch("/{id}/deactivate", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminResourceAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.DeactivateAsync(tenantId, appId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Resources", "Deactivate")
        .WithName("AdminDeactivateResource")
        .WithSummary("Swagger.Endpoint.Admin.Resource.Deactivate.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        group.MapDelete("/{id}", async ([FromRoute] int tenantId, [FromRoute] int appId, [FromRoute] int id, [FromServices] IAdminResourceAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            await appService.DeleteAsync(tenantId, appId, id, ct);
            return notify.CustomResponse();
        })
        .RequireIdentityTenant()
        .CustomAuthorize("BackOffice", "Resources", "Delete")
        .WithName("AdminDeleteResource")
        .WithSummary("Swagger.Endpoint.Admin.Resource.Delete.Summary")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status410Gone)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}
