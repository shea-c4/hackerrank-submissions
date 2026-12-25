# Contributing a submission

Buildable challenges live in `Submissions/<Name>/` and compile as their own executable. The folder, the namespace, and the filename match. `Result` and `Solution` are public. Filenames do not contain spaces: `Palindrome Index` is `PalindromeIndex`.

```
Submissions/Anagram/Anagram.cs          namespace Anagram
Submissions/Anagram/Anagram.csproj
Submissions.Tests/AnagramTest/AnagramTest.cs
Submissions.Tests/testdata/Anagram.case0.input.txt
Submissions.Tests/testdata/Anagram.case0.expected.txt
```

`Solution` has `public static void Main(string[] args)`. The tests call `Anagram.Solution.Main`. The project beside the source compiles that file. `Submissions/` also holds loose extracted files that are not part of a project.

## Add a challenge

1. Create `Submissions/<Name>/<Name>.cs`. Wrap the HackerRank classes in `namespace <Name>;` and mark `class Result` and `class Solution` public.
2. Add `Submissions/<Name>/<Name>.csproj` beside that source. Copy `Submissions/Anagram/Anagram.csproj` and set the name:

   ```xml
   <OutputType>Exe</OutputType>
   <TargetFramework>net10.0</TargetFramework>
   <ImplicitUsings>disable</ImplicitUsings>
   <Nullable>disable</Nullable>
   <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
   <AssemblyName>Name</AssemblyName>
   <StartupObject>Name.Solution</StartupObject>
   <Compile Include="Name.cs" />
   ```

3. Add `Submissions/<Name>/<Name>.csproj` to `Submissions.sln`.
4. In `Submissions.Tests/Submissions.Tests.csproj`, add a project reference and a compile item. `EnableDefaultCompileItems` is off, so the test file is not picked up on its own.

   ```xml
   <ProjectReference Include="..\Submissions\<Name>\<Name>.csproj" />
   <Compile Include="<Name>Test\<Name>Test.cs" />
   ```

5. Add `Submissions.Tests/<Name>Test/<Name>Test.cs` by copying `AnagramTest/AnagramTest.cs` and changing the challenge name and `Solution.Main`.
6. Add fixtures under `Submissions.Tests/testdata/`. The names are the filename stem plus a case number. The case number is not part of the namespace:

   ```
   <Name>.case0.input.txt
   <Name>.case0.expected.txt
   <Name>.case1.input.txt
   <Name>.case1.expected.txt
   ```

   `case0` is the first case. Further cases increment the number. A gap is allowed. Cases run in numeric order.

## Output

`Main` either writes each answer to the `OUTPUT_PATH` file or writes it with `Console.WriteLine`. The test sets `OUTPUT_PATH` either way. It redirects `Console.Out` onto that file only when the source does not contain the text `OUTPUT_PATH`. A comment that mentions `OUTPUT_PATH` counts as a use.

Each `dotnet test` writes one folder, `testruns/yyyyMMddHHmmss.fff/`, and copies the fixtures it runs into that folder next to `<Name>.caseN.actual.txt`. `bin/`, `obj/`, and `testruns/` are gitignored.

## Build and run

Build and run commands are in [README.md](README.md).
