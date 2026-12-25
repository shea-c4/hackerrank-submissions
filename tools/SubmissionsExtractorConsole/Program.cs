using System.Text.Json;

namespace SubmissionsExtractorConsole;

class Program
{
    static async Task<int> Main(string[] args)
    {
        if (!TryParse(args, out var sourcePath, out var includeAll, out var whatIf, out var submissionsArg))
        {
            PrintUsage();
            return 1;
        }

        var repoRoot = FindRepoRoot(Environment.CurrentDirectory);
        var defaultSubmissions = repoRoot == null
            ? Path.GetFullPath("Submissions")
            : Path.GetFullPath(Path.Combine(repoRoot, "Submissions"));
        var submissionsPath = string.IsNullOrWhiteSpace(submissionsArg)
            ? TrimTrailingSeparator(defaultSubmissions)
            : TrimTrailingSeparator(Path.GetFullPath(submissionsArg));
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
            var source = new ExportSubmissionSource(sourcePath!);
            submissions = await source.GetSubmissionsAsync();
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
            if (!includeAll && submission.Score < 1.0)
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

    static bool TryParse(string[] args, out string? sourcePath, out bool includeAll, out bool whatIf, out string? submissionsArg)
    {
        sourcePath = null;
        includeAll = false;
        whatIf = false;
        submissionsArg = null;

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            if (arg == "--all")
            {
                includeAll = true;
            }
            else if (arg == "--whatif")
            {
                whatIf = true;
            }
            else if (arg == "--submissions-dir")
            {
                if (i + 1 >= args.Length)
                    return false;
                submissionsArg = args[++i];
            }
            else if (arg.StartsWith("-", StringComparison.Ordinal))
            {
                return false;
            }
            else if (sourcePath == null)
            {
                sourcePath = arg;
            }
            else
            {
                return false;
            }
        }

        return sourcePath != null;
    }

    static void PrintUsage()
    {
        Console.WriteLine("Usage: SubmissionsExtractorConsole <export.json|export.json.gz> [--all] [--whatif] [--submissions-dir <dir>]");
        Console.WriteLine("The export path is the first argument that does not start with '-'.");
        Console.WriteLine("Pass application flags after -- when using dotnet run.");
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
