param([string]$Configuration = "Release", [string]$Evidence)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$exe = Join-Path $root "bin/$Configuration/CET 2007 Assignment_Scenario 3.exe"
$cases = Get-Content -Raw (Join-Path $PSScriptRoot 'ConsoleCases.json') | ConvertFrom-Json
$results = foreach ($case in $cases) {
    $dir = Join-Path ([IO.Path]::GetTempPath()) ([Guid]::NewGuid().ToString())
    $actual = @()
    $status = 'Passed'
    try {
        foreach ($run in $case.runs) {
            $catalogue = Join-Path $dir 'bookings.json'
            if ($run.setup -eq 'malformed') { [IO.File]::WriteAllText($catalogue, '{broken') }
            if ($run.setup -eq 'missing') { [IO.File]::Delete($catalogue) }
            $process = New-Object Diagnostics.Process
            $process.StartInfo.FileName = $exe
            $process.StartInfo.Arguments = '"' + $dir + '"'
            $process.StartInfo.UseShellExecute = $false
            $process.StartInfo.CreateNoWindow = $true
            $process.StartInfo.RedirectStandardInput = $true
            $process.StartInfo.RedirectStandardOutput = $true
            $process.StartInfo.RedirectStandardError = $true
            [void]$process.Start()
            foreach ($line in $run.lines) { $process.StandardInput.WriteLine($line) }
            $process.StandardInput.Close()
            $output = $process.StandardOutput.ReadToEnd() + $process.StandardError.ReadToEnd()
            $process.WaitForExit()
            $exitCode = $process.ExitCode
            $process.Dispose()
            $actual += "Exit $exitCode" + [Environment]::NewLine + $output
            if ($exitCode -ne $run.exit) { throw "Expected exit $($run.exit), observed $exitCode" }
            $position = 0
            foreach ($fragment in $run.observations) {
                $match = $output.IndexOf($fragment, $position, [StringComparison]::Ordinal)
                if ($match -lt 0) { throw "Missing or out-of-order output: $fragment" }
                $position = $match + $fragment.Length
            }
            if ($run.setup -eq 'malformed' -and [IO.File]::ReadAllText($catalogue) -ne '{broken') { throw 'Damaged file was changed' }
            if ($run.setup -eq 'missing' -and [IO.File]::Exists($catalogue)) { throw 'Missing file was replaced' }
        }
    }
    catch { $status = 'Failed'; $actual += $_.Exception.Message }
    finally {
        # Only remove files created by this case in its new GUID directory.
        foreach ($name in 'activity.txt','bookings.json','booking-store.lock','bookings.json.pending') {
            [IO.File]::Delete((Join-Path $dir $name))
        }
        if ([IO.Directory]::Exists($dir)) { [IO.Directory]::Delete($dir) }
    }
    [pscustomobject]@{ID=$case.id; Status=$status; Actual=$actual}
}
if ($Evidence) { ConvertTo-Json -InputObject @($results) -Depth 5 | Set-Content -Encoding UTF8 -LiteralPath $Evidence }
$results | Format-Table ID,Status
if ($results.Status -contains 'Failed') { exit 1 }

