using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SubmissionsExtractorConsole;

/// <summary>
/// Writes one submission. C# attempts become a console project and a skeleton test.
/// A repeated body is left untouched. --whatif prints the actions and creates nothing.
/// </summary>
public class SubmissionWriter
{
    readonly string _root;
    readonly string _testRoot;
    readonly string? _solutionPath;
    readonly bool _isRepo;
    readonly bool _whatIf;
    readonly Dictionary<string, string> _planned = new(StringComparer.OrdinalIgnoreCase);

    public SubmissionWriter(string submissionsPath, string testRoot, string? solutionPath, bool isRepo, bool whatIf)
    {
        _root = submissionsPath;
        _testRoot = testRoot;
        _solutionPath = solutionPath;
        _isRepo = isRepo;
        _whatIf = whatIf;
    }

    public string Write(Submission submission)
    {
        if (string.IsNullOrWhiteSpace(submission.Language) || LanguageMap.GetExtension(submission.Language) == null)
            return $"UNKNOWN LANGUAGE: {submission.Language}";

        var extension = LanguageMap.GetExtension(submission.Language)!;
        var csharp = submission.Language.Equals("csharp", StringComparison.OrdinalIgnoreCase);
        var sanitized = SubmissionNaming.Sanitize(submission.Name);
        var identifier = SubmissionNaming.ToIdentifier(sanitized);
        var code = submission.Code ?? "";

        if (csharp)
            return WriteCSharp(submission.Name, code, sanitized, identifier);

        return WriteLoose(submission.Name, code, sanitized, extension);
    }

    string WriteCSharp(string challenge, string code, string sanitized, string identifier)
    {
        var body = SubmissionNaming.PrepareBody(code);
        foreach (var candidate in CSharpCandidates(identifier, sanitized))
        {
            if (SubmissionNaming.AreIdentical(body, candidate.Content, csharp: true))
                return $"SKIP (identical): {candidate.Path}";
        }

        var unsuffixedTaken = FolderSourceExists(identifier) || LooseStemExists(sanitized, ".cs") || LooseStemExists(identifier, ".cs");
        string folder;
        string status;
        if (!unsuffixedTaken)
        {
            folder = identifier;
            status = "SUCCESS";
        }
        else
        {
            var next = HighestSuffix(identifier, sanitized) + 1;
            folder = identifier + "_" + next.ToString(CultureInfo.InvariantCulture);
            status = "SUFFIXED";
        }

        var written = SubmissionNaming.WrapNamespace(body, folder);
        var sourcePath = Path.Combine(_root, folder, folder + ".cs");
        var projectPath = Path.Combine(_root, folder, folder + ".csproj");
        var testDirectory = Path.Combine(_testRoot, folder + "Test");
        var testPath = Path.Combine(testDirectory, folder + "Test.cs");
        var lines = new List<string>
        {
            Line(status, "FOLDER", challenge, sourcePath),
            Extra("PROJECT", projectPath),
            Extra("TEST", testPath),
        };
        if (_isRepo && _solutionPath != null)
            lines.Add(Extra("SOLUTION", $"{_solutionPath} add {projectPath}"));

        _planned[sourcePath] = written;
        if (_whatIf)
            return string.Join(Environment.NewLine, lines);

        AtomicCreate(sourcePath, written);
        AtomicCreate(projectPath, ProjectScaffold.SourceProject(folder, SubmissionNaming.ContainsSolutionClass(written)));

        if (!File.Exists(testPath))
        {
            var relativeSource = Path.GetRelativePath(_testRoot, sourcePath);
            AtomicCreate(testPath, ProjectScaffold.TestSource(folder + "Test", relativeSource));
        }

        var compileInclude = folder + "Test\\" + folder + "Test.cs";
        var reference = Path.GetRelativePath(_testRoot, projectPath);
        ProjectScaffold.UpsertTestProject(ProjectScaffold.TestProjectPath(_testRoot), compileInclude, reference);
        AddToSolution(projectPath);
        return string.Join(Environment.NewLine, lines);
    }

