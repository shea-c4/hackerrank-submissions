<#
.SYNOPSIS
    Tests SubmissionsExtractorConsole against the sample export.

.DESCRIPTION
    Builds the extractor, then checks these runs:

    - --whatif with the default submissions directory (the repo Submissions folder).
      This run must not create files or edit Submissions.sln.
    - --whatif with -TempDir. The directory must stay absent, and the solution is not touched.
    - A real extract into -TempDir. Builds and runs each sample console project, then runs
      dotnet test on the sibling test project. Sample Challenge B stays excluded.
    - --all --whatif into <TempDir>All. Sample Challenge B is planned, the directory stays
      absent, and Excluded score is 0.
    - --all into <TempDir>All. SampleChallengeB is written with A, A_1, and C. The solution
      is not touched. Builds and runs the consoles, including B, then runs dotnet test.
    - A real extract with no --submissions-dir. This writes SampleChallengeA,
      SampleChallengeA_1, and SampleChallengeC under the repo Submissions folder,
      adds them to Submissions.sln, and references them from Submissions.Tests.
      SampleChallengeB is not written. The script leaves that output in place.
      Revert it with git after you have checked the script in.

    Finally it builds every Submissions\<name>\<name>.csproj and Submissions.sln.
    The repo console projects read stdin, so this script builds them and does not run them.
    The sample consoles print one line and exit, so those are run.

.PARAMETER TempDir
    Submissions directory for the --submissions-dir runs that keep only a score of 1.0.
    The test project is created beside it as <dir>.Tests.
    --all uses this path with All appended, for example C:\temp\SubmissionsTestAll.
    Defaults to C:\temp\SubmissionsTest. The script deletes these directories and their
    sibling test directories before the whatif checks, then leaves the new extracts in place.

.PARAMETER ExportPath
    HackerRank export passed to the extractor.
    Defaults to sample-hackerrank-submissions-export.json beside this script.
    A relative path is resolved from the caller's working directory.

.EXAMPLE
    .\tools\Test-SubmissionsExtractorConsole.ps1

    Run every check. The working directory stays put. -TempDir is C:\temp\SubmissionsTest.
    --all writes to C:\temp\SubmissionsTestAll. The last step extracts the sample
    into the repo Submissions folder.

.EXAMPLE
    .\tools\Test-SubmissionsExtractorConsole.ps1 -TempDir C:\temp\SubmissionsTest

    Pass the submissions directory. --all still uses C:\temp\SubmissionsTestAll.

.EXAMPLE
    .\tools\Test-SubmissionsExtractorConsole.ps1 -ExportPath .\tools\sample-hackerrank-submissions-export.json

    Pass the sample export. A relative -ExportPath is resolved from the current
    directory. Repo paths are resolved from this script.
