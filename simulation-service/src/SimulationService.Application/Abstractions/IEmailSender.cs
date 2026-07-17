using SimulationService.Domain.Emails;

namespace SimulationService.Application.Abstractions;

public interface IEmailSender
{
    Task SendAsync(PhishingEmail email, CancellationToken ct);
}
