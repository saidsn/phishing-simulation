namespace SimulationService.Services;

public interface IEmailSender
{
    /// <summary>
    /// Delivers an email. Throws if the message cannot be sent so the caller can
    /// mark the attempt as failed.
    /// </summary>
    Task SendAsync(string toEmail, string subject, string htmlBody, string textBody, CancellationToken ct);
}
