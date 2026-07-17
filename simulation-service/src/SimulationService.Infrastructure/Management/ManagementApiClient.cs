using Microsoft.Extensions.Logging;
using Refit;
using SimulationService.Application.Abstractions;

namespace SimulationService.Infrastructure.Management;

public sealed class ManagementApiClient : IManagementNotifier
{
    private readonly IManagementApi _api;
    private readonly ILogger<ManagementApiClient> _logger;

    public ManagementApiClient(IManagementApi api, ILogger<ManagementApiClient> logger)
    {
        _api = api;
        _logger = logger;
    }

    public async Task<bool> ReportClickAsync(string trackingId, CancellationToken ct)
    {
        try
        {
            await _api.ReportClickAsync(new ClickCallbackRequest(trackingId), ct);
            return true;
        }
        catch (ApiException ex)
        {
            _logger.LogWarning(
                "Management service rejected click for {TrackingId}: {Status}",
                trackingId, (int)ex.StatusCode);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to report click for {TrackingId}", trackingId);
            return false;
        }
    }
}
