using AnseremTest.Core.Models;

namespace AnseremTest.Core;

/// <summary>
/// Implements the business rule for filling and filtering the Copy field of an email.
/// </summary>
/// <remarks>
/// Rules, applied in order:
/// <list type="number">
///   <item><description>
///     If any address in To or Copy matches an address from the exception list,
///     substitution is suppressed and all substitution addresses are removed from Copy.
///   </description></item>
///   <item><description>
///     Otherwise, for every domain present in To or Copy that has a substitution rule,
///     the rule's addresses are appended to Copy, skipping addresses already present
///     in To or Copy (no duplicates).
///   </description></item>
/// </list>
/// The To field is never modified in terms of its addresses; both fields are
/// normalised to the canonical textual format on output.
/// </remarks>
public sealed class CopyFilterService
{
    private readonly Dictionary<string, SubstitutionRule> _rulesByDomain;
    private readonly HashSet<string> _exceptions;
    private readonly HashSet<string> _allSubstitutionAddresses;

    /// <summary>Creates a service using the supplied configuration.</summary>
    public CopyFilterService(EmailFilterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        _rulesByDomain = new Dictionary<string, SubstitutionRule>(StringComparer.OrdinalIgnoreCase);
        foreach (var rule in config.DomainRules)
        {
            var domain = rule.Domain.Trim();
            if (domain.Length == 0)
                continue;

            _rulesByDomain[domain] = rule;
        }

        _exceptions = new HashSet<string>(
            config.Exceptions
                .SelectMany(e => e.Addresses)
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Select(a => a.Trim()),
            StringComparer.OrdinalIgnoreCase);

        _allSubstitutionAddresses = new HashSet<string>(
            config.DomainRules.SelectMany(r => r.Addresses),
            StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Applies the Copy filling/filtering rule and returns a new email instance.
    /// </summary>
    /// <param name="email">The incoming email. Its To and Copy fields are parsed and re-formatted.</param>
    /// <returns>A new email with the resulting To and Copy fields.</returns>
    public Email Apply(Email email)
    {
        ArgumentNullException.ThrowIfNull(email);

        var to = EmailAddressParser.Parse(email.To);
        var copy = EmailAddressParser.Parse(email.Copy);

        var result = email.Clone();
        result.To = EmailAddressFormatter.Format(to);

        // 1) Exception branch: any exception address present in To/Copy suppresses
        //    substitution and strips substitution addresses from Copy.
        var hasException = to.Concat(copy).Any(address => _exceptions.Contains(address));
        if (hasException)
        {
            var filtered = copy
                .Where(address => !_allSubstitutionAddresses.Contains(address))
                .ToList();

            result.Copy = EmailAddressFormatter.Format(filtered);
            return result;
        }

        // 2) Substitution branch: append per-domain addresses for every matching
        //    domain present in To or Copy, skipping duplicates already present.
        var newCopy = new List<string>(copy);
        var present = new HashSet<string>(to.Concat(copy), StringComparer.OrdinalIgnoreCase);
        var processedDomains = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var address in to.Concat(copy))
        {
            var domain = EmailAddressParser.GetDomain(address);
            if (domain is null || !processedDomains.Add(domain))
                continue;

            if (!_rulesByDomain.TryGetValue(domain, out var rule))
                continue;

            foreach (var substitution in rule.Addresses)
            {
                if (present.Add(substitution))
                    newCopy.Add(substitution);
            }
        }

        result.Copy = EmailAddressFormatter.Format(newCopy);
        return result;
    }
}
