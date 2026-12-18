namespace Advanced.Lessons;

public record Person(string Name, int Age);
public record Employee(string Name, int Age, string Dept) : Person(Name, Age);

public static class Records
{
    public static void Run()
    {
        Console.WriteLine("\n--- Records ---");
        var p1 = new Person("Alice", 30);
        var p2 = p1 with { Age = 31 }; // non-destructive mutation
        Console.WriteLine(p1);
        Console.WriteLine(p2);
        Console.WriteLine($"Equals: {p1 == p2} (false), {p1 == new Person("Alice", 30)} (true)");

        // positional deconstruction
        var (name, age) = p1;
        Console.WriteLine($"deconstructed: {name}, {age}");
    }
}