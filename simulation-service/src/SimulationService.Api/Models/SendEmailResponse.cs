namespace SimulationService.Api.Models;

/// <summary>
/// Result returned to the management service after attempting a send.
/// </summary>
public class SendEmailResponse
{
    public string TrackingId { get; set; } = string.Empty;

    /// <summary>The tracking link that was embedded in the delivered email.</summary>
    public string TrackingUrl { get; set; } = string.Empty;

    public DateTime SentAt { get; set; }
}
