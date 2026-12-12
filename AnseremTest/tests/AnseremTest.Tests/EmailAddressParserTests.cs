using AnseremTest.Core;
using Xunit;

namespace AnseremTest.Tests;

public class EmailAddressParserTests
{
    [Fact]
    public void Parse_ReturnsEmpty_ForNull()
        => Assert.Empty(EmailAddressParser.Parse(null));

    [Fact]
    public void Parse_ReturnsEmpty_ForWhitespace()
        => Assert.Empty(EmailAddressParser.Parse("   "));

    [Fact]
    public void Parse_ReturnsSingleAddress()
        => Assert.Equal(new[] { "user@domain.com" }, EmailAddressParser.Parse("user@domain.com"));

    [Fact]
    public void Parse_SplitsListAndTrimsEachEntry()
        => Assert.Equal(
            new[] { "a@x.com", "b@y.com", "c@z.com" },
            EmailAddressParser.Parse(" a@x.com ; b@y.com ;c@z.com;"));

    [Fact]
    public void Parse_DropsEmptyEntries()
        => Assert.Equal(new[] { "a@x.com" }, EmailAddressParser.Parse(";; a@x.com ;; ;"));

    [Theory]
    [InlineData("user@domain.com", "domain.com")]
    [InlineData("user@DOMAIN.COM", "domain.com")]
    [InlineData("a.b@sub.example.org", "sub.example.org")]
    [InlineData("nodomain", null)]
    [InlineData("trailing@", null)]
    [InlineData("", null)]
    public void GetDomain_ReturnsLowerCasedDomain(string address, string? expected)
        => Assert.Equal(expected, EmailAddressParser.GetDomain(address));
}
