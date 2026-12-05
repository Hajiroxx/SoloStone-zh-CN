# -*- coding: utf-8 -*-
# SoloStone 哈希同步脚本（PowerShell 版，无需 Python 环境）
# 替换 BepInEx/plugins/SoloStone.Plugin.dll 后，运行本脚本自动同步启动器校验哈希。
# 说明：本脚本用“字符串精确替换”而非重写整个 JSON，以保持原文件格式完全不变。

param(
    [string]$DllPath = "",          # 手动指定 DLL 路径（可选）
    [switch]$DryRun                 # 只计算显示，不写入
)

$ErrorActionPreference = "Stop"
$DllRelative = "BepInEx/plugins/SoloStone.Plugin.dll"

function Find-SoloStoneDir {
    $local = $env:LOCALAPPDATA
    if ($local) {
        $candidate = Join-Path $local "SoloStone"
        if (Test-Path (Join-Path $candidate "install.json")) {
            return $candidate
        }
    }
    throw "找不到 %LOCALAPPDATA%\SoloStone\install.json，请手动传入 DLL 路径（-DllPath）"
}

function Get-DllPath {
    param([string]$InstallJsonPath, [string]$ExplicitDll)
    if ($ExplicitDll) {
        if (-not (Test-Path $ExplicitDll)) {
            throw "指定的 DLL 不存在: $ExplicitDll"
        }
        return (Resolve-Path $ExplicitDll).Path
    }
    $data = Get-Content $InstallJsonPath -Raw -Encoding UTF8 | ConvertFrom-Json
    $clientPath = $data.clientPath
    if (-not $clientPath) {
        throw "install.json 里没有 clientPath 字段"
    }
    $dllPath = Join-Path $clientPath ($DllRelative -replace '/', '\')
    if (-not (Test-Path $dllPath)) {
        throw "在 clientPath 下找不到 DLL: $dllPath"
    }
    return $dllPath
}

function Update-HashInFile {
    param([string]$Path, [string]$OldHash, [string]$NewHash)
    if (-not (Test-Path $Path)) {
        throw "文件不存在: $Path"
    }
    $content = [System.IO.File]::ReadAllText($Path)
    if ($OldHash -eq $NewHash) {
        Write-Host "  (已是最新，跳过) $Path"
        return
    }
    if (-not $content.Contains($OldHash)) {
        throw "在 $Path 中找不到旧哈希 $OldHash，可能文件结构已变化，请手动处理"
    }
    $content = $content.Replace($OldHash, $NewHash)
    # 以 UTF-8 无 BOM 写回，保持原文件编码不变
    $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText($Path, $content, $utf8NoBom)
    Write-Host "  已更新: $Path"
}

try {
    $solostoneDir = Find-SoloStoneDir
    $installJson = Join-Path $solostoneDir "install.json"
    $payloadJson = Join-Path $solostoneDir "app\payload.json"

    $dllPath = Get-DllPath -InstallJsonPath $installJson -ExplicitDll $DllPath
    $newHash = (Get-FileHash $dllPath -Algorithm SHA256).Hash.ToUpper()

    Write-Host "DLL 路径: $dllPath"
    Write-Host "新哈希:   $newHash"

    # 读取当前 install.json 里的旧哈希（从 pluginSha256 字段取）
    $oldData = Get-Content $installJson -Raw -Encoding UTF8 | ConvertFrom-Json
    $oldHash = $oldData.payload.pluginSha256

    if ($DryRun) {
        Write-Host ""
        Write-Host "[--DryRun] 仅计算，未写入任何文件。"
        exit 0
    }

    Write-Host ""
    Write-Host "正在同步哈希（旧值 $oldHash -> 新值 $newHash）:"
    Update-HashInFile -Path $installJson -OldHash $oldHash -NewHash $newHash
    Update-HashInFile -Path $payloadJson -OldHash $oldHash -NewHash $newHash

    Write-Host ""
    Write-Host "完成。可以启动 SoloStone 验证了。"
}
catch {
    Write-Host "错误: $_" -ForegroundColor Red
    exit 1
}
