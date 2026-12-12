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

    /// <summary>
    /// Per-domain exception rules ("Список исключений"). When any address from an
    /// exception rule is present in To or Copy, substitution is suppressed.
    /// </summary>
    public List<ExceptionRule> Exceptions { get; set; } = new();
}
