using AnseremTest.Core;
using AnseremTest.Core.Models;
using Xunit;

namespace AnseremTest.Tests;

/// <summary>
/// Tests for the Copy filling/filtering business rule. The configuration mirrors
/// the data implied by the examples in Docs/Description.md.
/// </summary>
public class CopyFilterServiceTests
{
    private static EmailFilterConfig CreateConfig() => new()
    {
        DomainRules =
        {
            new SubstitutionRule { Domain = "alfa.com", Addresses = { "v.vladislavovich@alfa.com" } },
            new SubstitutionRule
            {
                Domain = "tbank.ru",
                Addresses = { "t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru" }
            }
        },
        Exceptions =
        {
            new ExceptionRule { Domain = "tbank.ru", Addresses = { "i.ivanov@tbank.ru" } },
            new ExceptionRule { Domain = "acl.com", Addresses = { "t.kogni@acl.com" } }
        }
    };

    private static Email Apply(string? to, string? copy)
        => new CopyFilterService(CreateConfig()).Apply(new Email { To = to, Copy = copy });

    // --- Examples from the assignment -------------------------------------

    [Fact]
    public void Example1_AddsSubstitutionAddress_WhenDomainMatchesAndNoException()
    {
        var result = Apply(
            "q.qweshnikov@batut.com; w.petrov@alfa.com;",
            "f.patit@buisness.com");

        Assert.Equal("q.qweshnikov@batut.com; w.petrov@alfa.com;", result.To);
        Assert.Equal("f.patit@buisness.com; v.vladislavovich@alfa.com;", result.Copy);
    }

    [Fact]
    public void Example2_DoesNotSubstitute_WhenExceptionPresent()
    {
        var result = Apply("t.kogni@acl.com", "i.ivanov@tbank.ru");

        Assert.Equal("t.kogni@acl.com", result.To);
        Assert.Equal("i.ivanov@tbank.ru", result.Copy);
    }

    [Fact]
    public void Example3_RemovesSubstitutionAddresses_WhenExceptionPresent()
    {
        var result = Apply(
            to: "t.kogni@acl.com; i.ivanov@tbank.ru;",
            copy: "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;");

        Assert.Equal("t.kogni@acl.com; i.ivanov@tbank.ru;", result.To);
        Assert.Equal("e.gras@tbank.ru", result.Copy);
    }

    [Fact]
    public void Example4_LeavesUnchanged_WhenNoDomainOrExceptionMatches()
    {
        var result = Apply("z.xcy@email.com", "p.rivet@email.com");

        Assert.Equal("z.xcy@email.com", result.To);
        Assert.Equal("p.rivet@email.com", result.Copy);
    }

    // --- Edge cases ------------------------------------------------------

    [Fact]
    public void DoesNotDuplicate_WhenSubstitutionAddressAlreadyInCopy()
    {
        var result = Apply("w.petrov@alfa.com", "v.vladislavovich@alfa.com");

        Assert.Equal("v.vladislavovich@alfa.com", result.Copy);
    }

    [Fact]
    public void DoesNotDuplicate_WhenSubstitutionAddressAlreadyInTo()
    {
        var result = Apply("w.petrov@alfa.com; v.vladislavovich@alfa.com;", null);

        Assert.Equal(string.Empty, result.Copy);
    }

    [Fact]
    public void AddsSubstitution_WhenCopyIsEmpty()
    {
        var result = Apply("w.petrov@alfa.com", null);

        Assert.Equal("v.vladislavovich@alfa.com", result.Copy);
    }

    [Fact]
    public void AddsForMultipleMatchingDomains()
    {
        var result = Apply("a@alfa.com", "b@tbank.ru");

        Assert.Equal(
            "b@tbank.ru; v.vladislavovich@alfa.com; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;",
            result.Copy);
    }

    [Fact]
    public void DomainMatching_IsCaseInsensitive()
    {
        var result = Apply("w.petrov@ALFA.COM", "f.patit@buisness.com");

        Assert.Equal("f.patit@buisness.com; v.vladislavovich@alfa.com;", result.Copy);
    }

    [Fact]
    public void ExceptionMatching_IsCaseInsensitive_AndStripsSubstitutionAddresses()
    {
        var result = Apply("I.IVANOV@TBANK.RU", "t.tbankovich@tbank.ru");

        Assert.Equal(string.Empty, result.Copy);
    }

    [Fact]
    public void TrimsWhitespaceAndIgnoresEmptyEntries()
    {
        var result = Apply("  w.petrov@alfa.com  ", " ;  ; ");

        Assert.Equal("w.petrov@alfa.com", result.To);
        Assert.Equal("v.vladislavovich@alfa.com", result.Copy);
    }

    [Fact]
    public void EmptyFields_ProduceEmptyOutput()
    {
        var result = Apply(null, null);

        Assert.Equal(string.Empty, result.To);
        Assert.Equal(string.Empty, result.Copy);
    }

    [Fact]
    public void DoesNotModifyOtherFields()
    {
        var email = new Email
        {
            From = "sender@x.com",
            To = "w.petrov@alfa.com",
            Copy = null,
            BlindCopy = "bcc@x.com",
            Title = "Hi",
            Body = "Body"
        };

        var result = new CopyFilterService(CreateConfig()).Apply(email);

        Assert.Equal("sender@x.com", result.From);
        Assert.Equal("bcc@x.com", result.BlindCopy);
        Assert.Equal("Hi", result.Title);
        Assert.Equal("Body", result.Body);
    }
}
