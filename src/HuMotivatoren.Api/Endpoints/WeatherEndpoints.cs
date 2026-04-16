using HuMotivatoren.Core.Services;

namespace HuMotivatoren.Api.Endpoints;

public static class WeatherEndpoints
{
    public static RouteGroupBuilder MapWeatherEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/weather");

        group.MapGet("/", async (
            double lat,
            double lon,
            IWeatherService service,
            CancellationToken ct) =>
        {
            var errors = new Dictionary<string, string[]>();
            if (double.IsNaN(lat) || lat < -90 || lat > 90)
            {
                errors["lat"] = new[] { "lat must be between -90 and 90" };
            }
            if (double.IsNaN(lon) || lon < -180 || lon > 180)
            {
                errors["lon"] = new[] { "lon must be between -180 and 180" };
            }
            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            try
            {
                var snapshot = await service.GetAsync(lat, lon, ct);
                return Results.Ok(snapshot);
            }
            catch (WeatherApiException ex)
            {
                return Results.Problem(statusCode: 502, detail: ex.Message, title: "Weather upstream failed");
            }
        });

        return group;
    }
}
