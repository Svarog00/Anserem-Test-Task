namespace AnseremTest.Core.Models;

/// <summary>
/// Describes an exception entry ("Список исключений"): for a given domain, the set
/// of addresses that suppress substitution. When any of these addresses is present
/// in To or Copy, substitution is not performed and substitution addresses are
/// removed from Copy.
/// </summary>
public sealed class ExceptionRule
{
    /// <summary>Domain the exception addresses belong to (e.g. "tbank.ru").</summary>
    public string Domain { get; set; } = string.Empty;

    /// <summary>Addresses that trigger the exception.</summary>
    public List<string> Addresses { get; set; } = new();
}
