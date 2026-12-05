@echo off
rem SoloStone 哈希同步（双击运行）
rem 自动同步 DLL 哈希到启动器校验文件，无需安装 Python。
chcp 65001 >nul
title SoloStone 哈希同步
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0sync_hash.ps1" %*
echo.
echo 按任意键关闭窗口...
pause >nul
