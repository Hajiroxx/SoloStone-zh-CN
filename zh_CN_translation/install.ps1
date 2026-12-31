param([switch]$Restore,[switch]$DryRun,[switch]$IncludeLauncher,[switch]$Repair,[string]$Root="$env:LOCALAPPDATA/SoloStone")
$ErrorActionPreference = 'Stop'
function HashFile($path) { (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash }
try {
    if($Restore -and $Repair){throw '不能同时选择修复和还原。'}
    $install = Join-Path $root 'install.json'
    $payload = Join-Path $root 'app\payload.json'
    $info = Get-Content -LiteralPath $install -Raw -Encoding UTF8 | ConvertFrom-Json
    if ($info.releaseVersion -ne '0.8.1') { throw '仅支持 SoloStone 0.8.1，请核对启动器版本。' }
    if (Get-Process -Name Hearthstone,SoloStone -ErrorAction SilentlyContinue) { throw '请先退出游戏和 SoloStone 启动器，再试一次。' }
    $client = $info.clientPath
    $key = 'BepInEx/plugins/SoloStone.Plugin.dll'
    $files = @("$client/$key","$root/app/payload/$key",$install,$payload)
    $official = '64390D7ABA3DFDBD6EF84E2FA726C27DAE5BB20C8102080EFE9FA408763403F0'
    $patch = 'B93D2D1B1B5C7D251C10545166F673435AF46A24E5F0FFDA34AABB5486A2683C'
    $old = $info.payload.pluginSha256
    $known = @($official,$patch,'E006503DD0ADFDA92D53F7E8B778CAD8CAB4C5498ED282DF2E092B9F225EC6F4','FCD6EE29460223FF29EF0F759AE382EBC39C9988DE1C534B90A7FF8C472AEAC8')
    if ($old -notin $known) {
        throw '检测到未知插件版本，为避免覆盖其他修改，已停止。'
    }
    $backup = "$root/backups/zh-CN-0.8.1"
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
    $status=if($old -eq $official){'官方原版'}elseif($old -eq $patch){'v0.8.2'}else{'旧版汉化'}
    Write-Host "SoloStone $($info.releaseVersion) · 游戏插件 $status"
    $before=@()
    foreach($n in 0,1){
        $hash=HashFile $files[$n]
        if($hash -notin $known){throw '发现其他插件或损坏文件，已停止。请先用原补丁还原。'}
        $before+=$hash
    }
    $consistent=$true
    try { Test-Installation $old } catch {
        if(!$Repair){throw '游戏插件与清单不一致。可用菜单的“修复”检查是否能安全恢复。'}
        foreach ($n in 0,1) {
            $json=[IO.File]::ReadAllText($files[$n+2])
            $data=$json | ConvertFrom-Json
            if($n -eq 0){$data=$data.payload}
            if ($data.pluginSha256 -cne $old -or $data.files.$key -cne $old -or [regex]::Matches($json,$old).Count -ne 2) {
                throw '两份清单不匹配，已停止。请还原原版后重试。'
            }
        }
        $consistent=$false
    }
    function Invoke-LauncherStep {
        if ($IncludeLauncher) { & "$PSScriptRoot/launcher.ps1" -Root $root -Restore:$Restore -DryRun:$DryRun }
    }
    if($DryRun -and !$Restore -and (HashFile $source) -ne $patch){throw '安装包插件校验失败。'}
    if ($old -eq $target -and $consistent) { Invoke-LauncherStep; Write-Host '插件和两份清单校验通过，已是目标版本。'; return }
    if ($Restore -and !(Test-Path -LiteralPath $original)) { throw '未找到一键安装时的原版备份。手动安装的用户请用自己的备份还原。' }
    if ((HashFile $source) -ne $target) { throw '插件校验失败，请检查解压的文件或备份。' }
    if ((Test-Path -LiteralPath $original) -and (HashFile $original) -ne $official) { throw '原版备份校验失败。' }
    if (!(Test-Path -LiteralPath $original) -and $official -notin $before) { throw '缺少官方插件备份，无法保证还原。请先还原原版。' }
    if ($DryRun) { Invoke-LauncherStep; Write-Host '检查通过，未写入游戏目录。'; return }
    $snapshot = "$backup/$([guid]::NewGuid())"
    [IO.Directory]::CreateDirectory($snapshot) | Out-Null
    $names = 'client.dll','payload.dll','install.json','payload.json'
    foreach ($j in 0..3) {
        $copy = "$snapshot/$($names[$j])"
        [IO.File]::Copy($files[$j],$copy)
        if ((HashFile $copy) -ne (HashFile $files[$j])) { throw '备份校验失败。' }
    }
    Write-Host "本次备份位于 $snapshot"
    if (!(Test-Path -LiteralPath $original)) { [IO.File]::Copy($files[$([array]::IndexOf($before,$official))],$original) }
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
        Invoke-LauncherStep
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
    # Prune only completed v0.8.2 snapshots. Original backups and old/manual folders are never candidates.
    try {
        [IO.File]::WriteAllText("$snapshot/completed-082.txt",$target)
        $parent=Get-Item -LiteralPath $backup
        if(-not ($parent.Attributes -band [IO.FileAttributes]::ReparsePoint)){
            $snapshots=Get-ChildItem -LiteralPath $backup -Directory | Where-Object {
                $_.Name -match '^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$' -and
                !($_.Attributes -band [IO.FileAttributes]::ReparsePoint) -and
                (Test-Path -LiteralPath (Join-Path $_.FullName 'completed-082.txt') -PathType Leaf)
            } | Sort-Object LastWriteTimeUtc -Descending
            foreach($dir in ($snapshots|Select-Object -Skip 3)){
                $items=@(Get-ChildItem -LiteralPath $dir.FullName -Force)
                if($items.Count -ne 5 -or @($items|Where-Object {$_.PSIsContainer -or $_.Name -notin ($names+'completed-082.txt') -or ($_.Attributes -band [IO.FileAttributes]::ReparsePoint)}).Count){continue}
                foreach($item in $items){[IO.File]::Delete($item.FullName)}
                [IO.Directory]::Delete($dir.FullName)
            }
        }
    } catch {Write-Warning '安装已完成，未能清理旧快照。'}
    if ($Restore) { Write-Host '已还原官方插件。' }
    else { Write-Host '汉化安装成功，请从 SoloStone 启动器进入游戏。' }
    if(!$DryRun){try{Add-Content -LiteralPath "$backup/actions.log" -Encoding UTF8 -Value "$(Get-Date -Format s) restore=$Restore launcher=$IncludeLauncher $old -> $target $snapshot"}catch{Write-Warning '无法写入操作日志。'}}
} catch { throw }
