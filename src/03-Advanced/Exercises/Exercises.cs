namespace Advanced.Exercises;

public static class Exercises
{
    public static Func<int, int, int>? GetOp(char op) => null;
    public static string[] GetPropertyNames(Type t) => Array.Empty<string>();
    public static string Classify(int n) => "";
    public record Point(int X, int Y) { public double DistanceTo(Point other) => 0; }
    public static async Task<int> ParallelSumAsync(Func<Task<int>> a, Func<Task<int>> b) => 0;
    public class AtomicCounter { private int _v; public void Increment() { } public int Value => 0; }
    public static Func<int, int> Memoize(Func<int, int> f) => x => 0;
    public static async Task<List<int>> ProduceConsumeAsync(IEnumerable<int> items) => new();
    // new
    public static async Task<T> WithTimeout<T>(Task<T> task, TimeSpan timeout) => default!; // TODO
    public static IEnumerable<int> GenerateRange(int start, int count) => Enumerable.Empty<int>(); // TODO: yield
    public static int SafeDivide(int a, int b, out string? error) { error = null; return 0; } // TODO
    public static Dictionary<TKey, TValue> MergeDictionaries<TKey, TValue>(Dictionary<TKey, TValue> a, Dictionary<TKey, TValue> b) where TKey : notnull => new(); // TODO: b overrides a
}

public static class ExerciseRunner
{
    public static async Task RunAll()
    {
        Console.WriteLine("\n--- Advanced exercises ---");
        var add = Exercises.GetOp('+');
        Console.WriteLine($"GetOp('+')(2,3) = {add?.Invoke(2, 3)} (expected 5)");
        var props = Exercises.GetPropertyNames(typeof(Advanced.Lessons.Sample));
        Console.WriteLine($"Props: {string.Join(",", props)}");
        Console.WriteLine($"Classify(-1)={Exercises.Classify(-1)} (expected negative)");
        Console.WriteLine($"Classify(5)={Exercises.Classify(5)} (expected small)");
        Console.WriteLine($"Classify(100)={Exercises.Classify(100)} (expected large)");
        var p = new Exercises.Point(0, 0);
        Console.WriteLine($"Distance (3,4)={p.DistanceTo(new Exercises.Point(3, 4))} (expected 5)");
        Console.WriteLine($"ParallelSumAsync = {await Exercises.ParallelSumAsync(async () => { await Task.Delay(10); return 7; }, async () => { await Task.Delay(10); return 8; })} (expected 15)");
        var c = new Exercises.AtomicCounter();
        Parallel.For(0, 1000, _ => c.Increment());
        Console.WriteLine($"AtomicCounter after 1000 increments = {c.Value} (expected 1000)");
        var memo = Exercises.Memoize(x => { Console.WriteLine($"  computing {x}"); return x * x; });
        Console.WriteLine($"Memoize: {memo(4)}, {memo(4)} (second should not compute)");
        Console.WriteLine($"ProduceConsumeAsync: {string.Join(",", await Exercises.ProduceConsumeAsync(Enumerable.Range(1, 5)))} (expected 1,2,3,4,5)");
        // new
        try { Console.WriteLine($"WithTimeout (fast) = {await Exercises.WithTimeout(Task.FromResult(7), TimeSpan.FromSeconds(1))} (expected 7)"); }
        catch (Exception e) { Console.WriteLine($"WithTimeout threw: {e.GetType().Name}"); }
        Console.WriteLine($"GenerateRange(5,3): {string.Join(",", Exercises.GenerateRange(5, 3))} (expected 5,6,7)");
        Console.WriteLine($"SafeDivide(10,2) = {Exercises.SafeDivide(10, 2, out var err)} err={err} (expected 5, null)");
        var m = Exercises.MergeDictionaries(new Dictionary<string, int> { ["a"] = 1 }, new Dictionary<string, int> { ["a"] = 2, ["b"] = 3 });
        Console.WriteLine($"MergeDictionaries: a={m["a"]}, b={m["b"]} (expected 2,3)");
    }
}