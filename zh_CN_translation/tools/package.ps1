#requires -Version 7.0
param(
    [Parameter(Mandatory)][string]$Client,
    [Parameter(Mandatory)][string]$Upstream,
    [Parameter(Mandatory)][string]$Output
)
$ErrorActionPreference='Stop'
$base=Split-Path $PSScriptRoot
$repo=Split-Path $base
$dest=$ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Output)
if([IO.Path]::GetExtension($dest) -ne '.zip' -or (Test-Path -LiteralPath $dest)){throw '请指定未使用的 ZIP 路径。'}
$dll="$repo/SoloStone.Plugin.dll"
$hash=(Get-FileHash -LiteralPath $dll).Hash
foreach($path in "$base/install.ps1","$repo/README.md"){
    if(![IO.File]::ReadAllText($path).Contains($hash)){throw "请更新插件校验值 $path"}
}
node "$PSScriptRoot/audit.cjs" $Upstream
if($LASTEXITCODE -ne 0){throw '数据检查失败。'}
$review=Get-Content "$base/build/audit/review.json" -Raw | ConvertFrom-Json -AsHashtable
if($review.missing.Count -or $review.terms.Count -or $review.unmappedRecipeCards.Count){throw '请先检查 review.json。'}
& "$PSScriptRoot/test.ps1" -Dll $dll -Client $Client

$stage=Join-Path "$base/build" ("package-"+[guid]::NewGuid())
$paths=@(
  'SoloStone.Plugin.dll','README.md','CHANGELOG.md','CREDITS.md','GUIDES.md','测试清单.md',
  'LICENSE','LICENSE-ADDITIONAL-PERMISSION.md','NOTICE',
  '安装汉化.bat','汉化管理.bat','汉化启动器.bat','还原启动器.bat','还原原版.bat'
)
foreach($f in 'README.md','menu.ps1','install.ps1','launcher.ps1','launcher-zh.json','terms.json',
              'sync_hash.bat','sync_hash.ps1','build.ps1','ZhCardNames.cs',
              'tools/audit.cjs','tools/test.ps1','tools/test-install.ps1','tools/package.ps1'){
    $paths+="zh_CN_translation/$f"
}
foreach($f in Get-ChildItem -LiteralPath "$base/plugin","$base/data" -Recurse -File) {
    if($f.Extension -notin '.cs','.json','.tsv'){throw "意外文件 $f"}
    $paths+=[IO.Path]::GetRelativePath($repo,$f.FullName).Replace('\','/')
}
$checks=foreach($name in ($paths | Sort-Object)){
    $src=Get-Item -LiteralPath "$repo/$name"
    if($src.Attributes -band [IO.FileAttributes]::ReparsePoint){throw "跳过链接 $name"}
    $file=Join-Path $stage $name
    [void][IO.Directory]::CreateDirectory((Split-Path $file))
    [IO.File]::Copy($src.FullName,$file)
    "$((Get-FileHash -LiteralPath $file).Hash)  $name"
}
$checks | Set-Content -LiteralPath "$stage/SHA256SUMS.txt" -Encoding utf8
[IO.Compression.ZipFile]::CreateFromDirectory($stage,$dest,[IO.Compression.CompressionLevel]::Optimal,$false,[Text.Encoding]::UTF8)
Get-FileHash -LiteralPath $dest | Format-List
