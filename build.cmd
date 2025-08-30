@echo off
setlocal

set SCRIPT_DIR=%~dp0
powershell -NoProfile -ExecutionPolicy Bypass -File "%SCRIPT_DIR%build.ps1" %*

if %errorlevel% neq 0 (
  echo Build failed with exit code %errorlevel%.
  exit /b %errorlevel%
)

echo Build completed successfully.
exit /b 0
