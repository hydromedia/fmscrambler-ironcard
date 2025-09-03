param(
    [ValidateSet('Debug','Release')]
    [string]$Configuration = 'Release',

    [ValidateSet('AnyCPU','Any CPU','x64')]
    [string]$Platform = 'AnyCPU',

    [switch]$Zip,

    [string]$MsBuildPath,

    [switch]$BuildProjects,

    [string[]]$Projects
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

function Write-Header($text) {
    Write-Host "`n=== $text ===" -ForegroundColor Cyan
}

function Ensure-ToolFolder {
    $tools = Join-Path $PSScriptRoot 'tools'
    if (-not (Test-Path $tools)) { New-Item -ItemType Directory -Path $tools | Out-Null }
    return $tools
}

function Get-NuGetExe {
    $tools = Ensure-ToolFolder
    $nuget = Join-Path $tools 'nuget.exe'
    if (Test-Path $nuget) { return $nuget }

    Write-Header 'Downloading nuget.exe'
    $url = 'https://dist.nuget.org/win-x86-commandline/latest/nuget.exe'
    Invoke-WebRequest -UseBasicParsing -Uri $url -OutFile $nuget
    return $nuget
}

function Get-VSWhereExe {
    $vswhere = "$Env:ProgramFiles(x86)\Microsoft Visual Studio\Installer\vswhere.exe"
    if (Test-Path $vswhere) { return $vswhere }
    return $null
}

function Resolve-MSBuildPath {
    param([string]$Override)

    if ($Override -and (Test-Path $Override)) { return $Override }

    $vswhere = Get-VSWhereExe
    if ($vswhere) {
        $path = & $vswhere -latest -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe 2>$null | Select-Object -First 1
        if ($path -and (Test-Path $path)) { return $path }
    }

    # Fallback to PATH (support PowerShell versions and StrictMode)
    $cmd = Get-Command msbuild.exe -ErrorAction SilentlyContinue
    if (-not $cmd) { $cmd = Get-Command msbuild -ErrorAction SilentlyContinue }
    if ($cmd) {
        if ($cmd.PSObject.Properties.Match('Path').Count -gt 0 -and $cmd.Path) { return $cmd.Path }
        if ($cmd.PSObject.Properties.Match('Source').Count -gt 0 -and $cmd.Source) { return $cmd.Source }
        if ($cmd.PSObject.Properties.Match('Definition').Count -gt 0 -and $cmd.Definition) { return $cmd.Definition }
    }

    # Probe common installation locations
    $candidates = @(
        "C:\\Program Files\\Microsoft Visual Studio\\2022\\Community\\MSBuild\\Current\\Bin\\MSBuild.exe",
        "C:\\Program Files\\Microsoft Visual Studio\\2022\\BuildTools\\MSBuild\\Current\\Bin\\MSBuild.exe",
        "C:\\Program Files (x86)\\Microsoft Visual Studio\\2019\\Community\\MSBuild\\Current\\Bin\\MSBuild.exe",
        "C:\\Program Files (x86)\\Microsoft Visual Studio\\2017\\Community\\MSBuild\\15.0\\Bin\\MSBuild.exe",
        "C:\\Program Files (x86)\\MSBuild\\14.0\\Bin\\MSBuild.exe"
    )
    foreach ($c in $candidates) {
        if (Test-Path $c) { return $c }
    }

    throw 'MSBuild.exe not found. Please install Visual Studio (with MSBuild) or pass -MsBuildPath.'
}

function Restore-Packages($nugetExe, $slnPath) {
    Write-Header 'Restoring NuGet packages'
    & $nugetExe restore $slnPath | Write-Host
    if ($LASTEXITCODE -ne 0) {
        throw "NuGet restore failed with exit code $LASTEXITCODE."
    }
}

function Build-Solution($msbuildExe, $slnPath, $cfg, $plat) {
    $platForSln = if ($plat -ieq 'AnyCPU') { 'Any CPU' } else { $plat }
    Write-Header "Building solution ($cfg|$platForSln)"
    $args = @(
        $slnPath,
        "/p:Configuration=$cfg",
        "/p:Platform=$platForSln",
        '/m',
        '/verbosity:minimal'
    )
    & $msbuildExe @args
    if ($LASTEXITCODE -ne 0) {
        throw "MSBuild failed (solution) with exit code $LASTEXITCODE."
    }
}

function Build-Projects($msbuildExe, [string[]]$projectPaths, $cfg, $plat) {
    Write-Header "Building projects ($cfg|$plat)"
    foreach ($p in $projectPaths) {
        Write-Host "-> $p"
        $args = @(
            $p,
            "/p:Configuration=$cfg",
            "/p:Platform=$plat",
            '/m',
            '/verbosity:minimal'
        )
        & $msbuildExe @args
        if ($LASTEXITCODE -ne 0) {
            throw "MSBuild failed (project: $p) with exit code $LASTEXITCODE."
        }
    }
}

function Collect-Artifacts($cfg, $plat) {
    Write-Header 'Collecting build artifacts'
    $distRoot = Join-Path $PSScriptRoot 'dist'
    if (Test-Path $distRoot) {
        try {
            Remove-Item -Recurse -Force -ErrorAction Stop $distRoot
        } catch {
            Write-Warning ("Could not clean dist folder: " + $_.Exception.Message + " — continuing with existing contents.")
        }
    }
    if (-not (Test-Path $distRoot)) { New-Item -ItemType Directory -Path $distRoot | Out-Null }

    $relRoot = Join-Path $distRoot $cfg
    # Clean specific configuration folder to avoid stale files
    if (Test-Path $relRoot) {
        try {
            Remove-Item -Recurse -Force -ErrorAction Stop $relRoot
        } catch {
            Write-Warning ("Could not fully clean dist configuration folder '" + $relRoot + "': " + $_.Exception.Message + " — attempting to proceed.")
        }
    }
    if (-not (Test-Path $relRoot)) { New-Item -ItemType Directory -Path $relRoot | Out-Null }

    # Determine UI output path; prefer x64 layout when Platform=x64
    $uiOutCandidates = @()
    if ($plat -and $plat -ieq 'x64') {
        $uiOutCandidates += (Join-Path $PSScriptRoot "ScramblerUI\bin\x64\$cfg")
    }
    $uiOutCandidates += (Join-Path $PSScriptRoot "ScramblerUI\bin\$cfg")
    $uiOut = $uiOutCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1

    $libOut = Join-Path $PSScriptRoot "FMLib\bin\$cfg"
    $protoOut = Join-Path $PSScriptRoot "FMScrambler_Proto\bin\$cfg"

    # Ensure Data folder is present in bin output for runtime resolution
    $dataSrc = Join-Path $PSScriptRoot 'FMLib\Data'
    if ($uiOut -and (Test-Path $dataSrc)) {
        $binData = Join-Path $uiOut 'Data'
        if (-not (Test-Path $binData)) { New-Item -ItemType Directory -Path $binData | Out-Null }
        Copy-Item -Recurse -Force (Join-Path $dataSrc '*') $binData
    }

    if ($uiOut) {
        $uiDist = Join-Path $relRoot 'FMScrambler'
        if (-not (Test-Path $uiDist)) { New-Item -ItemType Directory -Path $uiDist | Out-Null }
        Copy-Item -Recurse -Force (Join-Path $uiOut '*') $uiDist
        # Also include Data folder inside dist app directory
        if (Test-Path $dataSrc) {
            $distData = Join-Path $uiDist 'Data'
            if (-not (Test-Path $distData)) { New-Item -ItemType Directory -Path $distData | Out-Null }
            Copy-Item -Recurse -Force (Join-Path $dataSrc '*') $distData
        }
    } else {
        Write-Warning "UI output folder not found. Checked: $($uiOutCandidates -join ', ')"
    }

    if (Test-Path $protoOut) {
        $protoDist = Join-Path $relRoot 'FMScrambler_Proto'
        if (-not (Test-Path $protoDist)) { New-Item -ItemType Directory -Path $protoDist | Out-Null }
        Copy-Item -Recurse -Force (Join-Path $protoOut '*') $protoDist
        # Include Data for proto as well (optional)
        if (Test-Path $dataSrc) {
            $protoData = Join-Path $protoDist 'Data'
            if (-not (Test-Path $protoData)) { New-Item -ItemType Directory -Path $protoData | Out-Null }
            Copy-Item -Recurse -Force (Join-Path $dataSrc '*') $protoData
        }
    }

    if (Test-Path $libOut) {
        $libDist = Join-Path $relRoot 'FMLib'
        if (-not (Test-Path $libDist)) { New-Item -ItemType Directory -Path $libDist | Out-Null }
        Copy-Item -Recurse -Force (Join-Path $libOut '*') $libDist
    }

    return $relRoot
}

function Create-Zip($sourceFolder, $cfg) {
    Write-Header 'Creating ZIP archive'
    $timestamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    $zipName = "fmscrambler-$cfg-$timestamp.zip"
    $zipPath = Join-Path (Split-Path $sourceFolder -Parent) $zipName

    if (Test-Path $zipPath) { Remove-Item -Force $zipPath }
    Compress-Archive -Path (Join-Path $sourceFolder '*') -DestinationPath $zipPath
    Write-Host "Created: $zipPath" -ForegroundColor Green
}

# Main
Write-Header 'Starting build'
$sln = Join-Path $PSScriptRoot 'FM_CardScrambler.sln'
if (-not (Test-Path $sln)) { throw 'FM_CardScrambler.sln not found. Please run from repo root.' }

$nuget = Get-NuGetExe
Restore-Packages -nugetExe $nuget -slnPath $sln

$msbuild = Resolve-MSBuildPath -Override $MsBuildPath
Write-Host "Using MSBuild: $msbuild"

# Determine build mode
if ($Projects -and $Projects.Count -gt 0) {
    $projPaths = @()
    foreach ($proj in $Projects) {
        $full = if ([System.IO.Path]::IsPathRooted($proj)) { $proj } else { Join-Path $PSScriptRoot $proj }
        if (-not (Test-Path $full)) { throw "Project file not found: $proj (resolved: $full)" }
        $projPaths += $full
    }
    Build-Projects -msbuildExe $msbuild -projectPaths $projPaths -cfg $Configuration -plat $Platform
}
elseif ($BuildProjects) {
    $defaultProjects = @(
        'FMLib\FMLib.csproj',
        'ScramblerUI\ScramblerUI.csproj',
        'FMScrambler_Proto\FMScrambler_Proto.csproj'
    ) | ForEach-Object { Join-Path $PSScriptRoot $_ }
    $existing = $defaultProjects | Where-Object { Test-Path $_ }
    if ($existing.Count -eq 0) { throw 'No project files found to build.' }
    Build-Projects -msbuildExe $msbuild -projectPaths $existing -cfg $Configuration -plat $Platform
}
else {
    Build-Solution -msbuildExe $msbuild -slnPath $sln -cfg $Configuration -plat $Platform
}

$dist = Collect-Artifacts -cfg $Configuration -plat $Platform
Write-Host "Artifacts collected under: $dist" -ForegroundColor Green

if ($Zip) { Create-Zip -sourceFolder $dist -cfg $Configuration }

Write-Header 'Build script completed successfully'