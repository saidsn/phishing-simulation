using System.ComponentModel.DataAnnotations;

namespace SimulationService.Application.SendPhishingEmail;

public sealed record SendPhishingEmailCommand(
    [Required] string TrackingId,
    [Required, EmailAddress] string TargetEmail);
