namespace SimulationService.Application.SendPhishingEmail;

public sealed record SendPhishingEmailCommand(string TrackingId, string TargetEmail);
