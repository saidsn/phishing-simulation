using Microsoft.AspNetCore.Mvc;
using SimulationService.Application.SendPhishingEmail;

namespace SimulationService.Api.Controllers;

public class SimulationController : ApiControllerBase
{
    private readonly SendPhishingEmailHandler _handler;
    private readonly ILogger<SimulationController> _logger;

    public SimulationController(SendPhishingEmailHandler handler, ILogger<SimulationController> logger)
    {
        _handler = handler;
        _logger = logger;
    }

    [HttpPost("send")]
    [ProducesResponseType(typeof(SendPhishingEmailResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<SendPhishingEmailResult>> Send(
        [FromBody] SendPhishingEmailCommand command,
        CancellationToken ct)
    {
        try
        {
            var result = await _handler.HandleAsync(command, ct);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send simulated email for {TrackingId}", command.TrackingId);
            return Problem(
                title: "Failed to send simulated email",
                detail: ex.Message,
                statusCode: StatusCodes.Status502BadGateway);
        }
    }
}
