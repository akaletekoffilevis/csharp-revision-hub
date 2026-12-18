namespace Advanced.Lessons;

public static class PatternMatching
{
    public static void Run()
    {
        Console.WriteLine("\n--- Pattern matching ---");
        object?[] values = { 42, "hello", 3.14, null, new int[] { 1, 2 } };
        foreach (var v in values) Console.WriteLine($"  {v} => {Describe(v)}");

        // list patterns (C# 11)
        int[] arr = { 1, 2, 3 };
        Console.WriteLine(arr is [1, .., 3] ? "starts 1 ends 3" : "no");
    }

    static string Describe(object? v) => v switch
    {
        null => "null",
        int i when i > 0 => $"positive int {i}",
        int i => $"int {i}",
        string s => $"string '{s}' (len {s.Length})",
        double d => $"double {d}",
        int[] a => $"int[] len {a.Length}",
        _ => "unknown"
    };
}