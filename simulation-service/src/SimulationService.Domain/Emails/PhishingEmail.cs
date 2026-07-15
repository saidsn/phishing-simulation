namespace SimulationService.Domain.Emails;

/// <summary>
/// A fully composed simulated phishing email, ready to be delivered. This is a
/// value object: it has no identity and is immutable once built.
/// </summary>
public sealed record PhishingEmail(string Recipient, string Subject, string HtmlBody, string TextBody);
