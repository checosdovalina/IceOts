@echo off
setlocal
net session >nul 2>&1
if errorlevel 1 (
  echo Ejecute este archivo como Administrador: clic derecho - Ejecutar como administrador.
  pause
  exit /b 1
)
cd /d "%~dp0"
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install-OtsEval.ps1" %*
set ERR=%ERRORLEVEL%
if not "%ERR%"=="0" pause
exit /b %ERR%
