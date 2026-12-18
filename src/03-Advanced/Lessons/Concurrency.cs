using System.Threading.Channels;

namespace Advanced.Lessons;

public static class Concurrency
{
    public static async Task Run()
    {
        Console.WriteLine("\n--- Concurrency: Task, Parallel, Channels ---");

        // Parallel.For
        var sum = 0;
        Parallel.For(0, 1000, i => Interlocked.Add(ref sum, i));
        Console.WriteLine($"Parallel sum 0..999 = {sum}");

        // Task.Run
        var t = Task.Run(() => Enumerable.Range(1, 5).Sum());
        Console.WriteLine($"Task.Run sum 1..5 = {await t}");

        // Channel producer/consumer
        var ch = Channel.CreateUnbounded<int>();
        var producer = Task.Run(async () =>
        {
            for (int i = 0; i < 5; i++) { await ch.Writer.WriteAsync(i); await Task.Delay(10); }
            ch.Writer.Complete();
        });
        var consumer = Task.Run(async () =>
        {
            var collected = new List<int>();
            await foreach (var v in ch.Reader.ReadAllAsync()) collected.Add(v);
            return collected;
        });
        await Task.WhenAll(producer, consumer);
        Console.WriteLine($"Channel collected: {string.Join(",", consumer.Result)}");
    }
}