using Microsoft.AspNetCore.Mvc;
using SimulationService.Api.Models;
using SimulationService.Application.SendPhishingEmail;

namespace SimulationService.Api.Controllers;

[ApiController]
[Route("api/simulation")]
public class SimulationController : ControllerBase
{
    private readonly SendPhishingEmailHandler _handler;
    private readonly ILogger<SimulationController> _logger;

    public SimulationController(SendPhishingEmailHandler handler, ILogger<SimulationController> logger)
    {
        _handler = handler;
        _logger = logger;
    }

    [HttpPost("send")]
    public async Task<ActionResult<SendEmailResponse>> Send(
        [FromBody] SendEmailRequest request,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        try
        {
            var result = await _handler.HandleAsync(
                new SendPhishingEmailCommand(request.TrackingId, request.TargetEmail),
                ct);

            return Ok(new SendEmailResponse
            {
                TrackingId = result.TrackingId,
                TrackingUrl = result.TrackingUrl,
                SentAt = result.SentAt.UtcDateTime
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send simulated email for {TrackingId}", request.TrackingId);
            return Problem(
                title: "Failed to send simulated email",
                detail: ex.Message,
                statusCode: StatusCodes.Status502BadGateway);
        }
    }
}
