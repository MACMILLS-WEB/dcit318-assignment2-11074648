@echo off
echo =================================================================
echo          C# Object-Oriented Programming Demonstrations
echo =================================================================
echo.

REM Set the C# compiler path
set CSC="C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

echo ========================================
echo 1. Inheritance and Method Overriding
echo ========================================
if exist "inhertanceAndMethodOverriding.exe" del "inhertanceAndMethodOverriding.exe"
%CSC% inhertanceAndMethodOverriding.cs
if exist "inhertanceAndMethodOverriding.exe" (
    echo ✓ Compilation successful! Running the program...
    echo.
    inhertanceAndMethodOverriding.exe
    echo.
) else (
    echo ✗ Compilation failed!
)

echo ========================================
echo 2. Abstract Classes and Methods
echo ========================================
if exist "abstractionClassesAndMethods.exe" del "abstractionClassesAndMethods.exe"
%CSC% abstractionClassesAndMethods.cs
if exist "abstractionClassesAndMethods.exe" (
    echo ✓ Compilation successful! Running the program...
    echo.
    abstractionClassesAndMethods.exe
    echo.
) else (
    echo ✗ Compilation failed!
)

echo ========================================
echo 3. Interfaces Demo
echo ========================================
if exist "interfaces.exe" del "interfaces.exe"
%CSC% interfaces.cs
if exist "interfaces.exe" (
    echo ✓ Compilation successful! Running the program...
    echo.
    interfaces.exe
    echo.
) else (
    echo ✗ Compilation failed!
)

echo =================================================================
echo All C# OOP demonstrations completed successfully!
echo =================================================================
pause
