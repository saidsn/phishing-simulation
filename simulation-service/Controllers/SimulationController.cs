using Microsoft.AspNetCore.Mvc;
using SimulationService.Models;
using SimulationService.Services;

namespace SimulationService.Controllers;

/// <summary>
/// Endpoint the management service calls to actually send a simulated email.
/// </summary>
[ApiController]
[Route("api/simulation")]
public class SimulationController : ControllerBase
{
    private readonly IEmailSender _emailSender;
    private readonly PhishingEmailBuilder _emailBuilder;
    private readonly ILogger<SimulationController> _logger;

    public SimulationController(
        IEmailSender emailSender,
        PhishingEmailBuilder emailBuilder,
        ILogger<SimulationController> logger)
    {
        _emailSender = emailSender;
        _emailBuilder = emailBuilder;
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

        var trackingUrl = _emailBuilder.BuildTrackingUrl(request.TrackingId);

        try
        {
            await _emailSender.SendAsync(
                request.TargetEmail,
                _emailBuilder.Subject,
                _emailBuilder.BuildHtmlBody(trackingUrl),
                _emailBuilder.BuildTextBody(trackingUrl),
                ct);

            return Ok(new SendEmailResponse
            {
                TrackingId = request.TrackingId,
                TrackingUrl = trackingUrl,
                SentAt = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            // The management service turns this failure into a "failed" attempt
            // status rather than the whole request crashing.
            _logger.LogError(ex, "Failed to send simulated email for {TrackingId}", request.TrackingId);
            return Problem(
                title: "Failed to send simulated email",
                detail: ex.Message,
                statusCode: StatusCodes.Status502BadGateway);
        }
    }
}
