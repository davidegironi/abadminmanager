@echo off
setlocal
set "SCRIPT_DIR=%~dp0"
set "VSSDK_ROOT=%~1"
if not defined VSSDK_ROOT set "VSSDK_ROOT=%SCRIPT_DIR%..\.."
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%SCRIPT_DIR%Stage-AvioBrainBinaries.ps1" -VssdkRoot "%VSSDK_ROOT%" -OutputDirectory "%SCRIPT_DIR%packages\AvioBrainBinaries"
exit /b %ERRORLEVEL%
