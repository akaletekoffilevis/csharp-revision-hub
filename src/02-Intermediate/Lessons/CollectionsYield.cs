namespace Intermediate.Lessons;

public static class CollectionsYield
{
    // yield return example
    public static IEnumerable<int> FibonacciSeq(int count)
    {
        int a = 0, b = 1;
        for (int i = 0; i < count; i++) { yield return a; (a, b) = (b, a + b); }
    }

    public static void Run()
    {
        Console.WriteLine("\n--- Collections, IEnumerable, yield, IQueryable ---");
        Console.WriteLine("Fibonacci: " + string.Join(",", FibonacciSeq(8)));

        // IEnumerable vs IQueryable
        var list = new List<int> { 1, 2, 3, 4, 5 };
        IEnumerable<int> enumerable = list.Where(x => x > 2);
        Console.WriteLine("IEnumerable count: " + enumerable.Count());

        // Dictionary advanced
        var d = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 };
        Console.WriteLine($"TryGetValue b: {d.TryGetValue("b", out var v)} -> {v}");

        // SortedSet
        var ss = new SortedSet<int> { 3, 1, 2 };
        Console.WriteLine("SortedSet: " + string.Join(",", ss));

        // Queue/Stack
        var q = new Queue<string>(); q.Enqueue("first"); q.Enqueue("second");
        Console.WriteLine($"Queue dequeue: {q.Dequeue()}");
        var st = new Stack<string>(); st.Push("a"); st.Push("b");
        Console.WriteLine($"Stack pop: {st.Pop()}");
    }
}