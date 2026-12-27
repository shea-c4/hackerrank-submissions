using System.CommandLine;
using System.Text.Json;

namespace SubmissionsExtractorConsole;

class Program
{
    static async Task<int> Main(string[] args)
    {
        var exportArgument = new Argument<string>("export")
        {
            Description = "Path to the HackerRank export file (JSON or gzipped JSON).",
            Arity = ArgumentArity.ExactlyOne
        };

        var allOption = new Option<bool>("--all")
        {
            Description = "Include submissions with a score below 1.0."
        };

        var whatIfOption = new Option<bool>("--whatif")
        {
            Description = "Show what would be written without creating files."
        };

        var submissionsDirOption = new Option<string>("--submissions-dir")
        {
            Description = "Override the default Submissions directory."
        };

        var rootCommand = new RootCommand("Extracts HackerRank submissions into a local repository structure.");
        rootCommand.Add(exportArgument);
        rootCommand.Add(allOption);
        rootCommand.Add(whatIfOption);
        rootCommand.Add(submissionsDirOption);

        rootCommand.SetAction((parseResult, cancellationToken) =>
        {
            return RunAsync(
                parseResult.GetRequiredValue(exportArgument),
                parseResult.GetValue(allOption),
                parseResult.GetValue(whatIfOption),
                parseResult.GetValue(submissionsDirOption),
                cancellationToken);
        });

        return await rootCommand.Parse(args).InvokeAsync();
    }

    static async Task<int> RunAsync(
        string export,
        bool all,
        bool whatIf,
        string? submissionsDir,
        CancellationToken cancellationToken)
    {
        var repoRoot = FindRepoRoot(Environment.CurrentDirectory);
        var defaultSubmissions = repoRoot == null
            ? Path.GetFullPath("Submissions")
            : Path.GetFullPath(Path.Combine(repoRoot, "Submissions"));
        var submissionsPath = string.IsNullOrWhiteSpace(submissionsDir)
            ? TrimTrailingSeparator(defaultSubmissions)
            : TrimTrailingSeparator(Path.GetFullPath(submissionsDir));
        var testRoot = submissionsPath + ".Tests";
        var repoSubmissions = repoRoot == null
            ? null
            : TrimTrailingSeparator(Path.GetFullPath(Path.Combine(repoRoot, "Submissions")));
        var solutionPath = repoRoot == null ? null : Path.Combine(repoRoot, "Submissions.sln");
        var isRepo = repoSubmissions != null
            && string.Equals(submissionsPath, repoSubmissions, StringComparison.OrdinalIgnoreCase);

        IReadOnlyList<Submission> submissions;
        try
        {
            var source = new ExportSubmissionSource(export);
            submissions = await source.GetSubmissionsAsync(cancellationToken);
            Console.WriteLine($"Processing {submissions.Count} submissions from {source.DisplayName}");
        }
        catch (Exception ex) when (ex is FileNotFoundException or IOException or JsonException or InvalidDataException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine(ex.Message);
            return 1;
        }

        Console.WriteLine(new string('-', 40));
        var writer = new SubmissionWriter(submissionsPath, testRoot, solutionPath, isRepo, whatIf);

        int processed = 0, excluded = 0, unknown = 0;
        int addedFolder = 0, addedLoose = 0, projects = 0, tests = 0, skipped = 0, suffixed = 0;

        foreach (var submission in submissions)
        {
            if (!all && submission.Score < 1.0)
            {
                excluded++;
                continue;
            }

            processed++;
            var result = writer.Write(submission);
            foreach (var raw in result.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
            {
                Console.WriteLine(raw);
                Count(raw, ref unknown, ref addedFolder, ref addedLoose, ref projects, ref tests, ref skipped, ref suffixed);
            }
        }

        Console.WriteLine(new string('-', 40));
        Console.WriteLine("Summary:");
        Console.WriteLine($"  Processed: {processed}");
        Console.WriteLine($"  Excluded score: {excluded}");
        Console.WriteLine($"  Unknown language: {unknown}");
        Console.WriteLine($"  Added folders: {addedFolder}");
        Console.WriteLine($"  Added loose: {addedLoose}");
        Console.WriteLine($"  Projects added: {projects}");
        Console.WriteLine($"  Tests added: {tests}");
        Console.WriteLine($"  Skipped identical: {skipped}");
        Console.WriteLine($"  Suffixed attempts kept: {suffixed}");
        return 0;
    }

    static void Count(
        string line,
        ref int unknown,
        ref int addedFolder,
        ref int addedLoose,
        ref int projects,
        ref int tests,
        ref int skipped,
        ref int suffixed)
    {
        if (line.StartsWith("WHATIF ", StringComparison.Ordinal))
            return;
        if (line.StartsWith("SKIP ", StringComparison.Ordinal))
            skipped++;
        else if (line.StartsWith("UNKNOWN ", StringComparison.Ordinal))
            unknown++;
        else if (line.StartsWith("SUFFIXED ", StringComparison.Ordinal))
            suffixed++;
        else if (line.StartsWith("SUCCESS FOLDER:", StringComparison.Ordinal))
            addedFolder++;
        else if (line.StartsWith("SUCCESS LOOSE:", StringComparison.Ordinal))
            addedLoose++;
        else if (line.StartsWith("PROJECT:", StringComparison.Ordinal))
            projects++;
        else if (line.StartsWith("TEST:", StringComparison.Ordinal))
            tests++;
    }

    static string? FindRepoRoot(string start)
    {
        var dir = new DirectoryInfo(start);
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Submissions.sln")))
                return dir.FullName;
            dir = dir.Parent;
        }

        return null;
    }

    static string TrimTrailingSeparator(string path)
    {
        return path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    }
}

