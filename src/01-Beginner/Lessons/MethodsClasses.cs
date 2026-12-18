namespace Beginner.Lessons;

public class Person
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public string Greet() => $"Hi, I'm {Name}, {Age}.";
}

public static class MethodsClasses
{
    public static void Run()
    {
        Console.WriteLine("\n--- Methods & classes ---");

        var p = new Person { Name = "Bob", Age = 30 };
        Console.WriteLine(p.Greet());

        // method overloading
        Console.WriteLine(Add(1, 2));
        Console.WriteLine(Add(1.5, 2.5));

        // params
        Console.WriteLine(Sum(1, 2, 3, 4));

        // optional params
        Console.WriteLine(Greet("Alice"));
        Console.WriteLine(Greet("Bob", "Hi"));
    }

    static int Add(int a, int b) => a + b;
    static double Add(double a, double b) => a + b;
    static int Sum(params int[] nums) => nums.Sum();
    static string Greet(string name, string greeting = "Hello") => $"{greeting}, {name}!";
}