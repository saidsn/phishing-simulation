namespace SimulationService.Application.SendPhishingEmail;

/// <summary>Outcome of a successful send, returned to the management service.</summary>
public sealed record SendPhishingEmailResult(string TrackingId, string TrackingUrl, DateTimeOffset SentAt);
