using HuMotivatoren.Core.Models;
using HuMotivatoren.Core.Services;

namespace HuMotivatoren.Api.Endpoints;

public static class MotivationEndpoints
{
    public static RouteGroupBuilder MapMotivationEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/motivate");

        group.MapPost("/", (MotivationRequest request, MotivationService service) =>
        {
            var response = service.Motivate(request);
            return Results.Ok(response);
        });

        return group;
    }
}
