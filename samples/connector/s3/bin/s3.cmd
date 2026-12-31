@echo off
setlocal
set "PYTHONUTF8=1"
where py >nul 2>&1
if errorlevel 1 goto langsung
py -3 "%~dp0s3" %*
exit /b %ERRORLEVEL%
:langsung
python "%~dp0s3" %*
exit /b %ERRORLEVEL%
