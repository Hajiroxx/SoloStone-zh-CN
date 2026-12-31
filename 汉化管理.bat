@echo off
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0zh_CN_translation\menu.ps1"
set "result=%errorlevel%"
exit /b %result%
