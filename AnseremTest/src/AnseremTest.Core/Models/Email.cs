namespace AnseremTest.Core.Models;

/// <summary>
/// Represents an email message as a set of textual fields, mirroring the fields
/// described in the test assignment: From, To, Copy, BlindCopy, Title, Body.
/// </summary>
public sealed class Email
{
    /// <summary>Sender address.</summary>
    public string? From { get; set; }

    /// <summary>Primary recipients.</summary>
    public string? To { get; set; }

    /// <summary>Carbon-copy recipients. This is the field that gets filled/filtered.</summary>
    public string? Copy { get; set; }

    /// <summary>Blind carbon-copy recipients.</summary>
    public string? BlindCopy { get; set; }

    /// <summary>Subject of the message.</summary>
    public string? Title { get; set; }

    /// <summary>Body of the message.</summary>
    public string? Body { get; set; }

    /// <summary>Creates a shallow copy of this email.</summary>
    public Email Clone() => new()
    {
        From = From,
        To = To,
        Copy = Copy,
        BlindCopy = BlindCopy,
        Title = Title,
        Body = Body
    };
}
