@echo off
setlocal
rem Yes, Your Grace Access - installer
rem Usage:
rem First download YesYourGraceAccess.zip from the mod's release page in your browser.
rem   Install-YesYourGraceAccess.bat                 install the newest YesYourGraceAccess*.zip from Downloads or this folder
rem   Install-YesYourGraceAccess.bat uninstall       remove the mod (BepInEx stays)
rem   Install-YesYourGraceAccess.bat "C:\path\YesYourGraceAccess.zip"   install from a zip you already have
rem   Install-YesYourGraceAccess.bat "D:\Games\Yes, Your Grace"         use this game folder
set "YYG_SELF=%~f0"
set "YYG_ARG1=%~1"
powershell -NoProfile -ExecutionPolicy Bypass -Command "$s=[IO.File]::ReadAllText($env:YYG_SELF); $m='#PS_'+'BEGIN#'; $i=$s.IndexOf($m); & ([ScriptBlock]::Create($s.Substring($i)))"
set "YYG_RC=%errorlevel%"
echo.
pause
exit /b %YYG_RC%

#PS_BEGIN#
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'

$ReleasePage = 'https://github.com/hasajaza/yes-your-grace-access'
$Asset      = 'YesYourGraceAccess.zip'
$ModDll     = 'YesYourGraceAccess.dll'
$Manifest   = 'YesYourGraceAccess_installed_files.txt'
$SteamAppId = '1115690'
$GogId      = '1482195316'

$ScriptDir = Split-Path -Parent $env:YYG_SELF
$PathFile  = [IO.Path]::Combine($ScriptDir, 'game_path.txt')
$Arg1      = $env:YYG_ARG1
if ($Arg1) { $Arg1 = $Arg1.Trim().Trim('"') }

function Say([string]$t) { Write-Host $t }

function Test-GameDir([string]$p) {
    if ([string]::IsNullOrWhiteSpace($p)) { return $false }
    $p = $p.Trim().Trim('"')
    try {
        if (-not (Test-Path -LiteralPath $p -PathType Container)) { return $false }
        foreach ($d in (Get-ChildItem -LiteralPath $p -Directory -ErrorAction SilentlyContinue)) {
            if ($d.Name -like '*_Data' -and (Test-Path -LiteralPath ([IO.Path]::Combine($d.FullName, 'Managed\Assembly-CSharp.dll')))) { return $true }
        }
    } catch { }
    return $false
}

