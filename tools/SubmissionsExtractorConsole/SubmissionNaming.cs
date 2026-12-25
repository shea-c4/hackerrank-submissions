using System.Text.RegularExpressions;

namespace SubmissionsExtractorConsole;

public static class SubmissionNaming
{
    /// <summary>
    /// Keep letters, digits, hyphen, underscore, and spaces, then remove every space.
    /// An empty result becomes Unknown.
    /// </summary>
    public static string Sanitize(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "Unknown";

        var kept = Regex.Replace(name, @"[^a-zA-Z0-9-_ ]", "");
        var compact = kept.Replace(" ", "");
        return compact.Length == 0 ? "Unknown" : compact;
    }

    /// <summary>
    /// Folder, source, project, namespace, and test-class form of a sanitized name.
    /// Hyphens become underscores. A leading digit is prefixed with an underscore.
    /// </summary>
    public static string ToIdentifier(string sanitized)
    {
        if (string.IsNullOrEmpty(sanitized))
            sanitized = "Unknown";

        var identifier = sanitized.Replace("-", "_");
        if (char.IsDigit(identifier[0]))
            identifier = "_" + identifier;
        return identifier;
    }

    public static bool IsValidIdentifier(string name)
    {
        return !string.IsNullOrWhiteSpace(name)
            && Regex.IsMatch(name, @"^[A-Za-z_][A-Za-z0-9_]*$");
    }

    /// <summary>
    /// Newline-normalized text. For C#, also drop a namespace wrapper and the public
    /// modifiers this tool adds, so a re-read of a file this tool wrote matches the
    /// export it came from.
    /// </summary>
    public static string NormalizeForCompare(string text, bool csharp)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        var normalized = text.Replace("\r\n", "\n").Replace("\r", "\n").TrimEnd();
        if (!csharp)
            return normalized;

        normalized = StripNamespace(normalized).TrimEnd();
        normalized = StripAddedPublic(normalized);
        return normalized.TrimEnd();
    }

    public static bool AreIdentical(string current, string existing, bool csharp)
    {
        return string.Equals(
            NormalizeForCompare(current, csharp),
            NormalizeForCompare(existing, csharp),
            StringComparison.Ordinal);
    }

    /// <summary>
    /// Make Result, Solution, and the entry-point Main public without doubling public,
    /// and give a parameterless Main the string[] args parameter ExecuteTestCase calls.
    /// A file with no using System gets one, because the console project leaves implicit usings off.
    /// </summary>
    public static string PrepareBody(string code)
    {
        var prepared = EnsurePublicClass(code, "Result");
        prepared = EnsurePublicClass(prepared, "Solution");
        prepared = EnsureMain(prepared);
        return EnsureSystemUsing(prepared);
    }

    static string EnsureSystemUsing(string code)
    {
        if (Regex.IsMatch(code, @"(?m)^\s*using\s+System\s*;"))
            return code;

        return "using System;\n" + code;
    }

    public static string WrapNamespace(string body, string folderName)
    {
        if (Regex.IsMatch(body, @"\bnamespace\s+[\w.]+\s*[{;]"))
            return body;

        return $"namespace {folderName}\n{{\n{body}\n}}";
    }

    public static bool ContainsSolutionClass(string code)
    {
        return Regex.IsMatch(code, @"\bclass\s+Solution\b");
    }

    static string EnsurePublicClass(string code, string className)
    {
        return Regex.Replace(
            code,
            $@"(?<prefix>^|[^\w])(?<mods>(?:(?:public|private|protected|internal|static|sealed|abstract|partial|new)\s+)*)class\s+{className}\b",
            match =>
            {
                var mods = match.Groups["mods"].Value;
                if (Regex.IsMatch(mods, @"\bpublic\b"))
                    return match.Value;

                return match.Groups["prefix"].Value + "public " + mods + "class " + className;
            },
            RegexOptions.Multiline);
    }

    static string EnsureMain(string code)
    {
        return Regex.Replace(
            code,
            @"(?<mods>(?:(?:public|private|protected|internal|static|sealed|abstract|async|unsafe|new)\s+)*)void\s+Main\s*\((?<params>[^)]*)\)",
            match =>
            {
                var mods = match.Groups["mods"].Value;
                if (!Regex.IsMatch(mods, @"\bpublic\b"))
                    mods = "public " + mods;

                var parameters = match.Groups["params"].Value;
                if (string.IsNullOrWhiteSpace(parameters))
                    parameters = "string[] args";

                return $"{mods}void Main({parameters})";
            });
    }

    static string StripNamespace(string text)
    {
        text = Regex.Replace(text, @"(?m)^[ \t]*namespace\s+[\w.]+\s*;[ \t]*\n?", "");

        var block = Regex.Match(text, @"(?m)^[ \t]*namespace\s+[\w.]+\s*\{[ \t]*\n?");
        if (!block.Success)
            block = Regex.Match(text, @"\bnamespace\s+[\w.]+\s*\{");
        if (!block.Success)
            return text;

        text = text.Remove(block.Index, block.Length);
        var close = text.LastIndexOf('}');
        if (close >= 0)
            text = text.Remove(close, 1);
        return text;
    }

    static string StripAddedPublic(string text)
    {
        text = Regex.Replace(text, @"\bpublic\s+(?=class\s+Result\b)", "");
        text = Regex.Replace(text, @"\bpublic\s+(?=class\s+Solution\b)", "");
        text = Regex.Replace(text, @"\bpublic\s+(?=static\s+void\s+Main\b)", "");
        return text;
    }
}
