using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Refit;
using SimulationService.Infrastructure.Management;
using Xunit;

namespace SimulationService.Tests.Infrastructure;

public class ManagementApiClientTests
{
    [Fact]
    public async Task ReportClickAsync_returns_true_and_forwards_the_tracking_id()
    {
        var api = new Mock<IManagementApi>();
        api
            .Setup(a => a.ReportClickAsync(It.IsAny<ClickCallbackRequest>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var client = new ManagementApiClient(api.Object, NullLogger<ManagementApiClient>.Instance);

        var result = await client.ReportClickAsync("t1", CancellationToken.None);

        Assert.True(result);
        api.Verify(
            a => a.ReportClickAsync(It.Is<ClickCallbackRequest>(r => r.TrackingId == "t1"), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ReportClickAsync_returns_false_when_management_rejects_the_call()
    {
        var apiException = await ApiException.Create(
            new HttpRequestMessage(HttpMethod.Post, "http://management/api/internal/attempts/clicked"),
            HttpMethod.Post,
            new HttpResponseMessage(HttpStatusCode.NotFound),
            new RefitSettings());

        var api = new Mock<IManagementApi>();
        api
            .Setup(a => a.ReportClickAsync(It.IsAny<ClickCallbackRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(apiException);

        var client = new ManagementApiClient(api.Object, NullLogger<ManagementApiClient>.Instance);

        var result = await client.ReportClickAsync("t1", CancellationToken.None);

        Assert.False(result);
    }

    [Fact]
    public async Task ReportClickAsync_returns_false_on_an_unexpected_error()
    {
        var api = new Mock<IManagementApi>();
        api
            .Setup(a => a.ReportClickAsync(It.IsAny<ClickCallbackRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("connection refused"));

        var client = new ManagementApiClient(api.Object, NullLogger<ManagementApiClient>.Instance);

        var result = await client.ReportClickAsync("t1", CancellationToken.None);

        Assert.False(result);
    }
}