#>
[CmdletBinding()]
param(
    [Parameter()]
    [string]$TempDir = 'C:\temp\SubmissionsTest',

    [Parameter()]
    [string]$ExportPath = (Join-Path $PSScriptRoot 'sample-hackerrank-submissions-export.json')
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

# Resolve before changing directory so a relative -ExportPath stays relative to the caller.
if (-not (Split-Path -Path $ExportPath -IsAbsolute)) {
    $ExportPath = Join-Path -Path (Get-Location) -ChildPath $ExportPath
}

# Paths are absolute so the caller's working directory stays unchanged.
$RepoRoot = Split-Path $PSScriptRoot -Parent
$RepoSubmissions = Join-Path $RepoRoot 'Submissions'
$RepoTests = Join-Path $RepoRoot 'Submissions.Tests'
$RepoTestsProject = Join-Path $RepoTests 'Submissions.Tests.csproj'
$RepoSolution = Join-Path $RepoRoot 'Submissions.sln'

$TempDir = $TempDir.TrimEnd('\', '/')
$TempAllDir = $TempDir + 'All'
$Extractor = Join-Path $RepoRoot 'tools\SubmissionsExtractorConsole\SubmissionsExtractorConsole.csproj'
$AllLeaf = Split-Path -Leaf $TempAllDir
$AllTests = Join-Path ($TempAllDir + '.Tests') ($AllLeaf + '.Tests.csproj')

$SampleOutput = @{
    SampleChallengeA = 'A'
    SampleChallengeA_1 = 'A-1'
    SampleChallengeC = 'C'
}

$AllOutput = @{
    SampleChallengeA = 'A'
    SampleChallengeA_1 = 'A-1'
    SampleChallengeB = 'B'
    SampleChallengeC = 'C'
}

function Invoke-DotNet {
    param([Parameter(Mandatory = $true)][string[]]$Arguments)

    $output = & dotnet @Arguments 2>&1 | Out-String
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet $($Arguments -join ' ') failed with exit $LASTEXITCODE`n$output"
    }
    return $output
}

function Get-RepoStamp {
    $dirs = @(Get-ChildItem -LiteralPath $RepoSubmissions -Directory | ForEach-Object { $_.Name } | Sort-Object)
    $testDirs = @(Get-ChildItem -LiteralPath $RepoTests -Directory | ForEach-Object { $_.Name } | Sort-Object)
    [pscustomobject]@{
        Sln = (Get-FileHash -LiteralPath $RepoSolution -Algorithm SHA256).Hash
        Tests = (Get-FileHash -LiteralPath $RepoTestsProject -Algorithm SHA256).Hash
        Dirs = ($dirs -join '|')
        TestDirs = ($testDirs -join '|')
    }
}

function Assert-SameStamp {
    param(
        $Before,
        $After,
        [Parameter(Mandatory = $true)][string]$Label
    )

    if ($Before.Sln -ne $After.Sln) { throw "$Label changed Submissions.sln" }
    if ($Before.Tests -ne $After.Tests) { throw "$Label changed Submissions.Tests.csproj" }
    if ($Before.Dirs -ne $After.Dirs) { throw "$Label changed Submissions folders" }
    if ($Before.TestDirs -ne $After.TestDirs) { throw "$Label changed Submissions.Tests folders" }
}

# Build each sample console project and require the one-line program output.
function Assert-SampleConsoles {
    param(
        [Parameter(Mandatory = $true)][string]$Root,
        [hashtable]$Expected = $SampleOutput
    )

    foreach ($name in $Expected.Keys) {
        $csproj = Join-Path $Root "$name\$name.csproj"
        if (-not (Test-Path -LiteralPath $csproj)) { throw "missing $csproj" }

        $text = Get-Content -Raw -LiteralPath $csproj
        if ($text -notmatch '<ImplicitUsings>disable</ImplicitUsings>') { throw "$name left implicit usings on" }
        if ($text -notmatch "<StartupObject>$([regex]::Escape($name))\.Solution</StartupObject>") { throw "$name missing StartupObject" }

        Invoke-DotNet @('build', $csproj, '--nologo', '-v', 'q') | Out-Null
        $printed = (Invoke-DotNet @('run', '--project', $csproj, '--no-build', '--nologo')).Trim()
        if ($printed -ne $Expected[$name]) { throw "$name printed '$printed', expected '$($Expected[$name])'" }
        Write-Output "$name printed $printed"
    }
}

function Test-ExtractWhatIfToRepo {
    param(
        [Parameter(Mandatory = $true)]$Stamp
    )

    Write-Output '=== whatif defaults ==='
    $whatifDefault = Invoke-DotNet @(
        'run', '--project', $Extractor, '--no-build', '--',
        $ExportPath, '--whatif'
    )
    if ($whatifDefault -notmatch 'WHATIF SUCCESS FOLDER:') { throw "whatif default missing WHATIF SUCCESS`n$whatifDefault" }
    if ($whatifDefault -notmatch 'WHATIF SOLUTION:') { throw "whatif default missing solution line`n$whatifDefault" }
    if ($whatifDefault -notmatch [regex]::Escape((Join-Path $RepoSubmissions 'SampleChallengeA'))) { throw 'whatif default did not target repo Submissions' }
    if ($whatifDefault -notmatch 'Added folders: 0') { throw "whatif default counted writes`n$whatifDefault" }
    if ($whatifDefault -notmatch 'Excluded score: 1') { throw "whatif default did not exclude the low score`n$whatifDefault" }
    if (Test-Path -LiteralPath (Join-Path $RepoSubmissions 'SampleChallengeA')) { throw 'whatif default created SampleChallengeA' }
    Assert-SameStamp $Stamp (Get-RepoStamp) 'whatif default'
}

function Test-ExtractWhatIfToTemp {
    param(
        [Parameter(Mandatory = $true)]$Stamp,
        [Parameter(Mandatory = $true)][string]$TempDir
    )

    Write-Output "=== whatif --submissions-dir $TempDir ==="
    $whatifTemp = Invoke-DotNet @(
        'run', '--project', $Extractor, '--no-build', '--',
        $ExportPath, '--whatif', '--submissions-dir', $TempDir
    )
    if ($whatifTemp -notmatch 'WHATIF SUCCESS FOLDER:') { throw "whatif temp missing WHATIF SUCCESS`n$whatifTemp" }
    if ($whatifTemp -notmatch [regex]::Escape((Join-Path $TempDir 'SampleChallengeA'))) { throw "whatif temp did not target $TempDir" }
    if ($whatifTemp -match 'WHATIF SOLUTION:') { throw "whatif temp planned a solution edit`n$whatifTemp" }
    if ($whatifTemp -notmatch 'Added folders: 0') { throw "whatif temp counted writes`n$whatifTemp" }
    if ($whatifTemp -notmatch 'Excluded score: 1') { throw "whatif temp did not exclude the low score`n$whatifTemp" }
    if (Test-Path -LiteralPath $TempDir) { throw "whatif created $TempDir" }
    if (Test-Path -LiteralPath ($TempDir + '.Tests')) { throw "whatif created $($TempDir).Tests" }
    Assert-SameStamp $Stamp (Get-RepoStamp) 'whatif temp'
}

function Test-ExtractToTemp {
    param(
        [Parameter(Mandatory = $true)]$Stamp,
        [Parameter(Mandatory = $true)][string]$TempDir
    )

    $tempLeaf = Split-Path -Leaf $TempDir
    $tempTests = Join-Path ($TempDir + '.Tests') ($tempLeaf + '.Tests.csproj')

    Write-Output "=== --submissions-dir $TempDir ==="
    $realTemp = Invoke-DotNet @(
        'run', '--project', $Extractor, '--no-build', '--',
        $ExportPath, '--submissions-dir', $TempDir
    )
    if ($realTemp -notmatch 'SUCCESS FOLDER: Sample Challenge A') { throw "temp run missing A`n$realTemp" }
    if ($realTemp -notmatch 'SUFFIXED FOLDER: Sample Challenge A') { throw "temp run missing A_1`n$realTemp" }
    if ($realTemp -notmatch 'SUCCESS FOLDER: Sample Challenge C') { throw "temp run missing C`n$realTemp" }
    if ($realTemp -match '(?m)^SOLUTION:') { throw "temp run edited the solution`n$realTemp" }
    if ($realTemp -notmatch 'Excluded score: 1') { throw "temp run kept the low score`n$realTemp" }
    if (Test-Path -LiteralPath (Join-Path $TempDir 'SampleChallengeB')) { throw 'temp run created SampleChallengeB' }

    Assert-SampleConsoles -Root $TempDir

    $tempTestText = Get-Content -Raw -LiteralPath $tempTests
    foreach ($name in $SampleOutput.Keys) {
        if ($tempTestText -notmatch [regex]::Escape("$tempLeaf\$name\$name.csproj")) { throw "temp tests missing $name" }
    }
    $tempTestOutput = Invoke-DotNet @('test', $tempTests, '--nologo')
    if ($tempTestOutput -notmatch 'Passed:\s+3') { throw "temp tests did not pass 3`n$tempTestOutput" }
    Assert-SameStamp $Stamp (Get-RepoStamp) 'temp run'
}

function Test-ExtractAllWhatIfToTemp {
    param(
        [Parameter(Mandatory = $true)]$Stamp,
        [Parameter(Mandatory = $true)][string]$TempDir
    )

    Write-Output "=== whatif --all --submissions-dir $TempDir ==="
    $whatifAll = Invoke-DotNet @(
        'run', '--project', $Extractor, '--no-build', '--',
        $ExportPath, '--all', '--whatif', '--submissions-dir', $TempDir
    )
    if ($whatifAll -notmatch 'WHATIF SUCCESS FOLDER: Sample Challenge A') { throw "whatif --all missing A`n$whatifAll" }
    if ($whatifAll -notmatch 'WHATIF SUFFIXED FOLDER: Sample Challenge A') { throw "whatif --all missing A_1`n$whatifAll" }
    if ($whatifAll -notmatch 'WHATIF SUCCESS FOLDER: Sample Challenge B') { throw "whatif --all missing B`n$whatifAll" }
    if ($whatifAll -notmatch 'WHATIF SUCCESS FOLDER: Sample Challenge C') { throw "whatif --all missing C`n$whatifAll" }
    if ($whatifAll -notmatch [regex]::Escape((Join-Path $TempDir 'SampleChallengeB'))) { throw "whatif --all did not target $TempDir" }
    if ($whatifAll -match 'WHATIF SOLUTION:') { throw "whatif --all planned a solution edit`n$whatifAll" }
    if ($whatifAll -notmatch 'Added folders: 0') { throw "whatif --all counted writes`n$whatifAll" }
    if ($whatifAll -notmatch 'Excluded score: 0') { throw "whatif --all excluded a score`n$whatifAll" }
    if ($whatifAll -notmatch 'Processed: 4') { throw "whatif --all did not process every row`n$whatifAll" }
    if (Test-Path -LiteralPath $TempDir) { throw "whatif --all created $TempDir" }
    if (Test-Path -LiteralPath ($TempDir + '.Tests')) { throw "whatif --all created $($TempDir).Tests" }
    Assert-SameStamp $Stamp (Get-RepoStamp) 'whatif --all'
}

function Test-ExtractAllToTemp {
    param(
        [Parameter(Mandatory = $true)]$Stamp,
        [Parameter(Mandatory = $true)][string]$TempDir
    )
    Write-Output "=== --all --submissions-dir $TempAllDir ==="
    $realAll = Invoke-DotNet @(
        'run', '--project', $Extractor, '--no-build', '--',
        $ExportPath, '--all', '--submissions-dir', $TempAllDir
    )
    if ($realAll -notmatch 'SUCCESS FOLDER: Sample Challenge A') { throw "--all missing A`n$realAll" }
    if ($realAll -notmatch 'SUFFIXED FOLDER: Sample Challenge A') { throw "--all missing A_1`n$realAll" }
    if ($realAll -notmatch 'SUCCESS FOLDER: Sample Challenge B') { throw "--all missing B`n$realAll" }
    if ($realAll -notmatch 'SUCCESS FOLDER: Sample Challenge C') { throw "--all missing C`n$realAll" }
    if ($realAll -match '(?m)^SOLUTION:') { throw "--all edited the solution`n$realAll" }
    if ($realAll -notmatch 'Excluded score: 0') { throw "--all excluded a score`n$realAll" }
    if ($realAll -notmatch 'Added folders: 3') { throw "--all did not add A, B, and C`n$realAll" }
    if ($realAll -notmatch 'Processed: 4') { throw "--all did not process every row`n$realAll" }
    if (Test-Path -LiteralPath (Join-Path $RepoSubmissions 'SampleChallengeB')) { throw '--all wrote SampleChallengeB into the repo' }

    Assert-SampleConsoles -Root $TempAllDir -Expected $AllOutput

    $allTestText = Get-Content -Raw -LiteralPath $AllTests
    foreach ($name in $AllOutput.Keys) {
        if ($allTestText -notmatch [regex]::Escape("$AllLeaf\$name\$name.csproj")) { throw "--all tests missing $name" }
    }
    $allTestOutput = Invoke-DotNet @('test', $AllTests, '--nologo')
    if ($allTestOutput -notmatch 'Passed:\s+4') { throw "--all tests did not pass 4`n$allTestOutput" }
    Assert-SameStamp $Stamp (Get-RepoStamp) '--all run'
}

function Test-ExtractToRepo {
    param(
        [Parameter(Mandatory = $true)]$Stamp
    )
    Write-Output '=== defaults, no --whatif ==='
    # Writes into the repo Submissions folder and edits Submissions.sln. Left in place on purpose.
    $realDefault = Invoke-DotNet @(
        'run', '--project', $Extractor, '--no-build', '--',
        $ExportPath
    )
    if ($realDefault -notmatch 'SUCCESS FOLDER: Sample Challenge A') { throw "default run missing A`n$realDefault" }
    if ($realDefault -notmatch 'SUFFIXED FOLDER: Sample Challenge A') { throw "default run missing A_1`n$realDefault" }
    if ($realDefault -notmatch 'SUCCESS FOLDER: Sample Challenge C') { throw "default run missing C`n$realDefault" }
    if ($realDefault -notmatch '(?m)^SOLUTION:') { throw "default run did not edit the solution`n$realDefault" }
    if ($realDefault -notmatch 'Excluded score: 1') { throw "default run kept the low score`n$realDefault" }
    if ($realDefault -notmatch [regex]::Escape((Join-Path $RepoSubmissions 'SampleChallengeA'))) { throw 'default run did not write repo Submissions' }
    if (Test-Path -LiteralPath (Join-Path $RepoSubmissions 'SampleChallengeB')) { throw 'default run created SampleChallengeB' }

    Assert-SampleConsoles -Root $RepoSubmissions

    $repoTestText = Get-Content -Raw -LiteralPath $RepoTestsProject
    foreach ($name in $SampleOutput.Keys) {
        $source = Join-Path $RepoSubmissions "$name\$name.csproj"
        $testFile = Join-Path $RepoTests "$($name)Test\$($name)Test.cs"
        if (-not (Test-Path -LiteralPath $source)) { throw "repo missing $source" }
        if (-not (Test-Path -LiteralPath $testFile)) { throw "repo missing $testFile" }
        if ($repoTestText -notmatch [regex]::Escape("Submissions\$name\$name.csproj")) { throw "repo tests missing $name" }
    }

    $solutionList = Invoke-DotNet @('sln', $RepoSolution, 'list')
    foreach ($name in $SampleOutput.Keys) {
        if ($solutionList -notmatch [regex]::Escape("Submissions\$name\$name.csproj")) { throw "solution missing $name`n$solutionList" }
    }
    if ($solutionList -notmatch [regex]::Escape('Submissions\Anagram\Anagram.csproj')) { throw "solution lost Anagram`n$solutionList" }
    if ($solutionList -match [regex]::Escape('Submissions\Submissions.csproj')) { throw "library project returned`n$solutionList" }
    if ($solutionList -match 'SampleChallengeB') { throw "solution contains SampleChallengeB`n$solutionList" }

    $repoTestOutput = Invoke-DotNet @('test', $RepoTestsProject, '--nologo')
    if ($repoTestOutput -notmatch 'Failed:\s+0') { throw "repo tests failed`n$repoTestOutput" }
    if ($repoTestOutput -notmatch 'Passed:\s+9') { throw "repo tests did not pass 9`n$repoTestOutput" }

    Write-Output '=== Submissions/<name>/<name> console projects ==='
    $consoleProjects = @(Get-ChildItem -LiteralPath $RepoSubmissions -Directory | ForEach-Object {
        $csproj = Join-Path $_.FullName ($_.Name + '.csproj')
        if (Test-Path -LiteralPath $csproj) { $csproj }
    })
    if ($consoleProjects.Count -lt ($SampleOutput.Count + 3)) {
        throw "expected the three hand-written projects plus the sample projects, found $($consoleProjects.Count)"
    }
    foreach ($csproj in $consoleProjects) {
        Write-Output $csproj
        Invoke-DotNet @('build', $csproj, '--nologo', '-v', 'q') | Out-Null
    }
    Invoke-DotNet @('build', $RepoSolution, '--nologo', '-v', 'q') | Out-Null
}

Write-Output '=== build extractor ==='
Invoke-DotNet @('build', $Extractor, '--nologo', '-v', 'q') | Out-Null

# Start from empty --submissions-dir trees so whatif can prove it creates nothing.
foreach ($dir in @($TempDir, ($TempDir + '.Tests'), $TempAllDir, ($TempAllDir + '.Tests'))) {
    if (Test-Path -LiteralPath $dir) { Remove-Item -Recurse -Force -LiteralPath $dir }
}

$Stamp = Get-RepoStamp

Test-ExtractWhatIfToTemp -Stamp $Stamp -TempDir $TempDir
Test-ExtractAllWhatIfToTemp -Stamp $Stamp -TempDir $TempAllDir
Test-ExtractToTemp -Stamp $Stamp -TempDir $TempDir
Test-ExtractAllToTemp -Stamp $Stamp -TempDir $TempAllDir

# Test-ExtractWhatIfToRepo -Stamp $Stamp
# Test-ExtractToRepo -Stamp $Stamp

Write-Output 'TEST SCRIPT PASSED'
