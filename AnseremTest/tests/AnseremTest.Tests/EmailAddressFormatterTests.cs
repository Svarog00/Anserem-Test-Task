using AnseremTest.Core;
using Xunit;

namespace AnseremTest.Tests;

public class EmailAddressFormatterTests
{
    [Fact]
    public void Format_Empty_ReturnsEmptyString()
        => Assert.Equal(string.Empty, EmailAddressFormatter.Format(Array.Empty<string>()));

    [Fact]
    public void Format_Single_ReturnsBareAddressWithoutSeparator()
        => Assert.Equal("user@domain.com", EmailAddressFormatter.Format(new[] { "user@domain.com" }));

    [Fact]
    public void Format_Multiple_UsesSemicolonSeparatorWithTrailingSemicolon()
        => Assert.Equal(
            "a@x.com; b@y.com; c@z.com;",
            EmailAddressFormatter.Format(new[] { "a@x.com", "b@y.com", "c@z.com" }));

    [Fact]
    public void Format_Throws_OnNull()
        => Assert.Throws<ArgumentNullException>(() => EmailAddressFormatter.Format(null!));
}
