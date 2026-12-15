@echo off
cd /d "%~dp0"
setlocal
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
"%CSC%" /nologo /platform:x64 /target:winexe /out:DualGray.exe DualGray.cs
if errorlevel 1 exit /b 1
"%CSC%" /nologo /platform:x64 /target:exe /r:System.Web.Extensions.dll /out:DualGrayCtl.exe DualGrayCtl.cs
exit /b %errorlevel%
