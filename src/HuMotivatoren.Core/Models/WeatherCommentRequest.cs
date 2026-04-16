namespace HuMotivatoren.Core.Models;

public record WeatherCommentRequest(double Lat, double Lon, string? Persona = null);

public record WeatherCommentResponse(string Comment, string Attribution);
