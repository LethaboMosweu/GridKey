@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo Missing 64-bit .NET Framework C# compiler.
  exit /b 1
)
if not exist bin mkdir bin
"%CSC%" /nologo /codepage:65001 /target:winexe /win32icon:GridKey.ico /out:bin\GridKey.exe GridKey.cs || exit /b 1
if /i "%~1"=="test" (
  "%CSC%" /nologo /codepage:65001 /main:Check /out:bin\Tests.exe GridKey.cs Tests.cs || exit /b 1
  bin\Tests.exe || exit /b 1
)
