namespace SimulationService.Infrastructure.Options;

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
