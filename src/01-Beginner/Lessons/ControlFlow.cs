namespace Beginner.Lessons;

public static class ControlFlow
{
    public static void Run()
    {
        Console.WriteLine("\n--- Control flow ---");

        int x = 7;
        if (x > 5) Console.WriteLine("x > 5");
        else if (x == 5) Console.WriteLine("x == 5");
        else Console.WriteLine("x < 5");

        // switch statement
        string day = "Mon";
        switch (day)
        {
            case "Mon": Console.WriteLine("Monday"); break;
            case "Fri": Console.WriteLine("Friday"); break;
            default: Console.WriteLine("Other"); break;
        }

        // switch expression
        string label = x switch
        {
            < 0 => "negative",
            0 => "zero",
            > 0 and < 10 => "small positive",
            _ => "big"
        };
        Console.WriteLine($"label={label}");

        // loops
        for (int i = 0; i < 3; i++) Console.Write($"{i} ");
        Console.WriteLine();

        int n = 0;
        while (n < 3) { Console.Write($"{n} "); n++; }
        Console.WriteLine();
        
        foreach (var c in "abc") Console.Write($"{c} ");
        Console.WriteLine();
    }
}