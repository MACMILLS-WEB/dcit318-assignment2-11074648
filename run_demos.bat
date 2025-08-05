@echo off
echo Building and running C# OOP demonstrations...
echo.

REM Find the .NET Framework C# compiler
set CSC_PATH=""
for /f "tokens=*" %%i in ('powershell "Get-ChildItem -Path 'C:\Windows\Microsoft.NET\Framework*' -Recurse -Name 'csc.exe' -ErrorAction SilentlyContinue | Select-Object -First 1"') do set CSC_PATH=C:\Windows\Microsoft.NET\Framework64\%%i

if %CSC_PATH%=="" (
    echo .NET Framework C# compiler not found. Please install .NET Framework or .NET SDK.
    echo Download from: https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

echo Using C# compiler: %CSC_PATH%
echo.

echo ========================================
echo Running Inheritance and Method Overriding
echo ========================================
if exist "inhertanceAndMethodOverriding.exe" del "inhertanceAndMethodOverriding.exe"
%CSC_PATH% inhertanceAndMethodOverriding.cs
if exist "inhertanceAndMethodOverriding.exe" (
    echo Compilation successful! Running the program...
    echo.
    inhertanceAndMethodOverriding.exe
) else (
    echo Error: Could not compile inhertanceAndMethodOverriding.cs
    echo Please check the source code for syntax errors
)

echo.
echo ========================================
echo Running Abstract Classes and Methods
echo ========================================
if exist "abstractionClassesAndMethods.exe" del "abstractionClassesAndMethods.exe"
%CSC_PATH% abstractionClassesAndMethods.cs
if exist "abstractionClassesAndMethods.exe" (
    echo Compilation successful! Running the program...
    echo.
    abstractionClassesAndMethods.exe
) else (
    echo Error: Could not compile abstractionClassesAndMethods.cs
    echo Please check the source code for syntax errors
)

echo.
echo ========================================
echo Running Interfaces Demo
echo ========================================
if exist "interfaces.exe" del "interfaces.exe"
%CSC_PATH% interfaces.cs
if exist "interfaces.exe" (
    echo Compilation successful! Running the program...
    echo.
    interfaces.exe
) else (
    echo Error: Could not compile interfaces.cs
    echo Please check the source code for syntax errors
)

echo.
echo All demonstrations completed!
pause
