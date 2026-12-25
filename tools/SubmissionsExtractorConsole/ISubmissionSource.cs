using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SubmissionsExtractorConsole;

/// <summary>
/// A normalized representation of a HackerRank submission.
/// </summary>
public record Submission(
    string Name,         // The original name from the JSON
    string Language,     // The "raw" language string (e.g., "cpp", "csharp")
    string Code,         // The raw source code
    double Score,        // The score as a decimal (e.g., 1.0 for 100%)
    string Contest        // The contest name (if any)
);

/// <summary>
/// Strategy for obtaining submissions. 
/// Currently used for .json.gz files, but allows for future live API integration.
/// </summary>
public interface ISubmissionSource
{
    /// <summary>
    /// A descriptive name for the source (e.g., "export: profile.json.gz")
    /// </summary>
    string DisplayName { get; }

    /// <summary>
    /// Fetches a list of submissions from the source.
    /// </summary>
    Task<IReadOnlyList<Submission>> GetSubmissionsAsync(CancellationToken ct = default);
}
