[CmdletBinding()]
param(
    [string]$VssdkRoot = (Join-Path $PSScriptRoot '..\..'),
    [string]$OutputDirectory = (Join-Path $PSScriptRoot 'packages\AvioBrainBinaries')
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem

$VssdkRoot = [System.IO.Path]::GetFullPath($VssdkRoot)
$OutputDirectory = [System.IO.Path]::GetFullPath($OutputDirectory)
$targetFrameworks = @('net472', 'netcoreapp3.1', 'net8.0-windows')

$releaseProjects = @(
    @{ Project = 'ABDataConcurrencyHelper'; Components = @(@{ Folder = 'ABDataConcurrencyHelperManager'; Expected = 'ABDataConcurrencyHelperManager.exe' }) },
    @{ Project = 'ABLicense'; Components = @(
        @{ Folder = 'ABLicenseCheck'; Expected = 'ABLicenseCheck.exe' },
        @{ Folder = 'ABLicenseShowMachineHash'; Expected = 'ABLicenseShowMachineHash.exe'; FrameworkFolders = @{ 'net8.0-windows' = 'net8.0' } }
    ) },
    @{ Project = 'ABLogger'; Components = @(@{ Folder = 'ABLoggerManager'; Expected = 'ABLoggerManager.exe' }) },
    @{ Project = 'ABPermissions'; Components = @(@{ Folder = 'ABPermissionsManager'; Expected = 'ABPermissionsManager.exe' }) },
    @{ Project = 'ABSettings'; Components = @(@{ Folder = 'ABSettingsManager'; Expected = 'ABSettingsManager.exe' }) },
    @{ Project = 'ABUsersGroups'; Components = @(@{ Folder = 'ABUsersGroupsManager'; Expected = 'ABUsersGroupsManager.exe' }) },
    @{ Project = 'ABUsersPass'; Components = @(@{ Folder = 'ABUsersPassManager'; Expected = 'ABUsersPassManager.exe' }) },
    @{ Project = 'ABUsersPermissionsLDAP'; Components = @(@{ Folder = 'ABUsersPermissionsLDAPManager'; Expected = 'ABUsersPermissionsLDAPManager.exe' }) }
)

function Get-ReleaseFrameworkFolder {
    param(
        [object]$Component,
        [string]$TargetFramework
    )

    if ($Component.FrameworkFolders -and $Component.FrameworkFolders.ContainsKey($TargetFramework)) {
        return $Component.FrameworkFolders[$TargetFramework]
    }

    return $TargetFramework
}

function Get-ReleaseAssemblyFileName {
    param(
        [string]$ExpectedExecutable,
        [string]$TargetFramework
    )

    if ($TargetFramework -eq 'net472') {
        return $ExpectedExecutable
    }

    return [System.IO.Path]::ChangeExtension($ExpectedExecutable, '.dll')
}

function Get-LatestCompatibleReleaseArchive {
    param(
        [string]$Project,
        [object[]]$Components,
        [string[]]$TargetFrameworks
    )

    $releaseDirectory = Join-Path $VssdkRoot "$Project\Release"
    if (-not (Test-Path $releaseDirectory -PathType Container)) {
        throw "Release directory not found: $releaseDirectory"
    }

    $candidates = foreach ($archive in (Get-ChildItem $releaseDirectory -Filter '*-bin_*.zip' -File -Recurse)) {
        if ($archive.BaseName -match '-bin_(?<Version>\d+(?:\.\d+){1,3})$') {
            [pscustomobject]@{
                Version = [Version]::Parse($Matches.Version)
                Path = $archive.FullName
            }
        }
    }

    foreach ($candidate in ($candidates | Sort-Object Version -Descending)) {
        $zip = [System.IO.Compression.ZipFile]::OpenRead($candidate.Path)
        try {
            $containsAllComponents = $true
            foreach ($component in $Components) {
                foreach ($targetFramework in $TargetFrameworks) {
                    $releaseFrameworkFolder = Get-ReleaseFrameworkFolder -Component $component -TargetFramework $targetFramework
                    $assemblyFileName = Get-ReleaseAssemblyFileName -ExpectedExecutable $component.Expected -TargetFramework $targetFramework
                    $expectedPath = "$($component.Folder)/$releaseFrameworkFolder/$assemblyFileName"
                    if (-not ($zip.Entries | Where-Object { $_.FullName -ieq $expectedPath })) {
                        $containsAllComponents = $false
                        break
                    }
                }
                if (-not $containsAllComponents) {
                    break
                }
            }

            if ($containsAllComponents) {
                return $candidate.Path
            }
        }
        finally {
            $zip.Dispose()
        }
    }

    $requiredFiles = foreach ($component in $Components) {
        foreach ($targetFramework in $TargetFrameworks) {
            $releaseFrameworkFolder = Get-ReleaseFrameworkFolder -Component $component -TargetFramework $targetFramework
            $assemblyFileName = Get-ReleaseAssemblyFileName -ExpectedExecutable $component.Expected -TargetFramework $targetFramework
            "$($component.Folder)/$releaseFrameworkFolder/$assemblyFileName"
        }
    }
    throw "No release archive in '$releaseDirectory' contains the required binaries: $($requiredFiles -join ', ')"
}

$selectedReleases = foreach ($releaseProject in $releaseProjects) {
    [pscustomobject]@{
        Definition = $releaseProject
        Archive = Get-LatestCompatibleReleaseArchive -Project $releaseProject.Project -Components $releaseProject.Components -TargetFrameworks $targetFrameworks
    }
}

if (Test-Path $OutputDirectory) {
    Remove-Item $OutputDirectory -Recurse -Force
}
New-Item $OutputDirectory -ItemType Directory -Force | Out-Null

foreach ($targetFramework in $targetFrameworks) {
    $frameworkOutputDirectory = Join-Path $OutputDirectory $targetFramework
    New-Item $frameworkOutputDirectory -ItemType Directory -Force | Out-Null
    $assets = @{}
    $sha256 = [System.Security.Cryptography.SHA256]::Create()

    try {
        foreach ($selectedRelease in $selectedReleases) {
            $releaseProject = $selectedRelease.Definition
            $archivePath = $selectedRelease.Archive
            $zip = [System.IO.Compression.ZipFile]::OpenRead($archivePath)
            try {
                foreach ($release in $releaseProject.Components) {
                    $releaseFrameworkFolder = Get-ReleaseFrameworkFolder -Component $release -TargetFramework $targetFramework
                    $prefix = "$($release.Folder)/$releaseFrameworkFolder/"
                    $componentEntries = @($zip.Entries | Where-Object {
                        $_.FullName.StartsWith($prefix, [System.StringComparison]::OrdinalIgnoreCase) -and
                        -not $_.FullName.EndsWith('/')
                    })
                    $executableEntries = @($componentEntries | Where-Object { [System.IO.Path]::GetExtension($_.FullName) -ieq '.exe' })
                    $entries = @($componentEntries | Where-Object {
                        [System.IO.Path]::GetExtension($_.FullName) -ieq '.exe' -or
                        $_.Name -like '*.deps.json' -or
                        $_.Name -like '*.runtimeconfig.json'
                    })

                    if ($targetFramework -ne 'net472') {
                        $managedExeNames = @($executableEntries | ForEach-Object { [System.IO.Path]::ChangeExtension($_.Name, '.dll') })
                        $entries += @($componentEntries | Where-Object {
                            [System.IO.Path]::GetExtension($_.FullName) -ieq '.dll' -and $_.Name -in $managedExeNames
                        })
                    }

                    $assemblyFileName = Get-ReleaseAssemblyFileName -ExpectedExecutable $release.Expected -TargetFramework $targetFramework
                    $expectedPath = "$prefix$assemblyFileName"
                    if (-not ($componentEntries | Where-Object { $_.FullName -ieq $expectedPath })) {
                        throw "Expected managed assembly '$expectedPath' was not found in '$archivePath'."
                    }

                    foreach ($entry in $entries) {
                        $fileName = [System.IO.Path]::GetFileName($entry.FullName)
                        $destination = Join-Path $frameworkOutputDirectory $fileName
                        $stream = $entry.Open()
                        $memory = New-Object System.IO.MemoryStream
                        try {
                            $stream.CopyTo($memory)
                            $bytes = $memory.ToArray()
                        }
                        finally {
                            $stream.Dispose()
                            $memory.Dispose()
                        }

                        $hash = [Convert]::ToBase64String($sha256.ComputeHash($bytes))
                        if ($assets.ContainsKey($fileName)) {
                            if ($assets[$fileName].Hash -eq $hash) {
                                continue
                            }

                            throw "Conflicting binary '$fileName' found in '$archivePath' ($($entry.FullName)); refusing to choose silently."
                        }

                        [System.IO.File]::WriteAllBytes($destination, $bytes)
                        $assets[$fileName] = @{ Hash = $hash; Source = $archivePath; Entry = $entry.FullName }
                    }
                }
            }
            finally {
                $zip.Dispose()
            }
        }
    }
    finally {
        $sha256.Dispose()
    }

    $manifest = [ordered]@{
        targetFramework = $targetFramework
        generatedUtc = [DateTime]::UtcNow.ToString('o')
        sourceArchives = @($selectedReleases.Archive | Sort-Object -Unique)
        files = @($assets.GetEnumerator() | Sort-Object Name | ForEach-Object {
            [ordered]@{
                file = $_.Key
                sourceArchive = $_.Value.Source
                sourceEntry = $_.Value.Entry
                sha256 = [BitConverter]::ToString([Convert]::FromBase64String($_.Value.Hash)).Replace('-', '')
            }
        })
    }

    $manifestPath = Join-Path $frameworkOutputDirectory 'manifest.json'
    $manifest | ConvertTo-Json -Depth 5 | Set-Content -Path $manifestPath -Encoding UTF8
    Write-Host "Staged $($assets.Count) binaries for $targetFramework in '$frameworkOutputDirectory'."
}
