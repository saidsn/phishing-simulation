using Microsoft.Extensions.Options;
using Moq;
using SimulationService.Application.Abstractions;
using SimulationService.Application.Options;
using SimulationService.Application.SendPhishingEmail;
using SimulationService.Domain.Emails;
using Xunit;

namespace SimulationService.Tests.Application;

public class SendPhishingEmailHandlerTests
{
    private static SendPhishingEmailHandler CreateHandler(
        IEmailSender emailSender,
        DateTimeOffset now,
        string baseUrl = "http://host:5080")
    {
        var options = Options.Create(new TrackingOptions { PublicBaseUrl = baseUrl });
        var time = new Mock<TimeProvider>();
        time.Setup(t => t.GetUtcNow()).Returns(now);
        return new SendPhishingEmailHandler(emailSender, options, time.Object);
    }

    [Fact]
    public async Task HandleAsync_sends_email_and_returns_result()
    {
        PhishingEmail? sent = null;
        var emailSender = new Mock<IEmailSender>();
        emailSender
            .Setup(s => s.SendAsync(It.IsAny<PhishingEmail>(), It.IsAny<CancellationToken>()))
            .Callback<PhishingEmail, CancellationToken>((email, _) => sent = email)
            .Returns(Task.CompletedTask);

        var now = DateTimeOffset.Parse("2026-01-02T03:04:05Z");
        var handler = CreateHandler(emailSender.Object, now);

        var result = await handler.HandleAsync(
            new SendPhishingEmailCommand("track-1", "victim@example.com"),
            CancellationToken.None);

        Assert.Equal("track-1", result.TrackingId);
        Assert.Equal("http://host:5080/api/track/track-1", result.TrackingUrl);
        Assert.Equal(now, result.SentAt);

        Assert.NotNull(sent);
        Assert.Equal("victim@example.com", sent!.Recipient);
        Assert.Contains("http://host:5080/api/track/track-1", sent.HtmlBody);
        emailSender.Verify(
            s => s.SendAsync(It.IsAny<PhishingEmail>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_propagates_when_the_send_fails()
    {
        var emailSender = new Mock<IEmailSender>();
        emailSender
            .Setup(s => s.SendAsync(It.IsAny<PhishingEmail>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("smtp down"));

        var handler = CreateHandler(emailSender.Object, DateTimeOffset.UtcNow);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.HandleAsync(new SendPhishingEmailCommand("track-1", "victim@example.com"), CancellationToken.None));
    }
}
