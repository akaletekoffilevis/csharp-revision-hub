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