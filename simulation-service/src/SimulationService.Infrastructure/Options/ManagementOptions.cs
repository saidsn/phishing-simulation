namespace SimulationService.Infrastructure.Options;

/// <summary>
/// Settings for calling back into the NestJS management service. When a target
/// clicks a tracking link this service notifies the management service, which
/// owns the database and updates the attempt. The shared token authenticates
/// that internal, service-to-service call.
/// </summary>
public class ManagementOptions
{
    public const string SectionName = "Management";

    public string BaseUrl { get; set; } = "http://localhost:3000";

    public string InternalToken { get; set; } = string.Empty;
}
