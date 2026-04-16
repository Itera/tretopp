using HuMotivatoren.Core.Models;

namespace HuMotivatoren.Core.Services;

public interface IMotivationService
{
    Task<MotivationResponse> MotivateAsync(MotivationRequest request, CancellationToken ct = default);
}
