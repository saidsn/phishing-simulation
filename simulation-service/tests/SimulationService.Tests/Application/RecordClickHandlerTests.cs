using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SimulationService.Application.Abstractions;
using SimulationService.Application.RecordClick;
using Xunit;

namespace SimulationService.Tests.Application;

public class RecordClickHandlerTests
{
    [Fact]
    public async Task HandleAsync_reports_the_click_to_the_notifier()
    {
        var notifier = new Mock<IManagementNotifier>();
        notifier
            .Setup(n => n.ReportClickAsync("t1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new RecordClickHandler(notifier.Object, NullLogger<RecordClickHandler>.Instance);

        await handler.HandleAsync("t1", CancellationToken.None);

        notifier.Verify(n => n.ReportClickAsync("t1", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_does_not_throw_when_the_callback_is_rejected()
    {
        var notifier = new Mock<IManagementNotifier>();
        notifier
            .Setup(n => n.ReportClickAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var handler = new RecordClickHandler(notifier.Object, NullLogger<RecordClickHandler>.Instance);

        var exception = await Record.ExceptionAsync(() => handler.HandleAsync("t1", CancellationToken.None));

        Assert.Null(exception);
    }
}
