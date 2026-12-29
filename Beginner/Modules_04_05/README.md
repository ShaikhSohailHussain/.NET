
# C# Learning Project — Modules 4 and 5

**Target framework:** .NET Framework 4.7.2  
**Language version:** C# 7.3  
**Project type:** Console application

This project contains separate, commented C# source files for the requested topics.

## Open and run

1. Extract the ZIP file.
2. Open `CSharpLearningProject.sln` in Visual Studio.
3. Ensure the .NET Framework 4.7.2 Developer Pack is installed.
4. Set `CSharpLearningProject` as the startup project.
5. Build the solution and run with **F5** or **Ctrl+F5**.

You can also open the `.csproj` directly.

## Module 4 — Methods and functions

`Module04_Methods/MethodExamples.cs` demonstrates:

- Creating and calling methods
- Parameters and return types
- `void` methods
- Named arguments
- Optional parameters
- `ref` and `out`
- Method overloading
- Static methods
- Expression-bodied members
- Recursion and the base case

## Module 5 — Object-Oriented Programming

The `Module05_OOP` folder demonstrates:

- Classes, objects, fields and properties
- Instance constructors and static constructors
- Access modifiers: public, private, protected and internal
- Encapsulation
- Inheritance and polymorphism
- Abstract classes and abstraction
- Interfaces
- Method overriding (`override`) and method hiding (`new`)
- Virtual methods
- Sealed classes
- Partial classes
- `this` and `base`

## Suggested learning order

1. Run the application and observe the console output.
2. Open `MethodExamples.cs`; change method arguments and run again.
3. Open `Customer.cs`; try to access its private fields from `Program.cs` and observe the compiler error.
4. Compare `Person.GetRoleDescription()` with the overrides in `Employee` and `Manager`.
5. Compare `Describe()` when called through a `Person` reference and a `Manager` reference. This demonstrates method hiding.
6. Add another class implementing `IOrderService`.
7. Add another concrete class derived from `Payment`.

## Notes

- The examples are educational and intentionally small.
- The project uses syntax supported by C# 7.3 and .NET Framework 4.7.2.
- A static class is implicitly abstract and sealed; it cannot be instantiated or inherited.
- An interface defines a contract. The implementing class supplies the method body.
- `ref` requires the caller to initialize the variable first. `out` requires the method to assign it before returning.
- Physical database and production architecture concerns are outside the scope of this C# learning project.
