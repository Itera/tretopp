using HuMotivatoren.Core.Models;
using HuMotivatoren.Core.Services;

namespace HuMotivatoren.Api.Endpoints;

public static class MotivationEndpoints
{
    public static RouteGroupBuilder MapMotivationEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/motivate");

        group.MapPost("/", async (MotivationRequest request, IMotivationService service, CancellationToken ct) =>
        {
            var response = await service.MotivateAsync(request, ct);
            return Results.Ok(response);
        });

        return group;
    }
}
