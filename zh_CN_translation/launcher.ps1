param([switch]$Restore,[switch]$DryRun,[string]$Root="$env:LOCALAPPDATA/SoloStone")
$ErrorActionPreference='Stop'
$exe="$Root/app/SoloStone.exe"
$backup="$Root/backups/zh-CN-0.8.1/launcher.exe"
$lib="$Root/app/payload/BepInEx/core/Mono.Cecil.dll"
$official='08725EB1BBF028169F859D057316327EADDC866231597379E0E3AB57B96C2B48'
function FileHash($path){ (Get-FileHash -LiteralPath $path).Hash }
if(Get-Process SoloStone,Hearthstone -ErrorAction SilentlyContinue){throw '请先退出 SoloStone 和炉石传说。'}
$original=$exe
if((FileHash $exe) -ne $official){ $original=$backup }
if((FileHash $original) -ne $official -or (FileHash $lib) -ne '7AE470288FFF4A402899C254D0A76CEFEF55877F5C54F96E83C797CC5BB6E2F6'){throw '仅支持官方 0.8.1 文件。'}
Add-Type -Path $lib
$labels=@{
'Back up saves…'='备份存档…'
'Back up saves'='备份存档'
'Restore saves…'='恢复存档…'
'Restore saves'='恢复存档'
'Backing up your saves…'='正在备份存档…'
'Restoring your saves…'='正在恢复存档…'
'Restoring this backup will replace your current saves and SoloStone settings. SoloStone will keep the replaced saves and settings in a separate folder next to the backups.'='恢复此备份会替换当前存档和 SoloStone 设置。原存档和设置将另存到备份旁的独立文件夹。'
'Restoring this profile will replace your current saves. SoloStone will keep your replaced saves in a separate folder next to the backups.'='恢复此档案会替换当前存档。原存档将另存到备份旁的独立文件夹。'
'SoloStone save backup (*.zip)|*.zip'='SoloStone 存档备份 (*.zip)|*.zip'
'SoloStone backups and saves (*.zip;*.xml)|*.zip;*.xml|SoloStone save backup (*.zip)|*.zip|SoloStone profile (*.xml)|*.xml'='SoloStone 备份和存档 (*.zip;*.xml)|*.zip;*.xml|SoloStone 存档备份 (*.zip)|*.zip|SoloStone 玩家档案 (*.xml)|*.xml'
'Your saves were already backed up for this update.'='本次更新前已备份存档。'
'Checking Windows Firewall…'='正在检查 Windows 防火墙…'
'Checking AppContainer protection…'='正在检查 AppContainer 保护…'
'Windows Firewall protection verified.'='已确认 Windows 防火墙保护生效。'
'AppContainer is ready. Opening Hearthstone.exe directly skips AppContainer. Existing firewall rules stay in place.'='AppContainer 已就绪。直接运行 Hearthstone.exe 会绕过 AppContainer，现有防火墙规则仍然生效。'
'AppContainer is ready. Always start the game through SoloStone.'='AppContainer 已就绪。请始终通过 SoloStone 启动游戏。'
'Checking AppContainer protection.'='正在检查 AppContainer 保护。'
'Windows will ask for permission…'='Windows 将请求管理员授权…'
'The internet block is in place again.'='已恢复网络阻止规则。'
'Browse…'='浏览…'
'Check again'='重新检查'
'Cancel'='取消'
'Choose the folder where Hearthstone is installed. SoloStone only reads it.'='请选择炉石传说安装目录。SoloStone 只会读取此目录。'
'I understand. Continue with this client anyway.'='我已了解风险，仍要使用此客户端。'
'Recopy same build…'='重新复制当前版本…'
'Recopy without rollback'='重新复制（无法回退）'
'Update SoloStone and client copy'='更新 SoloStone 和客户端副本'
'Update client copy'='更新客户端副本'
'Upgrade without rollback'='更新（无法回退）'
'Checking Hearthstone folder and disk space…'='正在检查炉石传说目录和磁盘空间…'
'Update Hearthstone in Battle.net, quit Battle.net, then check your folder.'='请在战网中更新炉石传说，退出战网后重新检查目录。'
' needs a new Hearthstone copy. Update Hearthstone in Battle.net, quit Battle.net, then check its folder.'=' 需要新的炉石传说副本。请在战网中更新游戏，退出战网后重新检查目录。'
'Ready to update your offline copy to Hearthstone '='准备将离线副本更新至炉石传说 '
'Both copies use Hearthstone '='原客户端和离线副本的版本均为 '
'. Update Hearthstone in Battle.net first for a newer version. Recopy only for repair or a language change. '='。如需升级，请先在战网中更新炉石传说。仅在修复游戏或更改语言时才需要重新复制。'
'Not enough free space to keep a rollback backup: free up '='磁盘空间不足，无法保留回退备份。请腾出 '
' and click Check again to keep rollback available, or choose "'=' 后点击“重新检查”以保留备份，或选择“'
'".'='”。'
'Your current '='系统会保留当前 '
' copy will be kept as a rollback backup. Saves stay untouched.'=' 版本的副本以便回退。存档不受影响。'
'The build is unchanged. Recopy the entire client for repair or language changes? Any previous rollback copy will be replaced.'='版本相同。是否重新复制整个客户端以修复游戏或更改语言？此操作将覆盖之前的回退备份。'
"`r`nThe current copy cannot be kept for rollback."="`r`n无法保留当前副本用于回退。"
'Updating your client copy…'='正在更新客户端副本…'
'Preparing the SoloStone and client update…'='正在准备更新 SoloStone 和客户端…'
'Client copy updated to Hearthstone '='客户端副本已更新至炉石传说 '
'. Previous '='。已保留旧版 '
' copy kept for rollback.'=' 副本以便回退。'
'. Saves were kept untouched.'='。存档不受影响。'
'Client upgrade was cancelled. Your installation and saves were kept.'='已取消客户端更新。现有安装和存档均已保留。'
'Client and SoloStone update cancelled.'='已取消客户端和 SoloStone 更新。'
'Roll back'='回退'
'Restore backup'='恢复备份'
'Delete backup copy'='删除备份副本'
'Delete backup copy (frees ~'='删除备份副本 (可释放约 '
'Rolling back…'='正在回退…'
'Deleting previous client backup copy…'='正在删除旧版客户端备份…'
'Play'='开始游戏'
'Latest client we tested with: '='已测试的最新客户端版本：'
'Your client: '='当前客户端版本：'
'SoloStone: '='SoloStone 版本：'
'SoloStone is up to date.'='SoloStone 已是最新版本。'
'Starting SoloStone…'='正在启动 SoloStone…'
'Offline protection: AppContainer (Beta). Opening Hearthstone.exe directly skips AppContainer. Existing firewall rules stay in place.'='离线保护：AppContainer（测试版）。直接运行 Hearthstone.exe 会绕过 AppContainer，现有防火墙规则仍然生效。'
'Offline protection: Windows Firewall. AppContainer needs no admin prompt and only protects games started through SoloStone.'='离线保护：Windows 防火墙。AppContainer 无需管理员授权，仅保护通过 SoloStone 启动的游戏。'
'Use Windows Firewall'='使用 Windows 防火墙'
'Use AppContainer (Beta)'='使用 AppContainer（测试版）'
'Check for updates'='检查更新'
'Checking for updates…'='正在检查更新…'
'Uninstall…'='卸载…'
'Update client copy…'='更新客户端副本…'
'This client works with SoloStone.'='当前客户端与 SoloStone 兼容。'
'Unofficial fan project, not affiliated with Blizzard. Offline only; use at your own risk.'='本项目由玩家制作，与暴雪无关。仅供离线使用，风险自负。'
'Repair firewall'='修复防火墙'
'Open log'='打开日志'
'Install this update'='安装此更新'
'Later'='稍后'
'Skip this version'='跳过此版本'
'Keep SoloStone'='保留 SoloStone'
'Uninstall'='卸载'
'Also delete my saves. This cannot be undone.'='同时删除我的存档。此操作无法撤销。'
'Remove SoloStone and its copy of Hearthstone? Your own Hearthstone is not touched. Saves are kept unless you choose to delete them.'='确定卸载 SoloStone 并删除炉石传说副本吗？原游戏不受影响，默认保留存档。'
' Everything in '=' 将删除文件夹 '
' is deleted, including anything you added there. Move your own files out first.'=' 内的全部内容，包括你自行添加的文件。请先移走个人文件。'
}
$extra = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'launcher-zh.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$uiTypes = @('ClientUpgrade','LaunchStop','ConfigRepair','Ui','SingleInstance','GuiHost','HearthstoneDiscovery','LauncherForm','LauncherModel','LauncherRunner','FirewallCancelledException','Messages','Texts','WindowsWizardOps','WindowsLauncherOps','WizardForm','WizardModel','WizardRunner','TargetCheck','ProgressWindow','UpdateClient','Saves','Backups')
$uiText = [Collections.Generic.Dictionary[string,string]]::new([StringComparer]::Ordinal)
foreach ($prop in $extra.PSObject.Properties) { $uiText[$prop.Name] = $prop.Value }
function TranslateModule($module,$map){
 foreach($type in $module.GetTypes()){
  foreach($method in $type.Methods){
   if(!$method.HasBody){continue}
   foreach($i in $method.Body.Instructions){
    if($i.Operand -is [string] -and $i.Operand -eq '".' -and $method.Name -ne 'get_UpgradeStatusText'){continue}
    if($i.OpCode.Name -ne 'ldstr'){continue}
    if ($type.Name -in $uiTypes -and $uiText.ContainsKey($i.Operand) -and
        ($i.Operand -notin @(' to ','client','unknown') -or $type.Name -in @('Texts','LauncherModel'))) {
     $i.Operand=$uiText[$i.Operand]
    } elseif ($map.ContainsKey($i.Operand)) {
     $i.Operand=$map[$i.Operand]
     $seen[$i.Operand]=$true
    }
   }
  }
 }
}
$tmp=if($DryRun){Join-Path ([IO.Path]::GetTempPath()) ("launcher-"+[guid]::NewGuid()+".tmp")}else{"$exe.$([guid]::NewGuid()).tmp"}
try {
 $seen=@{}
 $module=[Mono.Cecil.ModuleDefinition]::ReadModule($original)
 try {TranslateModule $module $labels; $module.Write($tmp)} finally {$module.Dispose()}
 $labels.Values | Where-Object {!$seen[$_]} | ForEach-Object {Write-Warning $_}
 $hash=FileHash $tmp
 if($hash -ne '6CB787157A1E57E6FB2229037C2596E5E38808722785C45145F3C0DED948C8CF'){throw '汉化结果校验失败。'}
 if((FileHash $exe) -notin @($official,$hash,'97841BA682917DA4AFAB822A1B424469276941B9FC2321D6CC38CB73632EC51F')){throw '启动器版本不匹配。'}
 if($DryRun){$status=if((FileHash $exe) -eq $official){"官方原版"}elseif((FileHash $exe) -eq $hash){"v0.8.2"}else{"旧版汉化"};Write-Host "启动器 $status · 校验通过";return}
 if($Restore){[IO.File]::Copy($original,$tmp,$true)}
 if((FileHash $tmp) -eq (FileHash $exe)){return}
 if(!$Restore){
  [IO.Directory]::CreateDirectory((Split-Path $backup)) | Out-Null
  if(!(Test-Path $backup)){[IO.File]::Copy($exe,$backup)}
  if((FileHash $backup) -ne $official){throw '备份校验失败。'}
 }
 [IO.File]::Replace($tmp,$exe,"$tmp.bak")
 try { [IO.File]::Delete("$tmp.bak") } catch { Write-Warning "已保留临时备份 $tmp.bak" }
 Write-Host "启动器操作已完成。"
} finally {if(Test-Path $tmp){[IO.File]::Delete($tmp)}}
