using SimulationService.Options;
using Microsoft.Extensions.Options;

namespace SimulationService.Services;

/// <summary>
/// Builds the content of the simulated phishing email, including the unique
/// tracking link that points back at this service.
/// </summary>
public class PhishingEmailBuilder
{
    private readonly TrackingOptions _tracking;

    public PhishingEmailBuilder(IOptions<TrackingOptions> tracking)
    {
        _tracking = tracking.Value;
    }

    public string BuildTrackingUrl(string trackingId)
    {
        var baseUrl = _tracking.PublicBaseUrl.TrimEnd('/');
        return $"{baseUrl}/track/{trackingId}";
    }

    public string Subject => "Action required: verify your account access";

    public string BuildHtmlBody(string trackingUrl)
    {
        // A deliberately generic "please log in" lure. This is a training
        // simulation, so the content stays tame and the link is obvious.
        return $"""
        <html>
          <body style="font-family: Arial, sans-serif; color: #222;">
            <p>Hello,</p>
            <p>
              We detected an unusual sign-in attempt on your corporate account.
              To keep your access active, please confirm your identity within 24 hours.
            </p>
            <p>
              <a href="{trackingUrl}"
                 style="background:#2563eb;color:#fff;padding:10px 18px;
                        text-decoration:none;border-radius:4px;display:inline-block;">
                Verify my account
              </a>
            </p>
            <p style="font-size:12px;color:#666;">
              If the button does not work, copy and paste this link into your browser:<br />
              {trackingUrl}
            </p>
            <p>Thank you,<br />IT Security Team</p>
          </body>
        </html>
        """;
    }

    public string BuildTextBody(string trackingUrl) =>
        "We detected an unusual sign-in attempt on your corporate account.\n" +
        "Please confirm your identity within 24 hours by visiting:\n" +
        trackingUrl + "\n\nThank you,\nIT Security Team";
}
