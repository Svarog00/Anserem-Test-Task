namespace AnseremTest.Core.Models;

/// <summary>
/// Represents an email message as a set of textual fields, mirroring the fields
/// described in the test assignment: From, To, Copy, BlindCopy, Title, Body.
/// </summary>
public sealed class Email
{

    /// <summary>Primary recipients.</summary>
    public string? To { get; set; }

    /// <summary>Carbon-copy recipients. This is the field that gets filled/filtered.</summary>
    public string? Copy { get; set; }

    /// <summary>Creates a shallow copy of this email.</summary>
    public Email Clone() => new()
    {
        To = To,
        Copy = Copy
    };
}
