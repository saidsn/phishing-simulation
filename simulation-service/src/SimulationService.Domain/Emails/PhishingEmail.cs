namespace SimulationService.Domain.Emails;

public sealed record PhishingEmail(string Recipient, string Subject, string HtmlBody, string TextBody);
