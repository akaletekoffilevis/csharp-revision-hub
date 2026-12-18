namespace Beginner.Lessons;

public static class MethodsAdvanced
{
    // out
    public static bool TryParseInt(string s, out int value)
    {
        return int.TryParse(s, out value);
    }

    // ref
    public static void Swap(ref int a, ref int b) { (a, b) = (b, a); }

    // optional + params
    public static string Format(string name, int age = 0, params string[] tags)
        => $"{name} ({age}) [{string.Join(",", tags)}]";

    public static void Run()
    {
        Console.WriteLine("\n--- Methods advanced: out, ref, optional, params ---");
        if (TryParseInt("42", out var v)) Console.WriteLine($"parsed: {v}");

        int x = 1, y = 2; Swap(ref x, ref y);
        Console.WriteLine($"swapped: x={x}, y={y}");

        Console.WriteLine(Format("Alice", 30, "dev", "fr"));
        Console.WriteLine(Format("Bob"));

        // local function
        int Square(int n) => n * n;
        Console.WriteLine($"local func Square(5)={Square(5)}");

        // yield (IEnumerable)
        foreach (var n in Range(1, 4)) Console.Write($"{n} ");
        Console.WriteLine();
    }

    public static IEnumerable<int> Range(int start, int count)
    {
        for (int i = 0; i < count; i++) yield return start + i;
    }
}