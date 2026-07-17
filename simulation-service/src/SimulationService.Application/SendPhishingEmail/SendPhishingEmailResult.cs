namespace SimulationService.Application.SendPhishingEmail;

public sealed record SendPhishingEmailResult(string TrackingId, string TrackingUrl, DateTimeOffset SentAt);
