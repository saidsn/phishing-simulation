namespace SimulationService.Application.Options;

/// <summary>
/// Controls how the public tracking link embedded in the email is built.
/// <see cref="PublicBaseUrl"/> must be an address the target's browser can reach
/// and that resolves back to this service (for example http://localhost:5080).
/// </summary>
public class TrackingOptions
{
    public const string SectionName = "Tracking";

    public string PublicBaseUrl { get; set; } = "http://localhost:5080";
}
