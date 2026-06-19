using EBL.FIG.Common.Middleware.Lib.Notifications;
using EBL.FIG.Process.Identity.Api.Endpoints.Base;
using EBL.FIG.Process.Identity.Api.Helpers;
using EBL.FIG.Process.Identity.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EBL.FIG.Process.Identity.Api.Endpoints;

[EndpointMapper]
public static class DashboardEndpoint
{
    public static void MapDashboardEndpoints(this IEndpointRouteBuilder app)
    {
        var groupV1 = app.MapGroup("/v1/dashboard").WithTags("Dashboard").WithGroupName("v1").RequireAuthorization();

        groupV1.MapGet("/", async ([FromServices] IDashboardAppService appService, [FromServices] INotify notify, CancellationToken ct) =>
        {
            var result = await appService.GetDashboardAsync(ct);
            return notify.CustomResponse(result);
        })
        .CustomAuthorize("Admin,BackOffice,Manager,Operator", "Dashboard", "Read")
        .WithName("GetDashboard")
        .WithSummary("Swagger.Endpoint.Dashboard.Get.Summary")
        .Produces(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}
