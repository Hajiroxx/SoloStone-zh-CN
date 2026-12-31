param([Parameter(Mandatory)][string]$Client,[Parameter(Mandatory)][string]$Upstream,[Parameter(Mandatory)][string]$Original)
$ErrorActionPreference='Stop'
$client=(Resolve-Path $Client).Path
$upstream=(Resolve-Path $Upstream).Path
$original=(Resolve-Path $Original).Path
if((Get-FileHash $original).Hash -ne '64390D7ABA3DFDBD6EF84E2FA726C27DAE5BB20C8102080EFE9FA408763403F0'){throw "Expected original Windows 0.8.1 plugin"}
$root=Join-Path $PSScriptRoot ("build/"+[guid]::NewGuid())
New-Item -ItemType Directory -Path "$root/res" -Force|Out-Null
foreach($kind in 'Npc','Shop','Ui'){
 $folder=if($kind -eq 'Ui'){'ui-strings'}else{$kind.ToLowerInvariant()}
 foreach($f in Get-ChildItem "$PSScriptRoot/data/$folder/*.json"){Copy-Item $f.FullName "$root/res/SoloStone.$kind.$($f.Name)"}
}
# Localize display fields without changing gameplay data or identifiers.
$displayText = @{
 'The Dalaran Heist'='达拉然大劫案'; 'Dalaran Bank'='达拉然银行'; 'The Violet Hold'='紫罗兰监狱'
 'Streets of Dalaran'='达拉然街道'; 'The Underbelly'='下水道'; 'Kirin Tor Citadel'='肯瑞托城堡'
 'Tombs of Terror'='古墓惊魂'; 'The Lost City'='失落之城'; 'Scorching Dunes'='灼热沙丘'
 'Tomb of the Watcher'='守望者之墓'; 'Halls of Origination'='起源大厅'; 'Sanctum of the Sun'='太阳圣殿'
 'The League of Explorers: Revived!'='探险者协会归来！'; 'Nefarian Rises!'='奈法利安的崛起！'
 'League of Explorers: Revived!'='探险者协会归来！'
 'Follow Elise across Uldum to reunite the League of Explorers and defeat Dark Pharaoh Tekahn.'='跟随伊莉斯穿越奥丹姆，召集探险者协会的伙伴，击败黑暗法老塔卡恒！'
 'Uldum Saved!'='奥丹姆得救了！'
 'Anduin'='安度因'; 'Morgl'='摩戈尔'; 'Dungeon Run'='地下城冒险'; 'Monster Hunt'='怪物狩猎'
}
$sourceAssembly=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes($original))
foreach($id in $sourceAssembly.GetManifestResourceNames() -match '^SoloStone\.(Runs|Coop)\.') {
 $reader=[IO.StreamReader]::new($sourceAssembly.GetManifestResourceStream($id))
 try { $raw=$reader.ReadToEnd() } finally { $reader.Dispose() }
 $localized=$raw -creplace '("(?:name|chooserTitle|chooserDescription|completeBanner)"\s*:\s*")([^"]+)"', {
  $label=$_.Groups[2].Value
  if($displayText.ContainsKey($label)){$_.Groups[1].Value+$displayText[$label]+'"'}else{$_.Value}
 }
 [IO.File]::WriteAllText("$root/res/$id",$localized)
}
$titles = Get-Content "$PSScriptRoot/data/tombs-zh.json" -Raw -Encoding UTF8 | ConvertFrom-Json -AsHashtable
$updated = 0
foreach ($id in 'SoloStone.Tombs.boss-decks.json','SoloStone.Tombs.loot-bundles.json') {
 $reader = [IO.StreamReader]::new($sourceAssembly.GetManifestResourceStream($id))
 try { $rows = $reader.ReadToEnd() | ConvertFrom-Json -AsHashtable } finally { $reader.Dispose() }
 foreach ($row in $rows) {
  if (!$titles.ContainsKey($row.id)) { throw "Missing tomb name: $($row.id)" }
  $row.name=$titles[$row.id]
  $updated++
 }
 [IO.File]::WriteAllText("$root/res/$id",(ConvertTo-Json -InputObject $rows -Depth 60 -Compress))
}
if ($updated -ne 166) {throw "Unexpected tomb record count: $updated"}
Copy-Item "$PSScriptRoot/data/card-names.tsv" "$root/res/SoloStone.ZhNames.tsv"
$src=@(foreach($f in Get-ChildItem "$upstream/plugin" -Recurse -Filter *.cs){
 $rel=[IO.Path]::GetRelativePath("$upstream/plugin",$f.FullName)
 if($rel -match '^(obj|bin)[\\/]'){continue}
 $overlay="$PSScriptRoot/plugin/$rel"
 if(Test-Path $overlay){$overlay}else{$f.FullName}
})+"$PSScriptRoot/ZhCardNames.cs"+"$upstream/installer/SoloStone.Launcher/Core.cs"+"$upstream/installer/SoloStone.Launcher/RuntimeProtection.cs"
Push-Location $root
try {
Add-Type -IgnoreWarnings -WarningAction SilentlyContinue -ReferencedAssemblies System.Console,Microsoft.CodeAnalysis,Microsoft.CodeAnalysis.CSharp,System.Linq,System.Collections,System.Collections.Immutable,System.Reflection.Metadata -TypeDefinition @"
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
public static class BuildZh{
public static void Build(string[] refs,string[] src,string original,string dest,string root){
var opts=new CSharpParseOptions(LanguageVersion.Latest,preprocessorSymbols:new[]{"SOLOSTONE_INSTALLER","SOLOSTONE_PLUGIN","SOLOSTONE_RELEASE","ENGINE_SOURCE","NET48","NETFRAMEWORK"});
var trees=src.Select(f=>CSharpSyntaxTree.ParseText(File.ReadAllText(f),opts,f)).ToList();
trees.Add(CSharpSyntaxTree.ParseText("[assembly:System.Reflection.AssemblyVersion(\"1.0.0.0\")]",opts));
var c=CSharpCompilation.Create("SoloStone.Plugin",trees,refs.Select(f=>MetadataReference.CreateFromFile(f)),new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,optimizationLevel:OptimizationLevel.Release,deterministic:true));
var asm=System.Reflection.Assembly.Load(File.ReadAllBytes(original));
var names=asm.GetManifestResourceNames().Concat(new[]{"SoloStone.ZhNames.tsv"}).ToArray();
File.WriteAllLines(Path.Combine(root,"resources.txt"),names);
var resources=names.Select(n=>new ResourceDescription(n,()=>File.Exists(Path.Combine(root,"res",n))?File.OpenRead(Path.Combine(root,"res",n)):asm.GetManifestResourceStream(n),true));
using var stream=File.Create(dest);
var r=c.Emit(stream,manifestResources:resources);
File.WriteAllLines(Path.Combine(root,"compile.log"),r.Diagnostics.Select(x=>x.ToString()));
if(!r.Success)throw new Exception(string.Join("\n",r.Diagnostics.Where(x=>x.Severity==DiagnosticSeverity.Error).Take(5)));
Console.WriteLine("OK "+stream.Length+" bytes "+names.Length+" resources");}}
"@
$framework='C:/Windows/Microsoft.NET/Framework64/v4.0.30319'
$refs=foreach($n in 'System.ValueTuple','mscorlib','System','System.Core','System.Data','System.Net.Http','System.Xml','System.Xml.Linq','System.Runtime.Serialization','System.Numerics','System.IO.Compression','System.IO.Compression.FileSystem','System.Security','netstandard','System.Runtime','Microsoft.CSharp','System.Drawing','System.Web','System.Web.Extensions','System.Configuration') {if(Test-Path "$framework/$n.dll"){"$framework/$n.dll"}}
$refs+=foreach($ref in ([xml](Get-Content "$upstream/plugin/OfflineProbe.csproj" -Raw)).Project.ItemGroup.Reference){if($ref.HintPath){$ref.HintPath.Replace('$(GameReferences)',"$client/Hearthstone_Data/Managed").Replace('$(BepInExReferences)',"$client/BepInEx/core").Replace('$(SabberStoneCorePath)',"$client/BepInEx/plugins/SabberStoneCore.dll")}}
[BuildZh]::Build($refs,$src,$original,"$root/SoloStone.Plugin.dll",$root)






Write-Output "$root/SoloStone.Plugin.dll"
} finally {Pop-Location}
