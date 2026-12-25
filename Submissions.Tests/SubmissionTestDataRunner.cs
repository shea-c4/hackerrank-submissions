using System.Text.RegularExpressions;
using Xunit;
using Xunit.Sdk;

namespace Submissions.Tests;

public sealed class CaseNumberComparer : IComparer<int>
{
    public static readonly CaseNumberComparer Instance = new();

    public int Compare(int x, int y) => x.CompareTo(y);
}

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class SubmissionRunCollection
{
    public const string Name = "Submission runs";
}

public static class SubmissionTestDataRunner
{
    static readonly Regex InputName = new(
        @"^(?<challenge>.+)\.case(?<number>[0-9]+)\.input\.txt$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    static readonly object Gate = new();

    static readonly Lazy<string> RunDirectory = new(CreateRunDirectory);

    public static IEnumerable<object[]> GetTestCases(string challenge)
    {
        foreach (var number in CaseNumbers(challenge))
            yield return new object[] { number };
    }

    public static void ExecuteTestCase(Action<string[]> main, string challenge, int caseNumber)
    {
        var stem = $"{challenge}.case{caseNumber}";
        var source = Path.Combine(RepoRoot, "Submissions", challenge, challenge + ".cs");
        var writesOutputPath = File.ReadAllText(source).Contains("OUTPUT_PATH", StringComparison.Ordinal);

        string actualPath;
        lock (Gate)
        {
            var runDirectory = RunDirectory.Value;
            var inputPath = Path.Combine(runDirectory, stem + ".input.txt");
            var expectedPath = Path.Combine(runDirectory, stem + ".expected.txt");
            actualPath = Path.Combine(runDirectory, stem + ".actual.txt");

            File.Copy(FixturePath(stem + ".input.txt"), inputPath, overwrite: true);
            File.Copy(FixturePath(stem + ".expected.txt"), expectedPath, overwrite: true);

            var previousIn = Console.In;
            var previousOut = Console.Out;
            var previousOutputPath = Environment.GetEnvironmentVariable("OUTPUT_PATH");
            StreamReader? inputReader = null;
            StreamWriter? outputWriter = null;
            try
            {
                Environment.SetEnvironmentVariable("OUTPUT_PATH", actualPath);
                inputReader = new StreamReader(inputPath);
                Console.SetIn(inputReader);
                if (!writesOutputPath)
                {
                    outputWriter = new StreamWriter(actualPath) { AutoFlush = true };
                    Console.SetOut(outputWriter);
                }

                main(Array.Empty<string>());
            }
            finally
            {
                Console.SetOut(previousOut);
                Console.SetIn(previousIn);
                outputWriter?.Dispose();
                inputReader?.Dispose();
                Environment.SetEnvironmentVariable("OUTPUT_PATH", previousOutputPath);
            }

            if (!File.Exists(actualPath))
                throw new XunitException($"{stem} produced no output at {actualPath}");

            var expectedText = Normalize(File.ReadAllText(expectedPath));
            var actualText = Normalize(File.ReadAllText(actualPath));
            try
            {
                Assert.Equal(expectedText, actualText);
            }
            catch (EqualException ex)
            {
                throw new XunitException($"{ex.Message}{Environment.NewLine}Actual file: {actualPath}");
            }
        }
    }

    static List<int> CaseNumbers(string challenge)
    {
        var numbers = new List<int>();
        foreach (var path in Directory.EnumerateFiles(TestDataDirectory, "*.input.txt"))
        {
            var match = InputName.Match(Path.GetFileName(path));
            if (!match.Success || match.Groups["challenge"].Value != challenge)
                continue;

            numbers.Add(int.Parse(match.Groups["number"].Value));
        }

        numbers.Sort(CaseNumberComparer.Instance);
        return numbers;
    }

    static string CreateRunDirectory()
    {
        var stamp = DateTime.Now;
        for (var attempt = 0; attempt < 1000; attempt++)
        {
            var path = Path.Combine(RepoRoot, "testruns", stamp.ToString("yyyyMMddHHmmss.fff"));
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                return path;
            }

            stamp = stamp.AddMilliseconds(1);
        }

        throw new InvalidOperationException("Could not allocate a testruns directory.");
    }

    static string FixturePath(string fileName)
    {
        var path = Path.Combine(TestDataDirectory, fileName);
        if (!File.Exists(path))
            throw new FileNotFoundException($"Missing fixture {fileName}.", path);

        return path;
    }

    static string Normalize(string text)
    {
        text = text.Replace("\r\n", "\n").Replace('\r', '\n');
        if (text.EndsWith('\n'))
            text = text[..^1];

        return text;
    }

    static string RepoRoot => LazyRoot.Value;

    static string TestDataDirectory => Path.Combine(RepoRoot, "Submissions.Tests", "testdata");

    static readonly Lazy<string> LazyRoot = new(FindRepoRoot);

    static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var testdata = Path.Combine(dir.FullName, "Submissions.Tests", "testdata");
            var project = Path.Combine(dir.FullName, "Submissions.Tests", "Submissions.Tests.csproj");
            if (Directory.Exists(testdata) && File.Exists(project))
                return dir.FullName;

            dir = dir.Parent;
        }

        throw new InvalidOperationException(
            "Could not find the repository root from " + AppContext.BaseDirectory);
    }
}
