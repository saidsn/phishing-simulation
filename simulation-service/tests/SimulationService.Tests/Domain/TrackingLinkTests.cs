using SimulationService.Domain.Emails;
using Xunit;

namespace SimulationService.Tests.Domain;

public class TrackingLinkTests
{
    [Fact]
    public void Create_builds_url_with_api_track_path()
    {
        var link = TrackingLink.Create("http://host:5080", "abc-123");

        Assert.Equal("abc-123", link.TrackingId);
        Assert.Equal("http://host:5080/api/track/abc-123", link.Url);
    }

    [Fact]
    public void Create_trims_trailing_slash_from_base_url()
    {
        var link = TrackingLink.Create("http://host:5080/", "abc-123");

        Assert.Equal("http://host:5080/api/track/abc-123", link.Url);
    }

    [Theory]
    [InlineData("", "abc")]
    [InlineData("   ", "abc")]
    [InlineData("http://host", "")]
    [InlineData("http://host", "   ")]
    public void Create_throws_when_input_is_missing(string baseUrl, string trackingId)
    {
        Assert.Throws<ArgumentException>(() => TrackingLink.Create(baseUrl, trackingId));
    }
}
