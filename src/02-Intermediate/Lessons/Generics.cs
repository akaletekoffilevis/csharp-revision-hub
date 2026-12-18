namespace Intermediate.Lessons;

public static class Generics
{
    // Generic method
    public static T Max<T>(T a, T b) where T : IComparable<T>
        => a.CompareTo(b) >= 0 ? a : b;

    // Generic class
    public class Box<T>
    {
        public T Value { get; set; } = default!;
        public override string ToString() => $"Box<{typeof(T).Name}>: {Value}";
    }

    public static void Run()
    {
        Console.WriteLine("\n--- Generics ---");
        Console.WriteLine(Max(3, 7));
        Console.WriteLine(Max("apple", "banana"));
        var b = new Box<int> { Value = 42 };
        Console.WriteLine(b);
    }
}