using System.Text;
using System.Xml.Linq;

namespace SubmissionsExtractorConsole;

public static class ProjectScaffold
{
    public static string TestProjectPath(string testRoot)
    {
        var directoryName = Path.GetFileName(testRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        return Path.Combine(testRoot, directoryName + ".csproj");
    }

    public static string SourceProject(string name, bool includeStartupObject)
    {
        var startup = includeStartupObject
            ? $"    <StartupObject>{name}.Solution</StartupObject>\n"
            : "";

        return
            "<Project Sdk=\"Microsoft.NET.Sdk\">\n" +
            "  <PropertyGroup>\n" +
            "    <OutputType>Exe</OutputType>\n" +
            "    <TargetFramework>net10.0</TargetFramework>\n" +
            "    <ImplicitUsings>disable</ImplicitUsings>\n" +
            "    <Nullable>disable</Nullable>\n" +
            "    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>\n" +
            $"    <AssemblyName>{name}</AssemblyName>\n" +
            startup +
            "  </PropertyGroup>\n" +
            "  <ItemGroup>\n" +
            $"    <Compile Include=\"{name}.cs\" />\n" +
            "  </ItemGroup>\n" +
            "</Project>\n";
    }

    public static string TestSource(string className, string relativeSourcePath)
    {
        var literal = relativeSourcePath.Replace("\"", "\"\"");
        return
            "using System.Runtime.CompilerServices;\n" +
            "using Xunit;\n" +
            "\n" +
            $"public class {className}\n" +
            "{\n" +
            "    [Fact]\n" +
            "    public void Source_file_exists()\n" +
            "    {\n" +
            $"        var source = Path.GetFullPath(Path.Combine(TestProjectDirectory(), @\"{literal}\"));\n" +
            "        Assert.True(File.Exists(source), source);\n" +
            "    }\n" +
            "\n" +
            "    static string TestProjectDirectory([CallerFilePath] string testFile = \"\")\n" +
            "    {\n" +
            "        return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(testFile)!, \"..\"));\n" +
            "    }\n" +
            "}\n";
    }

    /// <summary>
    /// Create the test project if it is missing, then add one Compile item and one
    /// ProjectReference. A second call with the same paths does not insert a duplicate.
    /// Returns true when a Compile item was added.
    /// </summary>
    public static bool UpsertTestProject(string testProjectPath, string compileInclude, string projectReference)
    {
        compileInclude = compileInclude.Replace('/', '\\');
        projectReference = projectReference.Replace('/', '\\');

        var existed = File.Exists(testProjectPath);
        var document = existed ? XDocument.Load(testProjectPath) : NewTestProject();
        var project = document.Root ?? throw new InvalidOperationException($"Test project has no root element: {testProjectPath}");
        var compileAdded = AddInclude(project, "Compile", compileInclude);
        var referenceAdded = AddInclude(project, "ProjectReference", projectReference);

        if (!existed || compileAdded || referenceAdded)
            WriteIfChanged(testProjectPath, document);

        return compileAdded;
    }

    static XDocument NewTestProject()
    {
        return new XDocument(
            new XElement("Project",
                new XAttribute("Sdk", "Microsoft.NET.Sdk"),
                new XElement("PropertyGroup",
                    new XElement("TargetFramework", "net10.0"),
                    new XElement("ImplicitUsings", "enable"),
                    new XElement("Nullable", "enable"),
                    new XElement("IsPackable", "false"),
                    new XElement("EnableDefaultCompileItems", "false"),
                    new XElement("AssemblyName", "Submissions.Tests")),
                new XElement("ItemGroup",
                    Package("Microsoft.NET.Test.Sdk", "17.14.1"),
                    Package("xunit", "2.9.3"),
                    Package("xunit.runner.visualstudio", "3.1.4"))));
    }

    static XElement Package(string name, string version)
    {
        return new XElement("PackageReference",
            new XAttribute("Include", name),
            new XAttribute("Version", version));
    }

    static bool AddInclude(XElement project, string elementName, string include)
    {
        if (HasInclude(project, elementName, include))
            return false;

        var group = project.Elements("ItemGroup")
            .FirstOrDefault(itemGroup => itemGroup.Elements(elementName).Any());
        if (group == null)
        {
            group = new XElement("ItemGroup");
            project.Add(group);
        }

        group.Add(new XElement(elementName, new XAttribute("Include", include)));
        return true;
    }

    static bool HasInclude(XElement project, string elementName, string include)
    {
        var wanted = NormalizeInclude(include);
        return project.Descendants(elementName)
            .Select(element => (string?)element.Attribute("Include"))
            .Any(value => value != null && string.Equals(NormalizeInclude(value), wanted, StringComparison.OrdinalIgnoreCase));
    }

    static string NormalizeInclude(string include)
    {
        return include.Replace('\\', '/').Trim();
    }

    static void WriteIfChanged(string path, XDocument document)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        using var buffer = new MemoryStream();
        using (var writer = new StreamWriter(buffer, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), leaveOpen: true))
        {
            document.Save(writer);
            writer.Flush();
        }

        var text = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetString(buffer.ToArray());
        if (File.Exists(path))
        {
            var current = File.ReadAllText(path);
            if (string.Equals(current, text, StringComparison.Ordinal))
                return;
        }

        var temp = path + ".tmp";
        try
        {
            File.WriteAllText(temp, text);
            File.Move(temp, path, overwrite: true);
        }
        catch
        {
            if (File.Exists(temp))
                File.Delete(temp);
            throw;
        }
    }
}
