using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using SimulationService.Options;

namespace SimulationService.Services;

/// <summary>
/// Typed HttpClient that calls the management service's internal callback.
/// The base address and auth header are configured in <c>Program.cs</c>.
/// </summary>
public class ManagementClient : IManagementClient
{
    private readonly HttpClient _http;
    private readonly ILogger<ManagementClient> _logger;

    public ManagementClient(HttpClient http, ILogger<ManagementClient> logger)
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
