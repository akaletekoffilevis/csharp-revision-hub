namespace Advanced.Exercises;

public static class Exercises
{
    // 1. Implement a delegate-based calculator: given op char (+,-,*,/) return result.
    public static Func<int, int, int>? GetOp(char op) => null; // TODO

    // 2. Use reflection to get all public property names of a type.
    public static string[] GetPropertyNames(Type t) => Array.Empty<string>(); // TODO

    // 3. Pattern: classify a number: negative/zero/positive-small(1..9)/positive-large.
    public static string Classify(int n) => ""; // TODO

    // 4. Record: create a record Point(int X,int Y) with method DistanceTo(Point other).
    public record Point(int X, int Y)
    {
        public double DistanceTo(Point other) => 0; // TODO
    }

    // 5. Run two tasks in parallel and return their sum.
    public static async Task<int> ParallelSumAsync(Func<Task<int>> a, Func<Task<int>> b) => 0; // TODO

    // 6. Implement a thread-safe counter using Interlocked.
    public class AtomicCounter
    {
        private int _v;
        public void Increment() { } // TODO
        public int Value => 0; // TODO
    }

    // 7. Memoize a Func<int,int> (cache results).
    public static Func<int, int> Memoize(Func<int, int> f) => x => 0; // TODO

    // 8. Implement a simple producer/consumer using Channel<int>, return collected list.
    public static async Task<List<int>> ProduceConsumeAsync(IEnumerable<int> items) => new(); // TODO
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
    }
}