namespace SimulationService.Infrastructure.Options;

/// <summary>
/// SMTP settings used to deliver the simulated phishing email. In local
/// development these point at a mail catcher (Mailpit) so no real message ever
/// leaves the test environment.
/// </summary>
public class SmtpOptions
{
    public const string SectionName = "Smtp";

    public string Host { get; set; } = "localhost";

    public int Port { get; set; } = 1025;

    public bool UseSsl { get; set; } = false;

    public string? Username { get; set; }

    public string? Password { get; set; }

    public string FromAddress { get; set; } = "security-team@phishsim.local";

    public string FromName { get; set; } = "IT Security Team";
}
