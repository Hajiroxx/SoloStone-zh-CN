param([Parameter(Mandatory)][string]$Dll,[string]$Client)
$ErrorActionPreference='Stop'
if($Client) {
 $unity=Join-Path $Client 'Hearthstone_Data/Managed/UnityEngine.CoreModule.dll'
 if(Test-Path $unity){[void][Reflection.Assembly]::LoadFrom((Resolve-Path $unity).Path)}
}
$asm=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Resolve-Path $Dll)))
$flags=[Reflection.BindingFlags]'Public,NonPublic,Static,Instance'
function Check-Text($actual,$expected) { if($actual -cne $expected){throw "Expected [$expected], got [$actual]"} }
function Read-Resource($name) {
 $reader=[IO.StreamReader]::new($asm.GetManifestResourceStream("SoloStone.$name.json"))
 try{return ($reader.ReadToEnd()|ConvertFrom-Json -AsHashtable)} finally {$reader.Dispose()}
}
$rank=$asm.GetType('LocalLadderMilestones').GetMethod('DisplayName',$flags)
@{'floor:bronze-5'='青铜 5';'floor:silver-10'='白银';'floor:gold-5'='黄金 5';'floor:platinum-10'='白金';'floor:diamond-5'='钻石 5';'legend'='传说';'legend:1'='传说第1名';'legend:top-100'='传说前100名';'wild-90'='狂野·白金';'classic-legend'='经典传说';'floor:unknown-5'='floor:unknown-5'}.GetEnumerator()|ForEach-Object {Check-Text ($rank.Invoke($null,@($_.Key))) $_.Value}
$rewardType=$asm.GetType('LocalTierReward')
$reward=[Activator]::CreateInstance($rewardType)
$reward.MilestoneId='floor:platinum-10'
$reward.OpponentName='DustBunny'
foreach($s in 'Token LEGENDARY','Challengers SnackTime','Challengers CaptainBrine','Challengers GraveShift'){
 $g=[Activator]::CreateInstance($asm.GetType('LocalTierGrant'))
 $g.Kind=$s.Split(' ')[0];$g.Ref=$s.Split(' ')[1];$g.Count=1
 $reward.Grants.Add($g)
}
$rewards=[Array]::CreateInstance($rewardType,1);$rewards.SetValue($reward,0)
$build=$asm.GetType('LocalTierRewardPlan').GetMethod('Build',$flags)
$obj=$build.Invoke($null,@($rewards,$null,[Func[int,bool]]{param($id) $true},$null))[0]
function Field-Text($obj,$field){$obj.GetType().GetField($field,$flags).GetValue($obj)}
Check-Text (Field-Text $obj 'Title') '白金'
Check-Text (Field-Text $obj 'Subtitle') '你击败了 DustBunny'
Check-Text ((Field-Text $obj 'Captions') -join '|') '可制作任意1张传说卡牌|新挑战者：SnackTime、CaptainBrine、GraveShift'
if($Client){
 $banner=$asm.GetType('NativeTierRewardCaption',$true).GetMethod('BannerLine',$flags).Invoke($null,@($obj))
 Check-Text $banner "你击败了 DustBunny`n可制作任意1张传说卡牌`n新挑战者：SnackTime、CaptainBrine、GraveShift"
 Write-Output "白金！`n$banner"
}
$lookup=$asm.GetType('ZhCardNames').GetMethod('Get',$flags)
Check-Text ($lookup.Invoke($null,@('AT_001','Flame Lance'))) '炎枪术'
Check-Text ($lookup.Invoke($null,@('AT_001','客户端译名'))) '客户端译名'
Check-Text ($lookup.Invoke($null,@('MISSING', $null))) 'MISSING'
Check-Text ($lookup.Invoke($null,@('MISSING','Sample'))) 'Sample'
foreach($n in 'Tombs.boss-decks','Tombs.loot-bundles'){
 $rows=Read-Resource $n
 Check-Text $rows.Count $(if($n -eq 'Tombs.boss-decks'){78}else{88})
 foreach($item in $rows){if ($item.name -notmatch '[一-龥]'){throw $item.id}}
}
$recipes=(Read-Resource 'Shop.recipes-v1').recipes
Check-Text $recipes.Count 141
$wrap=$asm.GetType('NativeRecipeGuideText').GetMethod('Wrap',$flags)
foreach($r in $recipes){
 $ids=@($r.cards.id)+@($r.sideboards.cards.id)
 foreach($id in $r.guide.keepCards+$r.guide.strategyCards){if($id -notin $ids){throw "$($r.id): $id"}}
 foreach($text in $r.guide.mulligan,$r.guide.strategy){
  $lines=$wrap.Invoke($null,@($text))
  if($lines.Count -gt 4 -or ($lines -join '') -cne $text -or $lines.Where({$_.Length -gt 24}).Count){throw "Wrap: $($r.id)"}
 }
}
Write-Output 'PASS rank, rewards, fallback names, 166 tomb titles, 141 recipes and 282 guide pages'
