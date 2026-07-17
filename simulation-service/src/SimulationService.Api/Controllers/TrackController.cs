using Microsoft.AspNetCore.Mvc;
using SimulationService.Api.Pages;
using SimulationService.Application.RecordClick;

namespace SimulationService.Api.Controllers;

/// <summary>
/// The public endpoint the tracking link resolves to. When the target opens it,
/// the click is recorded via the use case and the target is shown a short
/// awareness page loaded from Templates/awareness.html.
/// </summary>
[ApiController]
[Route("track")]
public class TrackController : ControllerBase
{
    private readonly RecordClickHandler _handler;
    private readonly AwarenessPageProvider _awarenessPage;

    public TrackController(RecordClickHandler handler, AwarenessPageProvider awarenessPage)
    {
        _handler = handler;
        _awarenessPage = awarenessPage;
    }

    [HttpGet("{trackingId}")]
    public async Task<IActionResult> Track(string trackingId, CancellationToken ct)
    {
        await _handler.HandleAsync(trackingId, ct);
        return Content(_awarenessPage.Html, "text/html");
    }
}