    string WriteLoose(string challenge, string code, string sanitized, string extension)
    {
        foreach (var candidate in LooseCandidates(sanitized, extension))
        {
            if (SubmissionNaming.AreIdentical(code, candidate.Content, csharp: false))
                return $"SKIP (identical): {candidate.Path}";
        }

        string path;
        string status;
        var unsuffixed = Path.Combine(_root, sanitized + extension);
        if (!PlannedOrExists(unsuffixed) && !LooseStemExists(sanitized, extension))
        {
            path = unsuffixed;
            status = "SUCCESS";
        }
        else
        {
            var next = HighestLooseSuffix(sanitized, extension) + 1;
            path = Path.Combine(_root, $"{sanitized}- {next.ToString(CultureInfo.InvariantCulture)}{extension}");
            status = "SUFFIXED";
        }

        var line = Line(status, "LOOSE", challenge, path);
        _planned[path] = code;
        if (_whatIf)
            return line;

        AtomicCreate(path, code);
        return line;
    }

    string Line(string status, string kind, string challenge, string path)
    {
        var prefix = _whatIf ? "WHATIF " : "";
        return $"{prefix}{status} {kind}: {challenge} {path}";
    }

    string Extra(string kind, string path)
    {
        var prefix = _whatIf ? "WHATIF " : "";
        return $"{prefix}{kind}: {path}";
    }

    void AddToSolution(string projectPath)
    {
        if (!_isRepo || _whatIf || string.IsNullOrEmpty(_solutionPath) || !File.Exists(_solutionPath))
            return;

        var relative = Path.GetRelativePath(Path.GetDirectoryName(_solutionPath)!, projectPath);
        var solutionText = File.ReadAllText(_solutionPath).Replace('/', '\\');
        if (solutionText.Contains(relative, StringComparison.OrdinalIgnoreCase))
            return;

        var start = new ProcessStartInfo
        {
            FileName = "dotnet",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        start.ArgumentList.Add("sln");
        start.ArgumentList.Add(_solutionPath);
        start.ArgumentList.Add("add");
        start.ArgumentList.Add(projectPath);

        using var process = Process.Start(start) ?? throw new InvalidOperationException("Failed to start dotnet.");
        var stdoutTask = process.StandardOutput.ReadToEndAsync();
        var stderrTask = process.StandardError.ReadToEndAsync();
        process.WaitForExit();
        var stdout = stdoutTask.GetAwaiter().GetResult();
        var stderr = stderrTask.GetAwaiter().GetResult();
        if (process.ExitCode != 0)
            throw new InvalidOperationException($"dotnet sln add failed ({process.ExitCode}): {stderr} {stdout}");
    }

    IEnumerable<(string Path, string Content)> CSharpCandidates(string identifier, string sanitized)
    {
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var path in DiskCSharpCandidates(identifier, sanitized))
            paths.Add(path);
        foreach (var path in _planned.Keys)
        {
            if (IsCSharpCandidate(path, identifier, sanitized))
                paths.Add(path);
        }

        foreach (var path in paths)
            yield return (path, ReadPlannedOrDisk(path));
    }

    IEnumerable<string> DiskCSharpCandidates(string identifier, string sanitized)
    {
        if (!Directory.Exists(_root))
            yield break;

        foreach (var file in Directory.EnumerateFiles(_root))
        {
            if (IsTemp(file))
                continue;
            if (IsCSharpLoose(file, identifier, sanitized))
                yield return file;
        }

        foreach (var directory in Directory.EnumerateDirectories(_root))
        {
            var name = Path.GetFileName(directory);
            if (IsSkippedDirectory(name) || !IsAttemptFolder(name, identifier))
                continue;

            var source = Path.Combine(directory, name + ".cs");
            if (File.Exists(source))
                yield return source;
        }
    }

