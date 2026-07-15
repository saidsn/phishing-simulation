namespace SimulationService.Domain.Emails;

/// <summary>
/// The unique link embedded in a phishing email. Opening it is what counts as a
/// "click", so the URL layout (<c>{baseUrl}/track/{trackingId}</c>) is a domain
/// rule and lives here rather than in a controller or configuration.
/// </summary>
public sealed record TrackingLink(string TrackingId, string Url)
{
    public static TrackingLink Create(string publicBaseUrl, string trackingId)
    {
        if (string.IsNullOrWhiteSpace(publicBaseUrl))
        {
            throw new ArgumentException("Public base URL is required.", nameof(publicBaseUrl));
        }

        if (string.IsNullOrWhiteSpace(trackingId))
        {
            throw new ArgumentException("Tracking id is required.", nameof(trackingId));
        }

        var baseUrl = publicBaseUrl.TrimEnd('/');
        return new TrackingLink(trackingId, $"{baseUrl}/track/{trackingId}");
    }
}
