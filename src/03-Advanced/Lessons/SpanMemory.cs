namespace Advanced.Lessons;

public static class SpanMemory
{
    public static void Run()
    {
        Console.WriteLine("\n--- Span<T> / Memory<T> ---");
        int[] arr = { 1, 2, 3, 4, 5 };
        Span<int> span = arr.AsSpan(1, 3); // [2,3,4]
        span[0] = 99; // mutates original
        Console.WriteLine("arr: " + string.Join(",", arr));

        ReadOnlySpan<char> text = "Hello, World!".AsSpan();
        Console.WriteLine("Slice: " + text.Slice(7, 5).ToString());

        // stackalloc
        Span<int> stack = stackalloc int[4];
        for (int i = 0; i < stack.Length; i++) stack[i] = i * i;
        Console.WriteLine("stack: " + string.Join(",", stack.ToArray()));
    }
}