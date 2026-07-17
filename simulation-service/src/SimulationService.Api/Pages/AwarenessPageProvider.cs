namespace SimulationService.Api.Pages;

/// <summary>
/// Loads the static awareness page (shown after a tracking link is clicked) from
/// disk once at startup and keeps it in memory, so the file is not re-read on
/// every request. Registered as a singleton.
/// </summary>
public sealed class AwarenessPageProvider
{
    public string Html { get; }

    public AwarenessPageProvider(IWebHostEnvironment environment)
    {
        var path = Path.Combine(environment.ContentRootPath, "Templates", "awareness.html");
        Html = File.ReadAllText(path);
    }
}
