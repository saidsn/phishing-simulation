using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using SimulationService.Application.Abstractions;

namespace SimulationService.Infrastructure.Management;

/// <summary>
/// Adapter that implements <see cref="IManagementNotifier"/> with a typed
/// HttpClient calling the management service's internal callback. The base
/// address and auth header are configured when the client is registered.
/// </summary>
public sealed class ManagementApiClient : IManagementNotifier
{
    private readonly HttpClient _http;
    private readonly ILogger<ManagementApiClient> _logger;

    public ManagementApiClient(HttpClient http, ILogger<ManagementApiClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<bool> ReportClickAsync(string trackingId, CancellationToken ct)
    {
        try
        {
            var response = await _http.PostAsJsonAsync(
                "internal/attempts/clicked",
                new { trackingId },
                ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Management service rejected click for {TrackingId}: {Status}",
                    trackingId, (int)response.StatusCode);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to report click for {TrackingId}", trackingId);
            return false;
        }
    }
}
