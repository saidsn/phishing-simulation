namespace SimulationService.Domain.Emails;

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
        return new TrackingLink(trackingId, $"{baseUrl}/api/track/{trackingId}");
    }
}
