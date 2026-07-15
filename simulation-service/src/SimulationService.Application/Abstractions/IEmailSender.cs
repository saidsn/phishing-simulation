using SimulationService.Domain.Emails;

namespace SimulationService.Application.Abstractions;

/// <summary>
/// Outbound port for delivering an email. Implemented in the infrastructure
/// layer. Throws if the message cannot be sent so the caller can surface the
/// failure to the management service.
/// </summary>
public interface IEmailSender
{
    Task SendAsync(PhishingEmail email, CancellationToken ct);
}
