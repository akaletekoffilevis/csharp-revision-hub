namespace Beginner.Lessons;

public static class Basics
{
    public static void Run()
    {
        Console.WriteLine("\n--- Basics: variables, types, operators ---");

        // Value types
        int age = 25;
        double price = 19.99;
        bool isActive = true;
        char grade = 'A';

        // Reference types
        string name = "Alice";
        string? nullableName = null; // nullable reference type (NRT)

        Console.WriteLine($"name={name}, age={age}, price={price}, active={isActive}, grade={grade}");
        Console.WriteLine($"nullableName is null: {nullableName is null}");

        // Operators
        int a = 10, b = 3;
        Console.WriteLine($"a+b={a+b}, a-b={a-b}, a*b={a*b}, a/b={a/b}, a%b={a%b}");
        Console.WriteLine($"a==b: {a==b}, a!=b: {a!=b}, a>b: {a>b}");

        // String interpolation & verbatim
        Console.WriteLine($"Hello {name}, you are {age} years old.");
        string path = @"C:\Users\Alice\Documents";
        Console.WriteLine(path);

        // var inference
        var inferred = 42; // int
        Console.WriteLine($"inferred type value: {inferred}");

        // Constants
        const double Pi = 3.14159;
        Console.WriteLine($"Pi = {Pi}");
    }
}