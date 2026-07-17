using Microsoft.AspNetCore.Mvc;
using SimulationService.Api.Pages;
using SimulationService.Application.RecordClick;

namespace SimulationService.Api.Controllers;

[ApiController]
[Route("api/track")]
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
