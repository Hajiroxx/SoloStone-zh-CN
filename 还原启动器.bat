@echo off
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0zh_CN_translation\launcher.ps1" -Restore
if not errorlevel 1 echo OK
pause
