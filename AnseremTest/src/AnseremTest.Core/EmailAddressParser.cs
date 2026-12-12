namespace AnseremTest.Core;

/// <summary>
/// Parses a textual email field into a list of individual addresses.
/// Supports both the single-address form ("user@domain.com") and the list form
/// ("user@domain.com; user2@domain.com;").
/// </summary>
public static class EmailAddressParser
{
    private static readonly char[] Separators = { ';', ',' };

    /// <summary>
    /// Splits the raw field into addresses, trimming whitespace and dropping empty
    /// entries. Original casing is preserved so output mirrors the input.
    /// </summary>
    /// <param name="field">Raw field value; may be <c>null</c> or empty.</param>
    /// <returns>An ordered list of non-empty, trimmed addresses.</returns>
    public static IReadOnlyList<string> Parse(string? field)
    {
        if (string.IsNullOrWhiteSpace(field))
            return Array.Empty<string>();

        return field
            .Split(Separators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(address => address.Length > 0)
            .ToArray();
    }

    /// <summary>
    /// Extracts the domain part of an address (the substring after the last '@'),
    /// lower-cased for case-insensitive comparison.
    /// </summary>
    /// <param name="address">A single address.</param>
    /// <returns>The lower-cased domain, or <c>null</c> when the address has no domain.</returns>
    public static string? GetDomain(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
            return null;

        var atIndex = address.LastIndexOf('@');
        if (atIndex < 0 || atIndex == address.Length - 1)
            return null;

        return address[(atIndex + 1)..].Trim().ToLowerInvariant();
    }
}
