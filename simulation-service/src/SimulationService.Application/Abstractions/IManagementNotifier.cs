namespace SimulationService.Application.Abstractions;

public interface IManagementNotifier
{
    Task<bool> ReportClickAsync(string trackingId, CancellationToken ct);
}
