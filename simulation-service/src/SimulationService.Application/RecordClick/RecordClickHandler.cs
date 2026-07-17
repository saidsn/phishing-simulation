using Microsoft.Extensions.Logging;
using SimulationService.Application.Abstractions;

namespace SimulationService.Application.RecordClick;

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
