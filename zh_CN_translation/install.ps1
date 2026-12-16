param([switch]$Restore)
$ErrorActionPreference = 'Stop'
function HashFile($path) { (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash }
try {
    $root = Join-Path $env:LOCALAPPDATA 'SoloStone'
    $install = Join-Path $root 'install.json'
    $payload = Join-Path $root 'app\payload.json'
    $info = Get-Content -LiteralPath $install -Raw -Encoding UTF8 | ConvertFrom-Json
    if ($info.releaseVersion -ne '0.7.0') { throw '仅支持 SoloStone 0.7.0，请核对启动器版本。' }
    if (Get-Process -Name Hearthstone,SoloStone -ErrorAction SilentlyContinue) { throw '请先退出游戏和 SoloStone 启动器，再试一次。' }
    $client = $info.clientPath
    $key = 'BepInEx/plugins/SoloStone.Plugin.dll'
    $files = @("$client/$key","$root/app/payload/$key",$install,$payload)
    $official = 'AFC1E55089857594E43622F069419BD0DA544AA5BE3EE65F16454BC57FF6E172'
    $patch = '787A02D0255418B2691DFA46F9DBD404A252331F9428EF59C5B0C2A9479D7890'
    $old = $info.payload.pluginSha256
    if ($old -notin @($official,$patch,'252E9E1BAFB0B89EDF168A3AB52133D9FC26EF7B3F5E84669DC4B91A68A8CF9A','C059A36233EE0F34556D7909AEA96F58562AD7D85A178646299F69C48F3E6BDF')) {
        throw '检测到未知插件版本，为避免覆盖其他修改，已停止。'
    }
    $backup = "$root/backups/zh-CN-0.7.0"
    $original = "$backup/original.dll"
    $source = Join-Path (Split-Path $PSScriptRoot) 'SoloStone.Plugin.dll'
    $target = $patch
    if ($Restore) { $source = $original; $target = $official }
    function Test-Installation($expected) {
        foreach ($index in 0,1) {
            $text = [IO.File]::ReadAllText($files[$index+2])
            $manifest = $text | ConvertFrom-Json
            if ($index -eq 0) { $manifest = $manifest.payload }
            if ((HashFile $files[$index]) -ne $expected -or $manifest.pluginSha256 -ne $expected -or
                $manifest.files.$key -ne $expected -or [regex]::Matches($text,$expected).Count -ne 2) {
                throw '插件和清单不一致，请先用启动器修复安装。'
            }
        }
    }
    Test-Installation $old
    if ($old -eq $target) { Write-Host '当前已是目标版本，无需重复操作。'; exit 0 }
    if ($Restore -and !(Test-Path -LiteralPath $original)) { throw '未找到一键安装时的原版备份。手动安装的用户请用自己的备份还原。' }
    if ((HashFile $source) -ne $target) { throw '插件校验失败，请检查解压的文件或备份。' }
    $snapshot = "$backup/$([guid]::NewGuid())"
    [IO.Directory]::CreateDirectory($snapshot) | Out-Null
    $names = 'client.dll','payload.dll','install.json','payload.json'
    foreach ($j in 0..3) {
        $copy = "$snapshot/$($names[$j])"
        [IO.File]::Copy($files[$j],$copy)
        if ((HashFile $copy) -ne (HashFile $files[$j])) { throw '备份校验失败。' }
    }
    Write-Host "本次备份位于 $snapshot"
    if ($old -eq $official -and !(Test-Path -LiteralPath $original)) { [IO.File]::Copy($files[0],$original) }
    if ((Test-Path -LiteralPath $original) -and (HashFile $original) -ne $official) { throw '原版备份校验失败。' }
    $changed = @()
    try {
        foreach ($j in 0..3) {
            $dest = $files[$j]
            $tmp = "$dest.$([guid]::NewGuid()).tmp"
            try {
                if ($j -lt 2) { [IO.File]::Copy($source,$tmp) }
                else { [IO.File]::WriteAllText($tmp,[IO.File]::ReadAllText($dest).Replace($old,$target)) }
                [IO.File]::Replace($tmp,$dest,"$tmp.bak")
                $changed += $j
                [IO.File]::Delete("$tmp.bak")
            } finally { if ([IO.File]::Exists($tmp)) { [IO.File]::Delete($tmp) } }
        }
        Test-Installation $target
    } catch {
        $reason = $_.Exception.Message
        $failed = @()
        foreach ($j in $changed) {
            try { [IO.File]::Copy("$snapshot/$($names[$j])",$files[$j],$true) }
            catch { $failed += $files[$j] }
        }
        if ($failed.Count) { throw "请从 $snapshot 手动恢复以下文件 $failed" }
        throw "操作未完成，已撤销改动。$reason"
    }
    if ($Restore) { Write-Host '已还原官方插件。' }
    else { Write-Host '汉化安装成功，请从 SoloStone 启动器进入游戏。' }
} catch { Write-Host $_.Exception.Message -ForegroundColor Red; exit 1 }
