namespace Beginner.Lessons;

public static class ArraysCollections
{
    public static void Run()
    {
        Console.WriteLine("\n--- Arrays & collections ---");

        int[] arr = { 1, 2, 3 };
        Console.WriteLine($"arr[1]={arr[1]}, length={arr.Length}");

        // List<T>
        var list = new List<int> { 10, 20, 30 };
        list.Add(40);
        list.Remove(20);
        Console.WriteLine($"list: {string.Join(",", list)}");

        // Dictionary
        var dict = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 };
        dict["c"] = 3;
        foreach (var kv in dict) Console.WriteLine($"{kv.Key}={kv.Value}");

        // HashSet
        var set = new HashSet<int> { 1, 2, 2, 3 };
        Console.WriteLine($"set count (unique): {set.Count}");
    }
}