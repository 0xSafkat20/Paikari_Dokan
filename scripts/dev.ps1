param([ValidateSet('restore','db','migrate','api','web','test','smoke')][string]$Task = 'api')
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
$env:DOTNET_CLI_HOME = Join-Path (Get-Location) '.local/dotnet'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:MSBUILDDISABLENODEREUSE = '1'
$env:DOTNET_CLI_USE_MSBUILD_SERVER = '0'
if (Test-Path '.env') {
    foreach ($line in Get-Content '.env') {
        if ($line -match '^POSTGRES_PASSWORD=(.+)$') {
            $password = $Matches[1].Trim()
            if ($password -match '[;"\r\n]') { throw 'Use a local password without semicolons, quotes or newlines.' }
            $env:ConnectionStrings__Database = "Host=127.0.0.1;Port=5432;Database=paikariflow;Username=paikariflow;Password=$password;Timeout=3;Command Timeout=3"
        }
    }
}
function Check-Exit { if ($LASTEXITCODE -ne 0) { throw "Command failed with exit code $LASTEXITCODE" } }
switch ($Task) {
    'restore' {
        dotnet restore -m:1 --disable-parallel; Check-Exit
        dotnet tool restore; Check-Exit
        Push-Location web
        try {
            if(Test-Path package-lock.json) { npm.cmd ci } else { npm.cmd install }
            Check-Exit
        } finally { Pop-Location }
    }
    'db' { docker compose up -d --wait; Check-Exit }
    'migrate' { dotnet ef database update --project src/Api; Check-Exit }
    'api' { dotnet run --project src/Api --no-launch-profile --urls http://127.0.0.1:5080; Check-Exit }
    'web' { Push-Location web; try { npm.cmd run dev; Check-Exit } finally { Pop-Location } }
    'test' { dotnet test -m:1 -p:UseSharedCompilation=false; Check-Exit; Push-Location web; try { npm.cmd run build; Check-Exit } finally { Pop-Location } }
    'smoke' {
        $status = Invoke-RestMethod http://127.0.0.1:5080/api/v1/status
        if ($status.status -ne 'ready' -or $status.schema -ne 'current') { throw 'API/database not ready' }
        Write-Output 'PASS: API -> PostgreSQL -> migrated schema'
    }
}
