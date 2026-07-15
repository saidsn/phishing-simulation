namespace SimulationService.Domain.Emails;

/// <summary>
/// Builds the content of the simulated phishing email. The lure — the subject
/// line and the body copy — is domain knowledge and is kept independent of how
/// the email is delivered or how the service is configured.
/// </summary>
public static class PhishingEmailFactory
{
    public const string Subject = "Action required: verify your account access";

    public static PhishingEmail Create(string recipient, TrackingLink trackingLink)
    {
        if (string.IsNullOrWhiteSpace(recipient))
        {
            throw new ArgumentException("Recipient is required.", nameof(recipient));
        }

        var url = trackingLink.Url;

        // A deliberately generic "please log in" lure. This is a training
        // simulation, so the content stays tame and the link is obvious.
        var htmlBody = $"""
        <html>
          <body style="font-family: Arial, sans-serif; color: #222;">
            <p>Hello,</p>
            <p>
              We detected an unusual sign-in attempt on your corporate account.
              To keep your access active, please confirm your identity within 24 hours.
            </p>
            <p>
              <a href="{url}"
                 style="background:#2563eb;color:#fff;padding:10px 18px;
                        text-decoration:none;border-radius:4px;display:inline-block;">
                Verify my account
              </a>
            </p>
            <p style="font-size:12px;color:#666;">
              If the button does not work, copy and paste this link into your browser:<br />
              {url}
            </p>
            <p>Thank you,<br />IT Security Team</p>
          </body>
        </html>
        """;

        var textBody =
            "We detected an unusual sign-in attempt on your corporate account.\n" +
            "Please confirm your identity within 24 hours by visiting:\n" +
            url + "\n\nThank you,\nIT Security Team";

        return new PhishingEmail(recipient, Subject, htmlBody, textBody);
    }
}
