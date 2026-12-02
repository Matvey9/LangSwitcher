@echo off
setlocal
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe

rem Close the running copy, otherwise LangSwitcher.exe cannot be overwritten.
taskkill /im LangSwitcher.exe /f >nul 2>&1

"%CSC%" /nologo /codepage:65001 /target:winexe /optimize+ /out:LangSwitcher.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll *.cs
if errorlevel 1 (
    echo Build FAILED.
    exit /b 1
)
echo Built LangSwitcher.exe

rem Start the new version.
start "" "%~dp0LangSwitcher.exe"
