using System.Net;
using System.Net.Http.Json;
using System.Text;
using AnseremTest.Core.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace AnseremTest.Tests;

/// <summary>
/// Integration tests for the ASP.NET Core web service. They exercise the real
/// HTTP pipeline (routing, model binding, JSON serialization) through
/// <see cref="WebApplicationFactory{TEntryPoint}"/> and reuse the
/// config.json shipped with the web project.
/// </summary>
public class CopyFilterApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public CopyFilterApiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private async Task<Email> PostAsync(string? to, string? copy)
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/copy-filter",
            new Email { From = "sender@x.com", To = to, Copy = copy });

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<Email>();
        Assert.NotNull(result);
        return result!;
    }

    // --- Examples from the assignment -------------------------------------

    [Fact]
    public async Task Example1_AddsSubstitutionAddress_WhenDomainMatchesAndNoException()
    {
        var result = await PostAsync(
            "q.qweshnikov@batut.com; w.petrov@alfa.com;",
            "f.patit@buisness.com");

        Assert.Equal("q.qweshnikov@batut.com; w.petrov@alfa.com;", result.To);
        Assert.Equal("f.patit@buisness.com; v.vladislavovich@alfa.com;", result.Copy);
    }

    [Fact]
    public async Task Example2_DoesNotSubstitute_WhenExceptionPresent()
    {
        var result = await PostAsync("t.kogni@acl.com", "i.ivanov@tbank.ru");

        Assert.Equal("t.kogni@acl.com", result.To);
        Assert.Equal("i.ivanov@tbank.ru", result.Copy);
    }

    [Fact]
    public async Task Example3_RemovesSubstitutionAddresses_WhenExceptionPresent()
    {
        var result = await PostAsync(
            "t.kogni@acl.com; i.ivanov@tbank.ru;",
            "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;");

        Assert.Equal("t.kogni@acl.com; i.ivanov@tbank.ru;", result.To);
        Assert.Equal("e.gras@tbank.ru", result.Copy);
    }

    [Fact]
    public async Task Example4_LeavesUnchanged_WhenNoDomainOrExceptionMatches()
    {
        var result = await PostAsync("z.xcy@email.com", "p.rivet@email.com");

        Assert.Equal("z.xcy@email.com", result.To);
        Assert.Equal("p.rivet@email.com", result.Copy);
    }

    // --- Edge cases -------------------------------------------------------

    [Fact]
    public async Task DoesNotDuplicate_WhenSubstitutionAddressAlreadyInCopy()
    {
        var result = await PostAsync("w.petrov@alfa.com", "v.vladislavovich@alfa.com");

        Assert.Equal("v.vladislavovich@alfa.com", result.Copy);
    }

    [Fact]
    public async Task PreservesOtherFields()
    {
        var result = await PostAsync("w.petrov@alfa.com", null);

        Assert.Equal("sender@x.com", result.From);
        Assert.Equal("v.vladislavovich@alfa.com", result.Copy);
    }

    [Fact]
    public async Task Returns400_WhenBodyIsEmpty()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsync(
            "/api/copy-filter",
            new StringContent(string.Empty, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
