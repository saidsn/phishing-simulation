using Microsoft.AspNetCore.Mvc;
using SimulationService.Services;

namespace SimulationService.Controllers;

/// <summary>
/// The public endpoint the tracking link resolves to. When the target opens it,
/// the click is reported to the management service and the target is shown a
/// short awareness page.
/// </summary>
[ApiController]
[Route("track")]
public class TrackController : ControllerBase
{
    private readonly IManagementClient _managementClient;
    private readonly ILogger<TrackController> _logger;

    public TrackController(IManagementClient managementClient, ILogger<TrackController> logger)
    {
        _managementClient = managementClient;
        _logger = logger;
    }

    [HttpGet("{trackingId}")]
    public async Task<IActionResult> Track(string trackingId, CancellationToken ct)
    {
        _logger.LogInformation("Tracking link opened for {TrackingId}", trackingId);

        // Best-effort: even if the callback fails we still show the awareness
        // page so the target's experience is unaffected.
        await _managementClient.ReportClickAsync(trackingId, ct);

        return Content(AwarenessPageHtml, "text/html");
    }

    private const string AwarenessPageHtml = """
    <!DOCTYPE html>
    <html lang="en">
      <head>
        <meta charset="utf-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1" />
        <title>Phishing Awareness</title>
        <style>
          body { font-family: Arial, sans-serif; background:#f3f4f6; margin:0; padding:0; }
          .card { max-width:520px; margin:64px auto; background:#fff; border-radius:10px;
                  padding:40px; box-shadow:0 4px 16px rgba(0,0,0,.08); text-align:center; }
          h1 { color:#dc2626; }
          p  { color:#374151; line-height:1.55; }
        </style>
      </head>
      <body>
        <div class="card">
          <h1>This was a phishing simulation</h1>
          <p>
            If this had been a real attack, clicking that link could have exposed your
            credentials or your device. Your click has been recorded for security
            awareness training only.
          </p>
          <p>
            <strong>Tip:</strong> check the sender address and hover over links before
            clicking. When in doubt, report the message to your IT team.
          </p>
        </div>
      </body>
    </html>
    """;
}
