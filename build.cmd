@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /r:System.Web.Extensions.dll /out:BundleDeck.exe Server.cs
if errorlevel 1 pause
