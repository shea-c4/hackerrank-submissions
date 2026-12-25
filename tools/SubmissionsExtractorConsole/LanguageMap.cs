using System.Collections.Generic;

namespace SubmissionsExtractorConsole;

/// <summary>
/// A mapping of the raw "language" strings found in the HackerRank export
/// to the expected file extensions.
/// </summary>
public static class LanguageMap
{
    /// <summary>
    /// Map of raw language strings to their primary extension.
    /// Note: These are the keys found in the raw JSON.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> FileExtensions = new Dictionary<string, string>
    {
        { "c", ".c" },
        { "cpp", ".cpp" },
        { "cpp14", ".cpp" },
        { "csharp", ".cs" },
        { "javascript", ".js" },
        { "python", ".py" },
        { "python3", ".py" },
        { "java", ".java" },
        { "java8", ".java" },
        { "text", ".txt" },
        { "haskell", ".hs" },
        { "bash", ".sh" },
        { "mysql", ".sql" }
    };

    /// <summary>
    /// Returns the extension for a given raw language string, or null if the language is unknown.
    /// </summary>
    public static string? GetExtension(string rawLanguage)
    {
        if (FileExtensions.TryGetValue(rawLanguage.ToLowerInvariant(), out var ext))
        {
            return ext;
        }
        return null; // unknown language
    }

    /// <summary>
    /// Helper to check whether a language is known.
    /// </summary>
    public static bool IsKnown(string rawLanguage) => FileExtensions.ContainsKey(rawLanguage.ToLowerInvariant());
}
