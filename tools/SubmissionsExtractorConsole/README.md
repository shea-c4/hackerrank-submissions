# SubmissionsExtractorConsole

Reads a HackerRank submissions export (`.json` or `.json.gz`) and writes each kept attempt under a submissions directory.

From this directory the default submissions folder is the repo `Submissions` directory. The tool walks up from the working directory until it finds `Submissions.sln`. A score below `1.0` is excluded. A score of `1.0` or above is kept. `--all` keeps every score. An unknown language is counted and not written.

A kept C# attempt becomes `<Name>\<Name>.cs` and an executable `<Name>.csproj`. The challenge name keeps letters, digits, hyphen, underscore, and spaces. Every other character is removed, then the spaces are removed. An empty result becomes `Unknown`. Hyphens become underscores, and a name that starts with a digit is prefixed with `_`. `Mini-Max Sum` becomes `Mini_MaxSum`. A different body of the same challenge becomes `<Name>_1`, then `<Name>_2`. The same body again is skipped. The matching file-exists test is added under the sibling `<submissions-dir>.Tests` project. The project file is `<directory>.Tests\<directory>.Tests.csproj`, and its assembly name stays `Submissions.Tests`. When the destination is the repo `Submissions` folder, the new project is added to `Submissions.sln`.

A non-C# attempt stays a loose file in the submissions directory. It uses the same character cleanup and space removal, and it keeps hyphens. A different body of the same challenge becomes `<Name>- <N>`, with a space before the number.

## Run

```powershell
dotnet run -- ..\sample-hackerrank-submissions-export.json
```

`dotnet run` sends everything after `--` to the program. Flags can go in any order. The export path is the first argument that does not start with `-`.

Preview the writes and change nothing:

```powershell
dotnet run -- ..\sample-hackerrank-submissions-export.json --whatif
```

Write to another directory. The test project is the sibling `<dir>.Tests\<dirName>.Tests.csproj`. This does not edit `Submissions.sln`.

```powershell
dotnet run -- ..\sample-hackerrank-submissions-export.json --submissions-dir C:\temp\SubmissionsTest
```

Keep rows whose score is below `1.0`:

```powershell
dotnet run -- ..\sample-hackerrank-submissions-export.json --all --submissions-dir C:\temp\SubmissionsTest
```

After `dotnet build`, the executable is `bin\Debug\net10.0\SubmissionsExtractorConsole.exe`. It takes the same arguments, and it does not need a `--` separator:

```powershell
.\bin\Debug\net10.0\SubmissionsExtractorConsole.exe ..\sample-hackerrank-submissions-export.json --whatif
```

A run with no `--submissions-dir` writes into the repo `Submissions` folder and updates `Submissions.sln` and `Submissions.Tests`. `--whatif` prints those actions and does not perform them.

## Test

From the repo root:

```powershell
.\tools\Test-SubmissionsExtractorConsole.ps1
.\tools\Test-SubmissionsExtractorConsole.ps1 -TempDir C:\temp\SubmissionsTest
```

The script runs `--whatif` for the default directory and for `-TempDir`, extracts the sample into `-TempDir`, then runs `--all` with and without `--whatif` into `<TempDir>All`. `--all` keeps Sample Challenge B. Neither `-TempDir` run edits `Submissions.sln`. The script then extracts the sample into the repo `Submissions` folder with no `--whatif` and no `--all`. That last step leaves `SampleChallengeA`, `SampleChallengeA_1`, and `SampleChallengeC` in the repo. It then builds every `Submissions\<name>\<name>.csproj` and `Submissions.sln`. Revert the sample files with git when you are done looking at them.
