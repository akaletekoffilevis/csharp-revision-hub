namespace Intermediate.Lessons;

public static class StringExtensions
{
    public static bool IsNullOrEmptyExt(this string? s) => string.IsNullOrEmpty(s);
    public static string Truncate(this string s, int max) => s.Length <= max ? s : s[..max] + "...";
}

public static class ExtensionMethods
{
    public static void Run()
    {
        Console.WriteLine("\n--- Extension methods & lambda ---");
        string? s = null;
        Console.WriteLine($"IsNullOrEmpty: {s.IsNullOrEmptyExt()}");
        Console.WriteLine($"Truncate: {"Hello World".Truncate(5)}");

        // Func composition
        Func<int, int> doubleIt = x => x * 2;
        Func<int, int> inc = x => x + 1;
        Console.WriteLine($"compose: {doubleIt(inc(3))}");

        // events
        var pub = new SimplePublisher();
        pub.OnMessage += m => Console.WriteLine($"event received: {m}");
        pub.Raise("hi");
    }
}

public class SimplePublisher
{
    public event Action<string>? OnMessage;
    public void Raise(string m) => OnMessage?.Invoke(m);
}