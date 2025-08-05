# C# Object-Oriented Programming Demonstrations

This repository contains three C# console applications demonstrating different aspects of object-oriented programming.

## Prerequisites

- .NET SDK (Download from https://dotnet.microsoft.com/download)
- Visual Studio, Visual Studio Code, or any C# IDE

## Applications

### 1. Inheritance and Method Overriding (`inhertanceAndMethodOverriding.cs`)

Demonstrates:

- Base class `Animal` with virtual method `MakeSound()`
- Derived classes `Dog` and `Cat` that override `MakeSound()`
- Polymorphism using base class references

**Features:**

- Basic inheritance
- Method overriding with `virtual` and `override` keywords
- Polymorphic behavior demonstration

### 2. Abstract Classes and Methods (`abstractionClassesAndMethods.cs`)

Demonstrates:

- Abstract class `Shape` with abstract method `GetArea()`
- Concrete classes `Circle` and `Rectangle` implementing `GetArea()`
- Polymorphism with abstract classes

**Features:**

- Abstract classes and methods
- Concrete implementations of abstract methods
- Mathematical calculations (circle and rectangle areas)

### 3. Interfaces (`interfaces.cs`)

Demonstrates:

- Interface `IMovable` with `Move()` method
- Interface `IStartable` with `Start()` and `Stop()` methods
- Classes implementing single and multiple interfaces
- Interface polymorphism

**Features:**

- Interface definition and implementation
- Multiple interface implementation
- Interface polymorphism
- State management in implementing classes

## How to Run

### Option 1: Using .NET CLI

```bash
# Compile and run each application
dotnet run --project inhertanceAndMethodOverriding.cs
dotnet run --project abstractionClassesAndMethods.cs
dotnet run --project interfaces.cs
```

### Option 2: Using Visual Studio

1. Open Visual Studio
2. Create a new Console Application project
3. Replace the Program.cs content with the content from any of the three files
4. Build and run the project

### Option 3: Using Command Line (if .NET Framework is available)

```cmd
# Compile
csc inhertanceAndMethodOverriding.cs
csc abstractionClassesAndMethods.cs
csc interfaces.cs

# Run
inhertanceAndMethodOverriding.exe
abstractionClassesAndMethods.exe
interfaces.exe
```

## Expected Output

### Inheritance and Method Overriding

```
=== Inheritance and Method Overriding Demo ===
Animal says:
Some generic sound
Dog says:
Bark
Cat says:
Meow

=== Polymorphism Demo ===
Some generic sound
Bark
Meow
```

### Abstract Classes and Methods

```
=== Abstract Classes and Methods Demo ===
Shape Areas:
Circle with radius 5:
Area: 78.54

Rectangle with width 4 and height 6:
Area: 24.00

=== Polymorphism with Abstract Classes ===
Circle with radius 3:
Area: 28.27

Rectangle with width 2.5 and height 4:
Area: 10.00
```

### Interfaces

```
=== Interfaces Demo ===
Car Demo:
Car cannot move - engine is not running
Car engine started
Car is moving
Car engine stopped

Bicycle Demo:
Bicycle is moving

Airplane Demo:
Airplane cannot fly - engines are not running
Airplane engines started
Airplane is flying
Airplane engines stopped

=== Interface Polymorphism Demo ===
All movable objects:
Car cannot move - engine is not running
Bicycle is moving
Airplane cannot fly - engines are not running

=== Multiple Interface Implementation Demo ===
Starting all engines:
Car engine started
Airplane engines started

Moving all objects after starting:
Car is moving
Bicycle is moving
Airplane is flying
```

## Key Concepts Demonstrated

1. **Inheritance**: Creating derived classes that inherit from base classes
2. **Method Overriding**: Using `virtual` and `override` keywords to change behavior in derived classes
3. **Abstract Classes**: Classes that cannot be instantiated and may contain abstract methods
4. **Interfaces**: Contracts that define what methods a class must implement
5. **Polymorphism**: Using base class or interface references to work with derived class objects
6. **Multiple Interface Implementation**: A class implementing multiple interfaces