function Get-Candidates {
    $c = New-Object System.Collections.Generic.List[string]
    try { if (Test-Path -LiteralPath $PathFile) { $c.Add((Get-Content -LiteralPath $PathFile -Raw).Trim()) } } catch { }
    $roots = New-Object System.Collections.Generic.List[string]
    foreach ($k in @('HKCU:\Software\Valve\Steam', 'HKLM:\SOFTWARE\WOW6432Node\Valve\Steam', 'HKLM:\SOFTWARE\Valve\Steam')) {
        try {
            $v = Get-ItemProperty -Path $k -ErrorAction Stop
            if ($v.SteamPath)   { $roots.Add(($v.SteamPath -replace '/', '\')) }
            if ($v.InstallPath) { $roots.Add(($v.InstallPath -replace '/', '\')) }
        } catch { }
    }
    $roots.Add('C:\Program Files (x86)\Steam')
    $libs = New-Object System.Collections.Generic.List[string]
    foreach ($r in ($roots | Select-Object -Unique)) {
        $libs.Add($r)
        try {
            $vdf = [IO.Path]::Combine($r, 'steamapps\libraryfolders.vdf')
            if (Test-Path -LiteralPath $vdf) {
                foreach ($m in [regex]::Matches((Get-Content -LiteralPath $vdf -Raw), '"path"\s+"([^"]+)"')) {
                    $libs.Add(($m.Groups[1].Value -replace '\\\\', '\'))
                }
            }
        } catch { }
    }
    foreach ($l in ($libs | Select-Object -Unique)) {
        try {
            $acf = [IO.Path]::Combine($l, "steamapps\appmanifest_$SteamAppId.acf")
            if (Test-Path -LiteralPath $acf) {
                $m = [regex]::Match((Get-Content -LiteralPath $acf -Raw), '"installdir"\s+"([^"]+)"')
                if ($m.Success) { $c.Add([IO.Path]::Combine($l, 'steamapps\common\' + $m.Groups[1].Value)) }
            }
        } catch { }
        $c.Add([IO.Path]::Combine($l, 'steamapps\common\Yes, Your Grace'))
    }
    foreach ($k in @("HKLM:\SOFTWARE\WOW6432Node\GOG.com\Games\$GogId", "HKLM:\SOFTWARE\GOG.com\Games\$GogId")) {
        try { $v = Get-ItemProperty -Path $k -ErrorAction Stop; if ($v.path) { $c.Add($v.path) } } catch { }
    }
    $c.Add('C:\GOG Games\Yes, Your Grace')
    $c.Add('C:\Program Files (x86)\GOG Galaxy\Games\Yes, Your Grace')
    return $c
}

function Get-DownloadsDir {
    try {
        $v = (Get-ItemProperty -Path 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Explorer\User Shell Folders' -ErrorAction Stop).'{374DE290-123F-4565-9164-39C4925E467B}'
        if ($v) { $v = [Environment]::ExpandEnvironmentVariables($v); if (Test-Path -LiteralPath $v) { return $v } }
    } catch { }
    return [IO.Path]::Combine($env:USERPROFILE, 'Downloads')
}

function Find-PackageZip {
    $found = New-Object System.Collections.Generic.List[object]
    foreach ($d in @((Get-DownloadsDir), $ScriptDir)) {
        try {
            if (Test-Path -LiteralPath $d) {
                Get-ChildItem -LiteralPath $d -Filter 'YesYourGraceAccess*.zip' -File -ErrorAction SilentlyContinue | ForEach-Object { $found.Add($_) }
            }
        } catch { }
    }
    if ($found.Count -eq 0) { return $null }
    return ($found | Sort-Object LastWriteTime -Descending | Select-Object -First 1)
}

function Find-GameDir {
    if ($Arg1 -and (Test-GameDir $Arg1)) { return $Arg1 }
    foreach ($p in (Get-Candidates)) { if (Test-GameDir $p) { return $p.Trim().Trim('"') } }
    Say 'I could not find Yes, Your Grace automatically.'
    while ($true) {
        $p = Read-Host 'Paste the full path of the game folder (the folder that contains the game exe), or press Enter to cancel'
        if ([string]::IsNullOrWhiteSpace($p)) { return $null }
        $p = $p.Trim().Trim('"')
        if (Test-GameDir $p) { return $p }
        Say 'That folder does not look like the game folder (no _Data\Managed\Assembly-CSharp.dll inside). Try again.'
    }
}

try {
    Say 'Yes, Your Grace Access installer'
    Say ''

    $mode = 'install'
    $localZip = $null
    if ($Arg1) {
        if ($Arg1 -ieq 'uninstall') { $mode = 'uninstall' }
        elseif ($Arg1 -like '*.zip') {
            if (-not (Test-Path -LiteralPath $Arg1)) { Say "Zip file not found: $Arg1"; exit 1 }
            $localZip = (Resolve-Path -LiteralPath $Arg1).Path
        }
    }

    $game = Find-GameDir
    if (-not $game) { Say 'Cancelled. Nothing was changed.'; exit 1 }
    Say "Game folder: $game"
    try { Set-Content -LiteralPath $PathFile -Value $game -Encoding UTF8 } catch { }

    $exe = Get-ChildItem -LiteralPath $game -Filter '*.exe' -File | Where-Object { $_.Name -notlike 'UnityCrashHandler*' } | Select-Object -First 1
    if ($exe) {
        $procName = [IO.Path]::GetFileNameWithoutExtension($exe.Name)
        while (Get-Process -Name $procName -ErrorAction SilentlyContinue) {
            Read-Host 'The game is running. Close it, then press Enter to continue' | Out-Null
        }
    }

    $manifestPath = [IO.Path]::Combine($game, $Manifest)

    if ($mode -eq 'uninstall') {
        if (Test-Path -LiteralPath $manifestPath) { $list = @(Get-Content -LiteralPath $manifestPath) }
        else {
            Say 'No install record found. Removing the plugin file only.'
            $list = @(Get-ChildItem -LiteralPath ([IO.Path]::Combine($game, 'BepInEx\plugins')) -Recurse -Filter $ModDll -File -ErrorAction SilentlyContinue |
                      ForEach-Object { $_.FullName.Substring($game.TrimEnd('\').Length).TrimStart('\') })
        }
        foreach ($rel in $list) {
            if ([string]::IsNullOrWhiteSpace($rel)) { continue }
            $f = [IO.Path]::Combine($game, $rel)
            if (Test-Path -LiteralPath $f) { Remove-Item -LiteralPath $f -Force; Say "Removed $rel" }
        }
        if (Test-Path -LiteralPath $manifestPath) { Remove-Item -LiteralPath $manifestPath -Force }
        Say ''
        Say 'The mod was removed. BepInEx itself was left in place.'
        exit 0
    }

    $bep5 = Test-Path -LiteralPath ([IO.Path]::Combine($game, 'BepInEx\core\BepInEx.dll'))
    $bep6 = Test-Path -LiteralPath ([IO.Path]::Combine($game, 'BepInEx\core\BepInEx.Core.dll'))
    if (-not $bep5 -and -not $bep6) {
        Say 'BepInEx was not found in the game folder (BepInEx\core is missing).'
        Say 'Install BepInEx (32-bit) first, start the game once, close it, then run this again.'
        exit 1
    }
    if ($bep5) { Say 'BepInEx 5 found.' } else { Say 'Warning: this looks like BepInEx 6. The mod is built for the BepInEx version you reported; continuing anyway.' }

    $tmpRoot = [IO.Path]::Combine([IO.Path]::GetTempPath(), 'YesYourGraceAccess_install')
    if (Test-Path -LiteralPath $tmpRoot) { Remove-Item -LiteralPath $tmpRoot -Recurse -Force }
    New-Item -ItemType Directory -Path $tmpRoot | Out-Null
    $zip = [IO.Path]::Combine($tmpRoot, $Asset)

    if ($localZip) {
        Copy-Item -LiteralPath $localZip -Destination $zip
        Say "Using local package: $localZip"
    } else {
        $pz = Find-PackageZip
        if (-not $pz) {
            Say 'No YesYourGraceAccess zip was found in your Downloads folder or next to this file.'
            Say "Download YesYourGraceAccess.zip in your browser from $ReleasePage"
            Say 'Then run this file again. Nothing was changed.'
            exit 1
        }
        Copy-Item -LiteralPath $pz.FullName -Destination $zip
        Say ("Using " + $pz.FullName + ", downloaded " + $pz.LastWriteTime.ToString('yyyy-MM-dd HH:mm'))
    }

    $pkgPath = [IO.Path]::Combine($tmpRoot, 'pkg')
    Expand-Archive -LiteralPath $zip -DestinationPath $pkgPath -Force
    $pkg = (Get-Item -LiteralPath $pkgPath).FullName

    # If the zip has one top folder that holds BepInEx, use that folder as the root.
    if (-not (Test-Path -LiteralPath ([IO.Path]::Combine($pkg, 'BepInEx')))) {
        $dirs = @(Get-ChildItem -LiteralPath $pkg -Directory)
        if ($dirs.Count -eq 1 -and (Test-Path -LiteralPath ([IO.Path]::Combine($dirs[0].FullName, 'BepInEx')))) { $pkg = $dirs[0].FullName }
    }

    $pluginsSrc = [IO.Path]::Combine($pkg, 'BepInEx\plugins')
    $found = $null
    if (Test-Path -LiteralPath $pluginsSrc) { $found = Get-ChildItem -LiteralPath $pluginsSrc -Recurse -Filter $ModDll -File | Select-Object -First 1 }
    if (-not $found) { Say "The package does not contain BepInEx\plugins\$ModDll. Nothing was changed."; exit 1 }

    $old = @()
    if (Test-Path -LiteralPath $manifestPath) { $old = @(Get-Content -LiteralPath $manifestPath) }
    $new = New-Object System.Collections.Generic.List[string]

    foreach ($f in (Get-ChildItem -LiteralPath $pkg -Recurse -File)) {
        $rel  = $f.FullName.Substring($pkg.Length).TrimStart('\')
        $dest = [IO.Path]::Combine($game, $rel)
        if ($rel -like 'BepInEx\config\*' -and (Test-Path -LiteralPath $dest)) { Say "Kept your existing $rel"; continue }
        $dir = [IO.Path]::GetDirectoryName($dest)
        if (-not (Test-Path -LiteralPath $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
        Copy-Item -LiteralPath $f.FullName -Destination $dest -Force
        $new.Add($rel)
        Say "Installed $rel"
    }

    foreach ($rel in $old) {
        if ([string]::IsNullOrWhiteSpace($rel)) { continue }
        if ($new -contains $rel) { continue }
        $p = [IO.Path]::Combine($game, $rel)
        if (Test-Path -LiteralPath $p) { Remove-Item -LiteralPath $p -Force; Say "Removed old file $rel" }
    }

    Set-Content -LiteralPath $manifestPath -Value $new -Encoding UTF8

    $dll = Get-ChildItem -LiteralPath ([IO.Path]::Combine($game, 'BepInEx\plugins')) -Recurse -Filter $ModDll -File | Select-Object -First 1
    Say ''
    if ($dll -and $dll.VersionInfo.FileVersion) { Say "Installed Yes, Your Grace Access version $($dll.VersionInfo.FileVersion)" }
    $vt = [IO.Path]::Combine($pkg, 'VERSION.txt')
    if (Test-Path -LiteralPath $vt) { Get-Content -LiteralPath $vt | ForEach-Object { Say $_ } }
    Say ''
    Say 'Done. Start the game; the mod should announce itself.'
    Say ("If something goes wrong, the log is " + [IO.Path]::Combine($game, 'BepInEx\LogOutput.log'))
    Remove-Item -LiteralPath $tmpRoot -Recurse -Force -ErrorAction SilentlyContinue
    exit 0
} catch {
    Say ''
    Say "Error: $($_.Exception.Message)"
    Say 'Nothing more was done. Copy this message into your Claude Code session if you need help.'
    exit 1
}
