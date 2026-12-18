namespace Intermediate.Exercises;

public static class Exercises
{
    // 1. Given a list of ints, return only even numbers squared, sorted desc.
    public static List<int> EvenSquaresDesc(List<int> nums) => new(); // TODO

    // 2. Implement a generic Stack<T> with Push/Pop/Peek/Count.
    public class MyStack<T>
    {
        public void Push(T item) { } // TODO
        public T Pop() => default!; // TODO
        public T Peek() => default!; // TODO
        public int Count => 0; // TODO
    }

    // 3. Async: delay ms then return ms*2.
    public static async Task<int> DoubleAfter(int ms) => 0; // TODO

    // 4. Flatten a list of lists into one list.
    public static List<int> Flatten(List<List<int>> lists) => new(); // TODO

    // 5. Group words by first letter, return Dictionary<char,List<string>>.
    public static Dictionary<char, List<string>> GroupByFirstLetter(List<string> words) => new(); // TODO

    // 6. Return the first non-repeating character in a string, or '\0' if none.
    public static char FirstUniqueChar(string s) => '\0'; // TODO

    // 7. Implement a simple LRU cache (capacity) with Get/Put.
    public class LruCache
    {
        public LruCache(int capacity) { } // TODO
        public int Get(int key) => -1; // TODO
        public void Put(int key, int value) { } // TODO
    }

    // 8. Async retry: call func up to 3 times until success.
    public static async Task<T> RetryAsync<T>(Func<Task<T>> func, int maxAttempts = 3) => default!; // TODO
}

public static class ExerciseRunner
{
    public static async Task RunAll()
    {
        Console.WriteLine("\n--- Intermediate exercises ---");
        var r1 = Exercises.EvenSquaresDesc(new List<int> { 1, 2, 3, 4 });
        Console.WriteLine($"EvenSquaresDesc: {string.Join(",", r1)} (expected 16,4)");

        var st = new Exercises.MyStack<int>();
        st.Push(1); st.Push(2);
        Console.WriteLine($"Peek={st.Peek()}, Count={st.Count} (expected 2,2)");
        Console.WriteLine($"Pop={st.Pop()}, Count={st.Count} (expected 2,1)");

        Console.WriteLine($"DoubleAfter(50)={await Exercises.DoubleAfter(50)} (expected 100)");

        Console.WriteLine($"Flatten: {string.Join(",", Exercises.Flatten(new List<List<int>> { new() { 1, 2 }, new() { 3 } }))} (expected 1,2,3)");

        var g = Exercises.GroupByFirstLetter(new List<string> { "apple", "apricot", "banana" });
        Console.WriteLine($"GroupByFirstLetter keys: {string.Join(",", g.Keys)} (expected a,b)");

        Console.WriteLine($"FirstUniqueChar(\"leetcode\") = '{Exercises.FirstUniqueChar("leetcode")}' (expected l)");

        var cache = new Exercises.LruCache(2);
        cache.Put(1, 10); cache.Put(2, 20);
        Console.WriteLine($"LruCache Get(1)={cache.Get(1)} (expected 10)");
        cache.Put(3, 30); // evicts 2
        Console.WriteLine($"LruCache Get(2)={cache.Get(2)} (expected -1)");

        Console.WriteLine($"RetryAsync: {await Exercises.RetryAsync(async () => { await Task.Delay(10); return 42; })} (expected 42)");
    }
}