using Microsoft.Extensions.Logging;
using SimulationService.Application.Abstractions;

namespace SimulationService.Application.RecordClick;

/// <summary>
/// Use case: record that a tracking link was opened by notifying the management
/// service. Best-effort by design — a failed callback is logged but not thrown,
/// so the target still sees the awareness page.
/// </summary>
public sealed class RecordClickHandler
{
    private readonly IManagementNotifier _notifier;
    private readonly ILogger<RecordClickHandler> _logger;

    public RecordClickHandler(IManagementNotifier notifier, ILogger<RecordClickHandler> logger)
    {
        _notifier = notifier;
        _logger = logger;
    }

    public async Task HandleAsync(string trackingId, CancellationToken ct)
    {
        _logger.LogInformation("Recording click for {TrackingId}", trackingId);

        var accepted = await _notifier.ReportClickAsync(trackingId, ct);
        if (!accepted)
        {
            _logger.LogWarning("Click for {TrackingId} was not accepted by the management service", trackingId);
        }
    }
}
