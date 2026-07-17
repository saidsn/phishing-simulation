namespace SimulationService.Api.Models;

public class SendEmailResponse
{
    public string TrackingId { get; set; } = string.Empty;

    public string TrackingUrl { get; set; } = string.Empty;

    public DateTime SentAt { get; set; }
}
