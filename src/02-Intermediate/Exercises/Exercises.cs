namespace Intermediate.Exercises;

public static class Exercises
{
    public static List<int> EvenSquaresDesc(List<int> nums) => new();
    public class MyStack<T>
    {
        public void Push(T item) { }
        public T Pop() => default!;
        public T Peek() => default!;
        public int Count => 0;
    }
    public static async Task<int> DoubleAfter(int ms) => 0;
    public static List<int> Flatten(List<List<int>> lists) => new();
    public static Dictionary<char, List<string>> GroupByFirstLetter(List<string> words) => new();
    public static char FirstUniqueChar(string s) => '\0';
    public class LruCache
    {
        public LruCache(int capacity) { }
        public int Get(int key) => -1;
        public void Put(int key, int value) { }
    }
    public static async Task<T> RetryAsync<T>(Func<Task<T>> func, int maxAttempts = 3) => default!;
    // new
    public static List<int> TopKFrequent(List<int> nums, int k) => new(); // TODO
    public static List<int> MergeSorted(List<int> a, List<int> b) => new(); // TODO
    public static List<int> RotateArray(List<int> nums, int k) => new(); // TODO
    public static Dictionary<string, List<string>> GroupAnagrams(List<string> words) => new(); // TODO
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
        cache.Put(3, 30);
        Console.WriteLine($"LruCache Get(2)={cache.Get(2)} (expected -1)");
        Console.WriteLine($"RetryAsync: {await Exercises.RetryAsync(async () => { await Task.Delay(10); return 42; })} (expected 42)");
        Console.WriteLine($"TopKFrequent: {string.Join(",", Exercises.TopKFrequent(new List<int> { 1, 1, 1, 2, 2, 3 }, 2))} (expected 1,2)");
        Console.WriteLine($"MergeSorted: {string.Join(",", Exercises.MergeSorted(new List<int> { 1, 3 }, new List<int> { 2, 4 }))} (expected 1,2,3,4)");
        Console.WriteLine($"RotateArray: {string.Join(",", Exercises.RotateArray(new List<int> { 1, 2, 3, 4, 5 }, 2))} (expected 4,5,1,2,3)");
        var ga = Exercises.GroupAnagrams(new List<string> { "eat", "tea", "tan", "ate", "nat", "bat" });
        Console.WriteLine($"GroupAnagrams groups: {ga.Count} (expected 3)");
    }
}