namespace SimulationService.Application.Options;

public class TrackingOptions
{
    public const string SectionName = "Tracking";

    public string PublicBaseUrl { get; set; } = "http://localhost:5080";
}
