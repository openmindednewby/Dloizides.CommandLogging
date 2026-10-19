using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;

namespace Dloizides.CommandLogging;

/// <summary>
/// The central choke point deciding which command property names are sensitive
/// and must have their values redacted before reaching the log. Case-insensitive
/// substring matching against a default fragment list, extensible at startup via
/// <see cref="AddFragment"/>.
/// </summary>
/// <remarks>
/// Discovered during a 2026-05-27 smoke that found a signup password landing in
/// prod stdout via the command-log line "Property Password : &lt;plaintext&gt;".
/// Add more names via <see cref="AddFragment"/> as new sensitive fields surface.
/// </remarks>
public static class SensitivePropertyNames
{
    /// <summary>The token substituted for a sensitive property value in logs.</summary>
    public const string RedactedPlaceholder = "***";

    /// <summary>
    /// The built-in sensitive-name fragments. A property whose name contains any
    /// of these (case-insensitive) is redacted.
    /// </summary>
    public static readonly IReadOnlyList<string> DefaultFragments = new[]
    {
        "password",
        "secret",
        "token",
        "apikey",
        "api_key",
        "privatekey",
        "private_key",
        "credentials",
        "passcode",
        "pin",
    };

    private static readonly ConcurrentDictionary<string, byte> ExtraFragments = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Registers an additional sensitive-name fragment (case-insensitive). Intended
    /// to be called once at startup. No-op for null/whitespace input.
    /// </summary>
    /// <param name="fragment">A lower-case name fragment, e.g. "ssn".</param>
    [SuppressMessage("Dloizides.Patterns", "DLZ0009", Justification = "Startup registry of sensitive-name fragments, not a cache.")]
    public static void AddFragment(string fragment)
    {
        if (!string.IsNullOrWhiteSpace(fragment))
        {
            ExtraFragments.TryAdd(fragment.Trim(), 0);
        }
    }

    /// <summary>
    /// True when <paramref name="propertyName"/> looks like a sensitive field whose
    /// value must not be written to the log. Case-insensitive substring match against
    /// the default fragments plus any registered via <see cref="AddFragment"/>.
    /// </summary>
    public static bool IsSensitive(string? propertyName)
    {
        if (string.IsNullOrEmpty(propertyName))
        {
            return false;
        }

        foreach (var fragment in DefaultFragments)
        {
            if (propertyName.Contains(fragment, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return ExtraFragments.Keys.Any(
            fragment => propertyName.Contains(fragment, StringComparison.OrdinalIgnoreCase));
    }
}
