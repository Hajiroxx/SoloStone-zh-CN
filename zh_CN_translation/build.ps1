param([Parameter(Mandatory)][string]$Client,[Parameter(Mandatory)][string]$Upstream,[Parameter(Mandatory)][string]$Original)
$ErrorActionPreference='Stop'
$client=(Resolve-Path $Client).Path
$upstream=(Resolve-Path $Upstream).Path
$original=(Resolve-Path $Original).Path
if((Get-FileHash $original).Hash -ne 'AFC1E55089857594E43622F069419BD0DA544AA5BE3EE65F16454BC57FF6E172'){throw "Expected original Windows 0.7.0 plugin"}
$root=Join-Path $PSScriptRoot ("build/"+[guid]::NewGuid())
New-Item -ItemType Directory -Path "$root/res" -Force|Out-Null
foreach($kind in 'Npc','Shop','Ui'){
 $folder=if($kind -eq 'Ui'){'ui-strings'}else{$kind.ToLowerInvariant()}
 foreach($f in Get-ChildItem "$PSScriptRoot/data/$folder/*.json"){Copy-Item $f.FullName "$root/res/SoloStone.$kind.$($f.Name)"}
}
$src=@(foreach($f in Get-ChildItem "$upstream/plugin" -Recurse -Filter *.cs){
 $rel=[IO.Path]::GetRelativePath("$upstream/plugin",$f.FullName)
 if($rel -match '^(obj|bin)[\\/]'){continue}
 $overlay="$PSScriptRoot/plugin/$rel"
 if(Test-Path $overlay){$overlay}else{$f.FullName}
})+"$upstream/installer/SoloStone.Launcher/Core.cs"+"$upstream/installer/SoloStone.Launcher/RuntimeProtection.cs"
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
var names=asm.GetManifestResourceNames();
File.WriteAllLines("resources.txt",names);
var resources=names.Select(n=>new ResourceDescription(n,()=>File.Exists(Path.Combine(root,"res",n))?File.OpenRead(Path.Combine(root,"res",n)):asm.GetManifestResourceStream(n),true));
using var stream=File.Create(dest);
var r=c.Emit(stream,manifestResources:resources);
File.WriteAllLines("compile.log",r.Diagnostics.Select(x=>x.ToString()));
if(!r.Success)throw new Exception(string.Join("\n",r.Diagnostics.Where(x=>x.Severity==DiagnosticSeverity.Error).Take(5)));
Console.WriteLine("OK "+stream.Length+" bytes "+names.Length+" resources");}}
"@
$framework='C:/Windows/Microsoft.NET/Framework64/v4.0.30319'
$refs=foreach($n in 'System.ValueTuple','mscorlib','System','System.Core','System.Data','System.Net.Http','System.Xml','System.Xml.Linq','System.Runtime.Serialization','System.Numerics','System.IO.Compression','System.IO.Compression.FileSystem','System.Security','netstandard','System.Runtime','Microsoft.CSharp','System.Drawing','System.Web','System.Web.Extensions','System.Configuration') {if(Test-Path "$framework/$n.dll"){"$framework/$n.dll"}}
$refs+=foreach($ref in ([xml](Get-Content "$upstream/plugin/OfflineProbe.csproj" -Raw)).Project.ItemGroup.Reference){if($ref.HintPath){$ref.HintPath.Replace('$(GameReferences)',"$client/Hearthstone_Data/Managed").Replace('$(BepInExReferences)',"$client/BepInEx/core").Replace('$(SabberStoneCorePath)',"$client/BepInEx/plugins/SabberStoneCore.dll")}}
[BuildZh]::Build($refs,$src,$original,"$root/SoloStone.Plugin.dll",$root)






Write-Output "$root/SoloStone.Plugin.dll"
} finally {Pop-Location}
