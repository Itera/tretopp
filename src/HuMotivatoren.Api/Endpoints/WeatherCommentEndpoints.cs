using HuMotivatoren.Core.Models;
using HuMotivatoren.Core.Services;

namespace HuMotivatoren.Api.Endpoints;

public static class WeatherCommentEndpoints
{
    public static RouteGroupBuilder MapWeatherCommentEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/weather-comment");

        group.MapGet("/", async (
            double lat,
            double lon,
            string? persona,
            IWeatherCommentService service,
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
                var response = await service.CommentAsync(
                    new WeatherCommentRequest(Lat: lat, Lon: lon, Persona: persona),
                    ct);
                return Results.Ok(response);
            }
            catch (WeatherApiException ex)
            {
                return Results.Problem(statusCode: 502, detail: ex.Message, title: "Weather upstream failed");
            }
        });

        return group;
    }
}
