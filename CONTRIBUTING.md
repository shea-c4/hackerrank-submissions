# Contributing a submission

Buildable challenges live in `Submissions/` and compile into `Submissions.dll`. Each challenge has its own folder, namespace, and filename, and those three names match. `Result` and `Solution` are public. Filenames do not contain spaces: `Palindrome Index.cs` is `PalindromeIndex.cs`.

```
Submissions/Anagram/Anagram.cs          namespace Anagram
Submissions.Console/Anagram/Anagram.csproj
Submissions.Tests/AnagramTest.cs
Submissions/testdata/Anagram.case0.input.txt
Submissions/testdata/Anagram.case0.expected.txt
```

`Solution` has `public static void Main(string[] args)`. The tests call that method. A separate console project compiles the same file into an executable so you can run the program on its own.

## Add a challenge

1. Create `Submissions/<Name>/<Name>.cs`. Wrap the HackerRank classes in `namespace <Name>;` and mark `class Result` and `class Solution` public.
2. Add a compile item to `Submissions/Submissions.csproj`:

   ```xml
   <Compile Include="<Name>\<Name>.cs" />
   ```

   Leave `EnableDefaultCompileItems` off. The `Submissions/` folder also holds extracted files that are not part of the library.
3. Copy `Submissions.Console/Anagram/Anagram.csproj` to `Submissions.Console/<Name>/<Name>.csproj`. Set `AssemblyName`, `StartupObject`, and the `Compile` include. From that folder the source path is `../../Submissions/<Name>/<Name>.cs`.
4. Add `<Name>.csproj` to `Submissions.sln`.
5. Add `Submissions.Tests/<Name>Test.cs` by copying `AnagramTest.cs` and changing the namespace, the challenge name, and `Solution.Main`.
6. Add fixtures under `Submissions/testdata/`. The names are the filename stem plus a case number. The case number is not part of the namespace:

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
