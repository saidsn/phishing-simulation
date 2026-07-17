using System.ComponentModel.DataAnnotations;

namespace SimulationService.Api.Models;

public class SendEmailRequest
{
    [Required]
    public string TrackingId { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string TargetEmail { get; set; } = string.Empty;
}
