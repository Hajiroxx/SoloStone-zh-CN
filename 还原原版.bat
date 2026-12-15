@echo off
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0zh_CN_translation\install.ps1" -Restore
set "result=%errorlevel%"
pause
exit /b %result%
