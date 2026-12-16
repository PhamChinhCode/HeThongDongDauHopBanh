@echo off
rem Biên dịch TiaTool.exe (cần .NET Framework 4.x, có sẵn trong Windows)
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /platform:x64 /out:TiaTool.exe ^
  /r:"C:\Program Files\Siemens\Automation\Portal V16\PublicAPI\V16\Siemens.Engineering.dll" TiaTool.cs
