namespace SimulationService.Api.Pages;

public sealed class AwarenessPageProvider
{
    public string Html { get; }

    public AwarenessPageProvider(IWebHostEnvironment environment)
    {
        var path = Path.Combine(environment.ContentRootPath, "Templates", "awareness.html");
        Html = File.ReadAllText(path);
    }
}
