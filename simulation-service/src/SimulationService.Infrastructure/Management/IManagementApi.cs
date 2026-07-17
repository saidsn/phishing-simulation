using Refit;

namespace SimulationService.Infrastructure.Management;

public interface IManagementApi
{
    [Post("/api/internal/attempts/clicked")]
    Task ReportClickAsync([Body] ClickCallbackRequest request, CancellationToken ct);
}

public sealed record ClickCallbackRequest(string TrackingId);
