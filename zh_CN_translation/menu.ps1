param([string]$Root="$env:LOCALAPPDATA/SoloStone")
$ErrorActionPreference='Stop'
$base=Split-Path $PSScriptRoot
$dir=Join-Path $Root 'backups/zh-CN-0.8.1'
function Read-Status($path,$origin,$latest,$old){
    if(!(Test-Path -LiteralPath $path -PathType Leaf)){return '未找到'}
    $hash=(Get-FileHash -LiteralPath $path).Hash
    if($hash -eq $origin){return '官方原版'}
    if($hash -eq $latest){return 'v0.8.2'}
    if($hash -eq $old){return 'v0.8.1'}
    return '其他版本，请先检查'
}
while($true){
 Write-Host "`nSoloStone 简体中文补丁 v0.8.2 · Hajiroxx" -ForegroundColor Cyan
 try{
  $info=Get-Content -LiteralPath "$Root/install.json" -Encoding UTF8 -Raw|ConvertFrom-Json
  $game=Read-Status "$($info.clientPath)/BepInEx/plugins/SoloStone.Plugin.dll" '64390D7ABA3DFDBD6EF84E2FA726C27DAE5BB20C8102080EFE9FA408763403F0' (Get-FileHash "$base/SoloStone.Plugin.dll").Hash 'E006503DD0ADFDA92D53F7E8B778CAD8CAB4C5498ED282DF2E092B9F225EC6F4'
  $launcher=Read-Status "$Root/app/SoloStone.exe" '08725EB1BBF028169F859D057316327EADDC866231597379E0E3AB57B96C2B48' '6CB787157A1E57E6FB2229037C2596E5E38808722785C45145F3C0DED948C8CF' '97841BA682917DA4AFAB822A1B424469276941B9FC2321D6CC38CB73632EC51F'
  Write-Host "游戏 $($info.releaseVersion)  |  插件 $game  |  启动器 $launcher"
 }catch{Write-Warning '无法读取完整安装信息。请先安装并启动一次官方 SoloStone 0.8.1。'}
 Write-Host @"
 1  安装或升级游戏和启动器       2  仅安装游戏汉化
 3  仅安装启动器汉化             4  安装前检查（只读）
 5  修复已识别的游戏插件副本     6  还原游戏和启动器
 7  查看备份和操作记录           8  查看更新说明
 9  仅还原启动器                 0  退出
"@
 $choice=Read-Host '请选择'
 if($null -eq $choice){return}
 try {
  switch($choice){
   '0' {return}
   '1' {& "$PSScriptRoot/install.ps1" -Root $Root -IncludeLauncher}
   '2' {& "$PSScriptRoot/install.ps1" -Root $Root}
   '3' {& "$PSScriptRoot/launcher.ps1" -Root $Root}
   '4' {& "$PSScriptRoot/install.ps1" -Root $Root -DryRun -IncludeLauncher}
   '5' {& "$PSScriptRoot/install.ps1" -Root $Root -Repair}
   '6' {& "$PSScriptRoot/install.ps1" -Root $Root -Restore -IncludeLauncher}
   '7' {Write-Host $dir
        if(Test-Path $dir){Get-ChildItem -LiteralPath $dir|Format-Table Name,LastWriteTime
          if(Test-Path "$dir/actions.log"){Get-Content "$dir/actions.log" -Tail 5 -Encoding UTF8}}
        else {Write-Host '当前没有自动备份。'}}
   '8' {Get-Content -LiteralPath "$base/CHANGELOG.md" -Encoding UTF8}
   '9' {& "$PSScriptRoot/launcher.ps1" -Root $Root -Restore}
   default {Write-Host '请输入菜单中的数字。'}
  }
 }catch{Write-Host $_.Exception.Message -ForegroundColor Red}
}
