@echo off
setlocal
title Journey Plus - Offline build
where.exe node.exe >nul 2>nul
if errorlevel 1 (
  echo Install Node.js 22 or newer, then reopen this file.
  pause
  exit /b 1
)
node.exe "%~dp0tools\choose.cjs"
if errorlevel 1 (
  echo Build stopped. Keep the output private.
  pause
  exit /b 1
)
pause
