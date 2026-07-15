using Microsoft.Extensions.Options;
using SimulationService.Application.Abstractions;
using SimulationService.Application.Options;
using SimulationService.Domain.Emails;

namespace SimulationService.Application.SendPhishingEmail;

/// <summary>
/// Use case: compose the phishing email with its unique tracking link and hand
/// it to the email sender. Orchestrates domain objects and the outbound port;
/// it holds no delivery or configuration details of its own.
/// </summary>
public sealed class SendPhishingEmailHandler
{
    private readonly IEmailSender _emailSender;
    private readonly TrackingOptions _tracking;
    private readonly TimeProvider _timeProvider;

    public SendPhishingEmailHandler(
        IEmailSender emailSender,
        IOptions<TrackingOptions> tracking,
        TimeProvider timeProvider)
    {
        _emailSender = emailSender;
        _tracking = tracking.Value;
        _timeProvider = timeProvider;
    }

    public async Task<SendPhishingEmailResult> HandleAsync(SendPhishingEmailCommand command, CancellationToken ct)
    {
        var trackingLink = TrackingLink.Create(_tracking.PublicBaseUrl, command.TrackingId);
        var email = PhishingEmailFactory.Create(command.TargetEmail, trackingLink);

        await _emailSender.SendAsync(email, ct);

        return new SendPhishingEmailResult(command.TrackingId, trackingLink.Url, _timeProvider.GetUtcNow());
    }
}
