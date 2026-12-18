namespace Beginner.Lessons;

public enum Status { Pending, Active, Done }

public static class StringsEnums
{
    public static void Run()
    {
        Console.WriteLine("\n--- Strings, enums, nullable, tuples ---");
        string s = "  Hello, World!  ";
        Console.WriteLine($"Trim: '{s.Trim()}'");
        Console.WriteLine($"Contains 'World': {s.Contains("World")}");
        Console.WriteLine($"Replace: {s.Replace("World", "C#")}");
        Console.WriteLine($"Split: {string.Join("|", s.Split(','))}");

        // StringBuilder
        var sb = new System.Text.StringBuilder();
        sb.Append("a"); sb.Append("b"); sb.Append("c");
        Console.WriteLine($"StringBuilder: {sb}");

        // enum
        Status st = Status.Active;
        Console.WriteLine($"Status: {st} = {(int)st}");
        Console.WriteLine($"Is Active? {st == Status.Active}");

        // nullable
        int? n = null;
        Console.WriteLine($"n.HasValue: {n.HasValue}, n ?? 0 = {n ?? 0}");

        // tuple & deconstruction
        var t = (Name: "Alice", Age: 30);
        var (name, age) = t;
        Console.WriteLine($"tuple: {name}, {age}");

        // char checks
        Console.WriteLine($"char.IsDigit('5'): {char.IsDigit('5')}");
    }
}