namespace SimulationService.Application.SendPhishingEmail;

/// <summary>Input to the "send a simulated phishing email" use case.</summary>
public sealed record SendPhishingEmailCommand(string TrackingId, string TargetEmail);
