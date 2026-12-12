using System.Text.Json;
using AnseremTest.Core.Models;

namespace AnseremTest.Core;

/// <summary>
/// Loads and validates <see cref="EmailFilterConfig"/> from JSON.
/// </summary>
public static class ConfigLoader
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    /// <summary>Loads configuration from a JSON file on disk.</summary>
    /// <param name="path">Path to the JSON configuration file.</param>
    /// <exception cref="ArgumentException">The path is empty.</exception>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    /// <exception cref="InvalidDataException">The file is not valid configuration.</exception>
    public static EmailFilterConfig Load(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Configuration path must not be empty.", nameof(path));

        if (!File.Exists(path))
            throw new FileNotFoundException($"Configuration file not found: {path}", path);

        var json = File.ReadAllText(path);
        return Parse(json);
    }

    /// <summary>Parses and validates configuration from a JSON string.</summary>
    /// <param name="json">The JSON content.</param>
    /// <exception cref="ArgumentException">The JSON string is empty.</exception>
    /// <exception cref="InvalidDataException">The JSON is malformed or fails validation.</exception>
    public static EmailFilterConfig Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            throw new ArgumentException("Configuration JSON must not be empty.", nameof(json));

        EmailFilterConfig? config;
        try
        {
            config = JsonSerializer.Deserialize<EmailFilterConfig>(json, SerializerOptions);
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("Configuration file contains invalid JSON.", ex);
        }

        if (config is null)
            throw new InvalidDataException("Configuration file produced an empty configuration.");

        Validate(config);
        return config;
    }

    private static void Validate(EmailFilterConfig config)
    {
        config.DomainRules ??= new List<SubstitutionRule>();
        config.Exceptions ??= new List<ExceptionRule>();

        foreach (var rule in config.DomainRules)
        {
            if (string.IsNullOrWhiteSpace(rule.Domain))
                throw new InvalidDataException("Each domain rule must define a non-empty 'domain'.");

            if (rule.Addresses is null || rule.Addresses.Count == 0)
                throw new InvalidDataException(
                    $"Domain rule '{rule.Domain}' must define at least one substitution address.");
        }

        foreach (var exception in config.Exceptions)
        {
            if (string.IsNullOrWhiteSpace(exception.Domain))
                throw new InvalidDataException("Each exception entry must define a non-empty 'domain'.");

            if (exception.Addresses is null || exception.Addresses.Count == 0)
                throw new InvalidDataException(
                    $"Exception entry '{exception.Domain}' must define at least one address.");
        }
    }
}