    IEnumerable<(string Path, string Content)> LooseCandidates(string sanitized, string extension)
    {
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (Directory.Exists(_root))
        {
            foreach (var file in Directory.EnumerateFiles(_root))
            {
                if (IsTemp(file))
                    continue;
                if (IsLooseMatch(file, sanitized, extension))
                    paths.Add(file);
            }
        }

        foreach (var path in _planned.Keys)
        {
            if (IsLooseMatch(path, sanitized, extension))
                paths.Add(path);
        }

        foreach (var path in paths)
            yield return (path, ReadPlannedOrDisk(path));
    }

    bool IsCSharpCandidate(string path, string identifier, string sanitized)
    {
        if (IsTemp(path) || !IsDirectOrAttempt(path, identifier))
            return false;

        var parent = Path.GetFileName(Path.GetDirectoryName(path));
        if (parent != null && IsAttemptFolder(parent, identifier) && Path.GetFileName(path).Equals(parent + ".cs", StringComparison.OrdinalIgnoreCase))
            return true;

        return IsCSharpLoose(path, identifier, sanitized);
    }

    bool IsDirectOrAttempt(string path, string identifier)
    {
        var parent = Path.GetDirectoryName(path);
        if (parent == null)
            return false;

        if (string.Equals(Path.GetFullPath(parent), Path.GetFullPath(_root), StringComparison.OrdinalIgnoreCase))
            return true;

        var folder = Path.GetFileName(parent);
        var grandparent = Path.GetDirectoryName(parent);
        return grandparent != null
            && string.Equals(Path.GetFullPath(grandparent), Path.GetFullPath(_root), StringComparison.OrdinalIgnoreCase)
            && IsAttemptFolder(folder, identifier);
    }

    bool IsCSharpLoose(string path, string identifier, string sanitized)
    {
        if (!IsDirectChild(path) || !Path.GetExtension(path).Equals(".cs", StringComparison.OrdinalIgnoreCase))
            return false;

        return StemMatches(CompactStem(path), sanitized, identifier);
    }

    static bool StemMatches(string compact, string sanitized, string identifier)
    {
        if (compact.Equals(sanitized, StringComparison.OrdinalIgnoreCase)
            || compact.Equals(identifier, StringComparison.OrdinalIgnoreCase))
            return true;

        return DashSuffix(compact, sanitized) != null || DashSuffix(compact, identifier) != null;
    }

    bool IsLooseMatch(string path, string sanitized, string extension)
    {
        if (!IsDirectChild(path) || !Path.GetExtension(path).Equals(extension, StringComparison.OrdinalIgnoreCase))
            return false;

        var compact = CompactStem(path);
        return compact.Equals(sanitized, StringComparison.OrdinalIgnoreCase) || DashSuffix(compact, sanitized) != null;
    }

    bool FolderSourceExists(string folder)
    {
        return PlannedOrExists(Path.Combine(_root, folder, folder + ".cs"));
    }

