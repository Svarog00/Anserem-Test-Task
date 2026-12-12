using AnseremTest.Core;
using Xunit;

namespace AnseremTest.Tests;

public class ConfigLoaderTests
{
    [Fact]
    public void Parse_ReadsDomainRulesAndExceptions()
    {
        const string json = """
        {
          "domainRules": [
            { "domain": "alfa.com", "addresses": [ "v.vladislavovich@alfa.com" ] }
          ],
          "exceptions": [
            { "domain": "tbank.ru", "addresses": [ "i.ivanov@tbank.ru" ] }
          ]
        }
        """;

        var config = ConfigLoader.Parse(json);

        Assert.Single(config.DomainRules);
        Assert.Equal("alfa.com", config.DomainRules[0].Domain);
        Assert.Equal(new[] { "v.vladislavovich@alfa.com" }, config.DomainRules[0].Addresses);
        Assert.Single(config.Exceptions);
        Assert.Equal("tbank.ru", config.Exceptions[0].Domain);
        Assert.Equal(new[] { "i.ivanov@tbank.ru" }, config.Exceptions[0].Addresses);
    }

    [Fact]
    public void Parse_IsCaseInsensitiveForPropertyNames()
    {
        const string json = """{ "DomainRules": [], "Exceptions": [] }""";

        var config = ConfigLoader.Parse(json);

        Assert.Empty(config.DomainRules);
        Assert.Empty(config.Exceptions);
    }

    [Fact]
    public void Parse_Throws_OnInvalidJson()
        => Assert.Throws<InvalidDataException>(() => ConfigLoader.Parse("{ not json }"));

    [Fact]
    public void Parse_Throws_WhenDomainRuleHasNoAddresses()
    {
        const string json = """{ "domainRules": [ { "domain": "x.com", "addresses": [] } ] }""";

        Assert.Throws<InvalidDataException>(() => ConfigLoader.Parse(json));
    }

    [Fact]
    public void Parse_Throws_WhenDomainRuleHasEmptyDomain()
    {
        const string json = """{ "domainRules": [ { "domain": "", "addresses": [ "a@x.com" ] } ] }""";

        Assert.Throws<InvalidDataException>(() => ConfigLoader.Parse(json));
    }

    [Fact]
    public void Parse_Throws_WhenExceptionHasNoAddresses()
    {
        const string json = """{ "exceptions": [ { "domain": "x.com", "addresses": [] } ] }""";

        Assert.Throws<InvalidDataException>(() => ConfigLoader.Parse(json));
    }

    [Fact]
    public void Parse_Throws_WhenExceptionHasEmptyDomain()
    {
        const string json = """{ "exceptions": [ { "domain": "", "addresses": [ "a@x.com" ] } ] }""";

        Assert.Throws<InvalidDataException>(() => ConfigLoader.Parse(json));
    }
}
