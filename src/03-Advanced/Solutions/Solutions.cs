using System.Threading.Channels;

namespace Advanced.Solutions;

public static class Solutions
{
    public static Func<int, int, int>? GetOp(char op) => op switch
    {
        '+' => (a, b) => a + b,
        '-' => (a, b) => a - b,
        '*' => (a, b) => a * b,
        '/' => (a, b) => a / b,
        _ => null
    };

    public static string[] GetPropertyNames(Type t) => t.GetProperties().Select(p => p.Name).ToArray();

    public static string Classify(int n) => n switch
    {
        < 0 => "negative",
        0 => "zero",
        >= 1 and <= 9 => "small",
        _ => "large"
    };
}

public record Point(int X, int Y)
{
    public double DistanceTo(Point other) =>
        Math.Sqrt(Math.Pow(X - other.X, 2) + Math.Pow(Y - other.Y, 2));
}

public static class AdvancedSolutions
{
    public static async Task<int> ParallelSumAsync(Func<Task<int>> a, Func<Task<int>> b)
    {
        var ra = a(); var rb = b();
        await Task.WhenAll(ra, rb);
        return await ra + await rb;
    }

    public class AtomicCounter
    {
        private int _v;
        public void Increment() => Interlocked.Increment(ref _v);
        public int Value => _v;
    }

    public static Func<int, int> Memoize(Func<int, int> f)
    {
        var cache = new Dictionary<int, int>();
        return x => { if (!cache.TryGetValue(x, out var r)) { r = f(x); cache[x] = r; } return r; };
    }

    public static async Task<List<int>> ProduceConsumeAsync(IEnumerable<int> items)
    {
        var ch = Channel.CreateUnbounded<int>();
        var producer = Task.Run(async () => { foreach (var i in items) await ch.Writer.WriteAsync(i); ch.Writer.Complete(); });
        var collected = new List<int>();
        await foreach (var v in ch.Reader.ReadAllAsync()) collected.Add(v);
        await producer;
        return collected;
    }
}