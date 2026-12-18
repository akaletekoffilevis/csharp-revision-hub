namespace Intermediate.Lessons;

public static class Linq
{
    public static void Run()
    {
        Console.WriteLine("\n--- LINQ ---");
        int[] nums = { 1, 2, 3, 4, 5, 6 };

        var evens = nums.Where(n => n % 2 == 0).Select(n => n * 10).ToList();
        Console.WriteLine("evens*10: " + string.Join(",", evens));

        var sum = nums.Sum();
        var max = nums.Max();
        Console.WriteLine($"sum={sum}, max={max}");

        // GroupBy
        var words = new[] { "apple", "apricot", "banana", "blueberry" };
        var groups = words.GroupBy(w => w[0]);
        foreach (var g in groups) Console.WriteLine($"{g.Key}: {string.Join(",", g)}");

        // Query syntax
        var q = from n in nums where n > 2 orderby n descending select n;
        Console.WriteLine("query: " + string.Join(",", q));
    }
}