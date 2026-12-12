namespace AnseremTest.Core.Models;

/// <summary>
/// Describes a business rule: for a given domain, a set of addresses that must be
/// added to the Copy field when the domain is present in To or Copy
/// ("Список доменов" + "Список адресов для подстановки").
/// </summary>
public sealed class SubstitutionRule
{
    /// <summary>Domain that triggers the rule (e.g. "alfa.com").</summary>
    public string Domain { get; set; } = string.Empty;

    /// <summary>Addresses to inject into Copy when the rule matches.</summary>
    public List<string> Addresses { get; set; } = new();
}
