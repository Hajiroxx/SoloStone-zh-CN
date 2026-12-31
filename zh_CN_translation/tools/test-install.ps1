param([Parameter(Mandatory)][string]$Official,[Parameter(Mandatory)][string]$Folder,[string]$Package=(Split-Path (Split-Path $PSScriptRoot)))
$ErrorActionPreference="Stop"
$root=Join-Path ([IO.Path]::GetFullPath($Folder)) ([guid]::NewGuid().ToString())
$client=Join-Path $root '模拟客户端'
$key='BepInEx/plugins/SoloStone.Plugin.dll'
$plugin="$client/$key"
$copy="$root/app/payload/$key"
$exe="$root/app/SoloStone.exe"
$original=(Get-FileHash "$Official/SoloStone.Plugin.dll").Hash
$patched=(Get-FileHash "$Package/SoloStone.Plugin.dll").Hash
function Confirm-Hash($path,$hash){ if((Get-FileHash $path).Hash -ne $hash){throw "Hash mismatch: $path"} }
function Invoke-Check([string[]]$Flags,[switch]$Fail){
    $result=& powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$Package/zh_CN_translation/install.ps1" -Root $root @Flags 2>&1
    if(($LASTEXITCODE -ne 0) -ne [bool]$Fail){throw "Unexpected result $Flags $result"}
}
New-Item -ItemType Directory -Path "$client/BepInEx/plugins","$root/app/payload/BepInEx/plugins","$root/app/payload/BepInEx/core" | Out-Null
Copy-Item "$Official/Mono.Cecil.dll" "$root/app/payload/BepInEx/core"
Copy-Item "$Official/SoloStone.exe" $exe
Copy-Item "$Official/SoloStone.Plugin.dll" $plugin
Copy-Item "$Official/SoloStone.Plugin.dll" $copy
$manifest=@{pluginSha256=$original;files=@{$key=$original}}
$info=@{releaseVersion='0.8.1';clientPath=$client;payload=$manifest}
$info|ConvertTo-Json -Depth 5|Set-Content "$root/install.json" -Encoding utf8
$manifest|ConvertTo-Json -Depth 5|Set-Content "$root/app/payload.json" -Encoding utf8
Invoke-Check -Flags @('-DryRun','-IncludeLauncher')
if(Test-Path "$root/backups"){throw 'Dry run wrote backups'}
Confirm-Hash $plugin $original
Invoke-Check -Flags @('-IncludeLauncher')
Confirm-Hash $plugin $patched
Confirm-Hash $copy $patched
Confirm-Hash $exe '6CB787157A1E57E6FB2229037C2596E5E38808722785C45145F3C0DED948C8CF'
Invoke-Check -Flags @('-IncludeLauncher')
Copy-Item "$Official/SoloStone.Plugin.dll" $copy -Force
Invoke-Check -Flags @('-DryRun') -Fail
Invoke-Check -Flags @('-Repair')
Confirm-Hash $copy $patched
Invoke-Check -Flags @('-Restore','-IncludeLauncher')
Confirm-Hash $plugin $original
Confirm-Hash $exe (Get-FileHash "$Official/SoloStone.exe").Hash
[IO.File]::WriteAllText($exe,'unknown')
Invoke-Check -Flags @('-IncludeLauncher') -Fail
Confirm-Hash $plugin $original
Confirm-Hash $copy $original
if((Get-Content "$root/install.json" -Raw | ConvertFrom-Json).payload.pluginSha256 -ne $original){throw 'Manifest rollback failed'}
Copy-Item "$Official/SoloStone.exe" $exe -Force
Invoke-Check -Flags @()
Invoke-Check -Flags @('-Restore')
$backups="$root/backups/zh-CN-0.8.1"
if(@(Get-ChildItem "$backups/*/completed-082.txt").Count -ne 3){throw 'Snapshot rotation failed'}
Confirm-Hash "$backups/original.dll" $original
[IO.File]::WriteAllText($copy,'unknown')
Invoke-Check -Flags @('-Repair') -Fail
Confirm-Hash $plugin $original
Write-Output 'PASS dry run, combined install, idempotence, repair, restore, rollback, snapshot rotation and unknown plugin refusal'

