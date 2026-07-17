namespace SimulationService.Infrastructure.Options;

public class ManagementOptions
{
    public const string SectionName = "Management";

    public string BaseUrl { get; set; } = "http://localhost:3000";

    public string InternalToken { get; set; } = string.Empty;
}
