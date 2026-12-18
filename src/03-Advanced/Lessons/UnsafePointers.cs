namespace Advanced.Lessons;

public static class UnsafePointers
{
    public static void Run()
    {
        Console.WriteLine("\n--- Unsafe code & pointers ---");
        unsafe
        {
            int x = 42;
            int* p = &x;
            Console.WriteLine($"x={x}, *p={*p}, address={(long)p:X}");
            *p = 100;
            Console.WriteLine($"after *p=100, x={x}");

            Span<int> span = stackalloc int[4];
            for (int i = 0; i < span.Length; i++) span[i] = i * 10;
            Console.WriteLine("stackalloc span: " + string.Join(",", span.ToArray()));

            var arr = new int[] { 1, 2, 3 };
            fixed (int* pa = arr)
            {
                Console.WriteLine($"fixed arr[1] via pointer: {pa[1]}");
            }
        }
    }
}