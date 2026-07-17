using Microsoft.AspNetCore.Mvc;
using SimulationService.Api.Pages;
using SimulationService.Application.RecordClick;

namespace SimulationService.Api.Controllers;

public class TrackController : ApiControllerBase
{
    private readonly RecordClickHandler _handler;
    private readonly AwarenessPageProvider _awarenessPage;

    public TrackController(RecordClickHandler handler, AwarenessPageProvider awarenessPage)
    {
        _handler = handler;
        _awarenessPage = awarenessPage;
    }

    [HttpGet("{trackingId}")]
    [Produces("text/html")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Track(string trackingId, CancellationToken ct)
    {
        await _handler.HandleAsync(trackingId, ct);
        return Content(_awarenessPage.Html, "text/html");
    }
}
