using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SubmissionsExtractorConsole;
/// <summary>
/// Implementation of ISubmissionSource that reads a .json.gz file (or plain .json if the file is not compressed).
/// </summary>
public class ExportSubmissionSource : ISubmissionSource
{
    private readonly string _filePath;
    public ExportSubmissionSource(string filePath)
    {
        _filePath = filePath;
    }
    public string DisplayName => $"export: {_filePath}";

    /// <summary>
    /// Opens the .json.gz (or .json) file, parses the JSON, and returns a list of submissions.
    /// The method streams the JSON to avoid loading the whole file into memory.
    /// </summary>
    public async Task<IReadOnlyList<Submission>> GetSubmissionsAsync(CancellationToken ct = default)
    {
        if (!File.Exists(_filePath))
        {
            throw new FileNotFoundException($"The specified file was not found: {_filePath}");
        }

        Stream sourceStream;
        if (Path.GetExtension(_filePath).Equals(".gz", StringComparison.OrdinalIgnoreCase))
        {
            var fileStream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);
            sourceStream = new GZipStream(fileStream, CompressionMode.Decompress);
        }
        else
        {
            sourceStream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);
        }

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var root = await JsonSerializer.DeserializeAsync<RawExportData>(sourceStream, options, ct);
        if (root?.Submissions == null)
        {
            return new List<Submission>().AsReadOnly();
        }
        var list = new List<Submission>(root.Submissions.Count);
        foreach (var s in root.Submissions)
        {
            list.Add(new Submission(
                s.Challenge,
                s.Language,
                s.Code,
                s.Score,
                s.Contest
            ));
        }
        return list.AsReadOnly();
    }

    // Internal helper classes to map the specific structure of the HackerRank export
    private class RawExportData
    {
        public List<RawSubmission> Submissions { get; set; } = new();
    }

    private class RawSubmission
    {
        public string Challenge { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public double Score { get; set; }
        public string Contest { get; set; } = string.Empty;
    }
}
