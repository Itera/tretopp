using HuMotivatoren.Core.Models;

namespace HuMotivatoren.Core.Services;

public interface IWeatherCommentService
{
    Task<WeatherCommentResponse> CommentAsync(WeatherCommentRequest request, CancellationToken ct = default);
}
