using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using SimulationService.Api.Controllers;
using SimulationService.Application.Abstractions;
using SimulationService.Application.Options;
using SimulationService.Application.SendPhishingEmail;
using SimulationService.Domain.Emails;
using Xunit;

namespace SimulationService.Tests.Api;

public class SimulationControllerTests
{
    private static SimulationController CreateController(IEmailSender emailSender)
    {
        var handler = new SendPhishingEmailHandler(
            emailSender,
            Options.Create(new TrackingOptions { PublicBaseUrl = "http://host:5080" }),
            TimeProvider.System);
        return new SimulationController(handler, NullLogger<SimulationController>.Instance);
    }

    [Fact]
    public async Task Send_returns_ok_with_the_result_on_success()
    {
        var emailSender = new Mock<IEmailSender>();
        emailSender
            .Setup(s => s.SendAsync(It.IsAny<PhishingEmail>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var controller = CreateController(emailSender.Object);

        var result = await controller.Send(
            new SendPhishingEmailCommand("t1", "victim@example.com"),
            CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<SendPhishingEmailResult>(ok.Value);
        Assert.Equal("t1", payload.TrackingId);
        Assert.Equal("http://host:5080/api/track/t1", payload.TrackingUrl);
    }

    [Fact]
    public async Task Send_returns_502_when_the_send_fails()
    {
        var emailSender = new Mock<IEmailSender>();
        emailSender
            .Setup(s => s.SendAsync(It.IsAny<PhishingEmail>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("smtp down"));

        var controller = CreateController(emailSender.Object);

        var result = await controller.Send(
            new SendPhishingEmailCommand("t1", "victim@example.com"),
            CancellationToken.None);

        var problem = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status502BadGateway, problem.StatusCode);
    }
}
