# HackerRank submissions

## Table of Contents

- [C# SubmissionsExtractorConsole](tools/SubmissionsExtractorConsole/README.md)
- [Prerequisites](#prerequisites)
- [Build and Run](#build-and-run)
- [Build and Run Tests](#build-and-run-tests)
- [Contents](#contents)
- [Source](#source)
- [License](#license)

## About

This project contains my [HackerRank](https://www.hackerrank.com) solutions. Initially these were extracted with [hackerrank-solutions-extractor](https://github.com/shea-c4/hackerrank-solutions-extractor) from an account data export. This tool has been ported to C# as [SubmissionsExtractorConsole](tools/SubmissionsExtractorConsole/README.md) in the tools directory.

Most files in [`Submissions/`](Submissions/) are one loose submission. The file name is the challenge name. Multiple submissions for the same challenge question share the name with a numeric suffix such as `- 1`. This is how [hackerrank-solutions-extractor](https://github.com/shea-c4/hackerrank-solutions-extractor) stored submissions.

[SubmissionsExtractorConsole](tools/SubmissionsExtractorConsole/README.md) replaces spaces in a submission filename with underscores _ then creates a buildable C# submission in a folder, `Submissions/<Name>/`, with `<Name>.cs` and an executable console project `<Name>.csproj`. It also creates an xUnit test out of the submission in `Submissions.Tests/<Name>/<Name>.cs`.

## Prerequisites

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The console projects and tests target `net10.0`.

From any directory, in Command Prompt or PowerShell:

```
dotnet --version
```

The reported version should start with `10.`.

## Build and Run

Test commands are in [Build and Run Tests](#build-and-run-tests).

From the repository root, in Command Prompt or PowerShell:

```
dotnet build Submissions.sln
dotnet build Submissions\Anagram
```

The first command builds every console project in the solution and the test assembly. The second builds only the Anagram console. `PalindromeIndex` and `RansomNote` use the same command with their own folder name.

Anagram reads standard input and writes answers to `OUTPUT_PATH`. From the repository root in Command Prompt:

```cmd
set OUTPUT_PATH=anagram.out.txt
dotnet run --project Submissions\Anagram < Submissions.Tests\testdata\Anagram.case0.input.txt
```

From the repository root in PowerShell:

```powershell
$env:OUTPUT_PATH = "anagram.out.txt"
Get-Content Submissions.Tests\testdata\Anagram.case0.input.txt | dotnet run --project Submissions\Anagram
```

`PalindromeIndex` uses `OUTPUT_PATH` the same way. `RansomNote` writes `Yes` or `No` to the console. See the Main method of a submission to determine whether or not that submission requires specifying an OUTPUT_PATH environment variable.

## Build and Run Tests

From the repository root, in Command Prompt or PowerShell:

```
dotnet test Submissions.sln
dotnet test Submissions.sln --filter Anagram
dotnet test Submissions.sln --filter "FullyQualifiedName~Anagram|FullyQualifiedName~RansomNote"
```

The first command runs every case. The second runs the Anagram cases. The third runs the Anagram and Ransom Note cases. `PalindromeIndex` works in the same filters.

Input and expected files live in `Submissions.Tests/testdata`. .NET has no required folder name for these pairs. `testdata` is the usual name. Each case is two files, `<Challenge>.caseN.input.txt` and `<Challenge>.caseN.expected.txt`. `SubmissionTestDataRunner.GetTestCases` picks up every pair, and `ExecuteTestCase` runs that challenge's `Solution.Main` against one pair.

`dotnet test` builds the referenced console projects and the tests, then runs the cases. Each test run writes `testruns/yyyyMMddHHmmss.fff/` with the fixtures it ran and a `.actual.txt` for each case.

## Contents

| Language | Files |
| --- | ---: |
| C# | 125 |
| JavaScript | 26 |
| Java | 3 |
| Text | 7 |
| **Total** | **161** |

Text files are answers from multiple-choice questions.

## Source

Loose files were extracted with [hackerrank-solutions-extractor](https://github.com/shea-c4/hackerrank-solutions-extractor). New C# attempts are extracted with [SubmissionsExtractorConsole](tools/SubmissionsExtractorConsole/README.md).

## License

[MIT](LICENSE).
