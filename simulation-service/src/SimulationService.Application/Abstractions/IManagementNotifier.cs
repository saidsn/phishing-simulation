namespace SimulationService.Application.Abstractions;

/// <summary>
/// Outbound port for notifying the management service that a tracking link was
/// clicked, so it can mark the matching attempt as "clicked". Implemented in the
/// infrastructure layer. Returns false if the update was not accepted.
/// </summary>
public interface IManagementNotifier
{
    Task<bool> ReportClickAsync(string trackingId, CancellationToken ct);
}
