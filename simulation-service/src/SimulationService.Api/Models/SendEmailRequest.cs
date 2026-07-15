using System.ComponentModel.DataAnnotations;

namespace SimulationService.Api.Models;

/// <summary>
/// Payload the management service sends to trigger a simulated phishing email.
/// </summary>
public class SendEmailRequest
{
    /// <summary>
    /// Unique, opaque identifier for the attempt. It is embedded in the tracking
    /// link so a later click can be attributed to exactly this attempt.
    /// </summary>
    [Required]
    public string TrackingId { get; set; } = string.Empty;

    /// <summary>The address the simulated email is delivered to.</summary>
    [Required]
    [EmailAddress]
    public string TargetEmail { get; set; } = string.Empty;
}
