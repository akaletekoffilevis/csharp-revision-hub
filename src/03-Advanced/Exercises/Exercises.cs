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
        await Task.CompletedTask;
    }
}