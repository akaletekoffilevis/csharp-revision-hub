namespace Intermediate.Lessons;

public static class Exceptions
{
    public static void Run()
    {
        Console.WriteLine("\n--- Exceptions ---");
        try
        {
            int zero = 0;
            var r = 10 / zero;
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Caught: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("finally runs always");
        }

        // custom exception
        try { Validate(-1); }
        catch (ArgumentException ex) { Console.WriteLine("Custom: " + ex.Message); }
    }

    static void Validate(int n)
    {
        if (n < 0) throw new ArgumentException("n must be >= 0");
    }
}