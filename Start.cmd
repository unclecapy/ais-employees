@echo off
cd /d "%~dp0"
dotnet run --project Employees
if errorlevel 1 pause