    bool LooseStemExists(string stem, string extension)
    {
        var exact = Path.Combine(_root, stem + extension);
        if (PlannedOrExists(exact))
            return true;

        if (Directory.Exists(_root))
        {
            foreach (var file in Directory.EnumerateFiles(_root))
            {
                if (IsTemp(file))
                    continue;
                if (IsDirectChild(file)
                    && Path.GetExtension(file).Equals(extension, StringComparison.OrdinalIgnoreCase)
                    && CompactStem(file).Equals(stem, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
        }

        foreach (var path in _planned.Keys)
        {
            if (IsDirectChild(path)
                && Path.GetExtension(path).Equals(extension, StringComparison.OrdinalIgnoreCase)
                && CompactStem(path).Equals(stem, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    int HighestSuffix(string identifier, string sanitized)
    {
        var max = 0;
        if (Directory.Exists(_root))
        {
            foreach (var directory in Directory.EnumerateDirectories(_root))
            {
                var name = Path.GetFileName(directory);
                if (IsSkippedDirectory(name))
                    continue;
                Consider(ref max, FolderSuffix(name, identifier));
            }

            foreach (var file in Directory.EnumerateFiles(_root))
            {
                if (IsTemp(file))
                    continue;
                Consider(ref max, DashSuffix(CompactStem(file), sanitized));
                Consider(ref max, DashSuffix(CompactStem(file), identifier));
            }
        }

        foreach (var path in _planned.Keys)
        {
            var folder = Path.GetFileName(Path.GetDirectoryName(path));
            if (folder != null)
                Consider(ref max, FolderSuffix(folder, identifier));
            Consider(ref max, DashSuffix(CompactStem(path), sanitized));
            Consider(ref max, DashSuffix(CompactStem(path), identifier));
        }

        return max;
    }

    int HighestLooseSuffix(string sanitized, string extension)
    {
        var max = 0;
        if (Directory.Exists(_root))
        {
            foreach (var file in Directory.EnumerateFiles(_root))
            {
                if (IsTemp(file) || !Path.GetExtension(file).Equals(extension, StringComparison.OrdinalIgnoreCase))
                    continue;
                Consider(ref max, DashSuffix(CompactStem(file), sanitized));
            }
        }

        foreach (var path in _planned.Keys)
        {
            if (!Path.GetExtension(path).Equals(extension, StringComparison.OrdinalIgnoreCase))
                continue;
            Consider(ref max, DashSuffix(CompactStem(path), sanitized));
        }

        return max;
    }

    static void Consider(ref int max, int? value)
    {
        if (value != null && value.Value > max)
            max = value.Value;
    }

    static bool IsAttemptFolder(string name, string identifier)
    {
        return name.Equals(identifier, StringComparison.OrdinalIgnoreCase) || FolderSuffix(name, identifier) != null;
    }

    static int? FolderSuffix(string name, string identifier)
    {
        var match = Regex.Match(name, "^" + Regex.Escape(identifier) + @"_(\d+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        if (!match.Success)
            return null;
        return int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
    }

    static int? DashSuffix(string compactStem, string key)
    {
        var match = Regex.Match(compactStem, "^" + Regex.Escape(key) + @"-(\d+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        if (!match.Success)
            return null;
        return int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
    }

    bool PlannedOrExists(string path)
    {
        return _planned.ContainsKey(path) || File.Exists(path);
    }

    bool IsDirectChild(string path)
    {
        var parent = Path.GetDirectoryName(path);
        return parent != null
            && string.Equals(Path.GetFullPath(parent).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                Path.GetFullPath(_root).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                StringComparison.OrdinalIgnoreCase);
    }

    string ReadPlannedOrDisk(string path)
    {
        if (_planned.TryGetValue(path, out var planned))
            return planned;
        return File.ReadAllText(path);
    }

    static bool IsTemp(string path)
    {
        return path.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase);
    }

    static bool IsSkippedDirectory(string name)
    {
        return name.Equals("bin", StringComparison.OrdinalIgnoreCase)
            || name.Equals("obj", StringComparison.OrdinalIgnoreCase)
            || name.Equals("testdata", StringComparison.OrdinalIgnoreCase);
    }

    static string CompactStem(string path)
    {
        return Path.GetFileNameWithoutExtension(path).Replace(" ", "");
    }

    static void AtomicCreate(string path, string content)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        if (File.Exists(path))
            throw new IOException($"Refusing to overwrite {path}");

        var temp = path + ".tmp";
        try
        {
            File.WriteAllText(temp, content);
            if (File.Exists(path))
            {
                File.Delete(temp);
                throw new IOException($"Refusing to overwrite {path}");
            }

            File.Move(temp, path);
        }
        catch
        {
            if (File.Exists(temp))
                File.Delete(temp);
            throw;
        }
    }
}
