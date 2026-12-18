namespace Intermediate.Lessons;

public static class AsyncAwait
{
    public static async Task Run()
    {
        Console.WriteLine("\n--- Async/await ---");
        Console.WriteLine("Starting...");
        var result = await FetchAsync("data");
        Console.WriteLine($"Got: {result}");

        // Task.WhenAll
        var tasks = new[] { DelayAsync(100), DelayAsync(200) };
        await Task.WhenAll(tasks);
        Console.WriteLine("All done");

        // CancellationToken
        using var cts = new CancellationTokenSource(50);
        try { await Task.Delay(1000, cts.Token); }
        catch (TaskCanceledException) { Console.WriteLine("Cancelled!"); }
    }

    static async Task<string> FetchAsync(string key)
    {
        await Task.Delay(100);
        return $"value-for-{key}";
    }
    static async Task DelayAsync(int ms) => await Task.Delay(ms);
}