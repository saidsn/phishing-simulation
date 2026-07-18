using SimulationService.Domain.Emails;
using Xunit;

namespace SimulationService.Tests.Domain;

public class PhishingEmailFactoryTests
{
    [Fact]
    public void Create_populates_recipient_subject_and_bodies()
    {
        var link = TrackingLink.Create("http://host:5080", "t1");

        var email = PhishingEmailFactory.Create("victim@example.com", link);

        Assert.Equal("victim@example.com", email.Recipient);
        Assert.Equal(PhishingEmailFactory.Subject, email.Subject);
        Assert.False(string.IsNullOrWhiteSpace(email.HtmlBody));
        Assert.False(string.IsNullOrWhiteSpace(email.TextBody));
    }

    [Fact]
    public void Create_embeds_the_tracking_url_in_both_bodies()
    {
        var link = TrackingLink.Create("http://host:5080", "t1");

        var email = PhishingEmailFactory.Create("victim@example.com", link);

        Assert.Contains(link.Url, email.HtmlBody);
        Assert.Contains(link.Url, email.TextBody);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_throws_when_recipient_is_missing(string recipient)
    {
        var link = TrackingLink.Create("http://host:5080", "t1");

        Assert.Throws<ArgumentException>(() => PhishingEmailFactory.Create(recipient, link));
    }
}
