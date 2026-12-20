# HackerRank submissions

Personal [HackerRank](https://www.hackerrank.com) solutions, extracted from an account data export.

Each file in [`Submissions/`](Submissions/) is one submission. The file name is the challenge name. When more than one submission shares a name, later files get a numeric suffix such as `- 1`.

## Prerequisites

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The library, console executables, and tests target `net10.0`.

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
dotnet build Submissions.Console\Anagram
```

The first command builds the library, the console executables, and the test assembly. The second builds only the Anagram console. `PalindromeIndex` and `RansomNote` use the same command with their own folder name.

Anagram reads standard input and writes answers to `OUTPUT_PATH`. From the repository root in Command Prompt:

```cmd
set OUTPUT_PATH=anagram.out.txt
dotnet run --project Submissions.Console\Anagram < Submissions\testdata\Anagram.case0.input.txt
```

From the repository root in PowerShell:

```powershell
$env:OUTPUT_PATH = "anagram.out.txt"
Get-Content Submissions\testdata\Anagram.case0.input.txt | dotnet run --project Submissions.Console\Anagram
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

`dotnet test` builds the library and the tests, then runs the cases. Each test run writes `testruns/yyyyMMddHHmmss.fff/` with the fixtures it ran and a `.actual.txt` for each case.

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

Extracted with [hackerrank-solutions-extractor](https://github.com/shea-c4/hackerrank-solutions-extractor).

## License

[MIT](LICENSE).
