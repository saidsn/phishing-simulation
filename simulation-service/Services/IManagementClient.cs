namespace SimulationService.Services;

public interface IManagementClient
{
    /// <summary>
    /// Notifies the management service that a tracking link was clicked so it can
    /// mark the matching attempt as "clicked". Returns false if the management
    /// service did not accept the update.
    /// </summary>
    Task<bool> ReportClickAsync(string trackingId, CancellationToken ct);
}
