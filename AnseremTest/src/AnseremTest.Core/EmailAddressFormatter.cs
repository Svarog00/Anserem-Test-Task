namespace AnseremTest.Core;

/// <summary>
/// Formats a list of addresses back into the textual field representation:
/// <list type="bullet">
///   <item><description>Single address: "user@domain.com".</description></item>
///   <item><description>List: "user@domain.com; user2@domain.com;" (separator "; ", trailing ';').</description></item>
/// </list>
/// </summary>
public static class EmailAddressFormatter
{
    /// <summary>Formats the given addresses into the canonical field string.</summary>
    /// <param name="addresses">Ordered addresses to format.</param>
    /// <returns>The formatted field value (empty string when there are no addresses).</returns>
    public static string Format(IReadOnlyList<string> addresses)
    {
        ArgumentNullException.ThrowIfNull(addresses);

        return addresses.Count switch
        {
            0 => string.Empty,
            1 => addresses[0],
            _ => string.Join("; ", addresses) + ";"
        };
    }
}
