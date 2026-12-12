namespace AnseremTest.Core.Models;

/// <summary>
/// Root configuration for the Copy filtering feature. Loaded from a JSON file at
/// application startup. Holds the three lists referenced by the assignment:
/// domain rules, substitution addresses and exception addresses.
/// </summary>
public sealed class EmailFilterConfig
{
    /// <summary>
    /// Per-domain substitution rules ("Список доменов" combined with the
    /// "Список адресов для подстановки").
    /// </summary>
    public List<SubstitutionRule> DomainRules { get; set; } = new();

    /// <summary>Addresses that suppress substitution ("Список исключений").</summary>
    public List<string> Exceptions { get; set; } = new();
}
