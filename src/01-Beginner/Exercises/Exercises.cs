namespace Beginner.Exercises;

public static class Exercises
{
    public static int Max(int a, int b) => 0; // TODO
    public static bool IsPalindrome(string s) => false; // TODO
    public static int SumArray(int[]? nums) => 0; // TODO
    public static int CountVowels(string s) => 0; // TODO
    public static long Factorial(int n) => 0; // TODO
    public static string ReverseString(string s) => ""; // TODO
    public static bool IsPrime(int n) => false; // TODO
    public static int CountWords(string s) => 0; // TODO
    public static long Fibonacci(int n) => 0; // TODO
    public static List<int> DistinctPreserveOrder(List<int> input) => new(); // TODO
    public static List<string> FizzBuzz(int n) => new(); // TODO
    public static (int min, int max) MinMax(int[] nums) => (0, 0); // TODO
    // new
    public static string ReverseWords(string s) => ""; // TODO: reverse order of words
    public static int CountChar(string s, char c) => 0; // TODO: case-sensitive count
    public static int SumDigits(string s) => 0; // TODO: sum of digit chars
    public static bool IsAnagram(string a, string b) => false; // TODO
    public static string LongestWord(string s) => ""; // TODO
}

public static class ExerciseRunner
{
    public static void RunAll()
    {
        Console.WriteLine("\n--- Beginner exercises ---");
        Check("Max(3,7)", Exercises.Max(3, 7), 7);
        Check("IsPalindrome(\"Level\")", Exercises.IsPalindrome("Level"), true);
        Check("SumArray([1,2,3])", Exercises.SumArray(new[] { 1, 2, 3 }), 6);
        Check("CountVowels(\"Hello\")", Exercises.CountVowels("Hello"), 2);
        Check("Factorial(5)", Exercises.Factorial(5), 120L);
        Check("ReverseString(\"abc\")", Exercises.ReverseString("abc"), "cba");
        Check("IsPrime(17)", Exercises.IsPrime(17), true);
        Check("CountWords(\"a b  c\")", Exercises.CountWords("a b  c"), 3);
        Check("Fibonacci(7)", Exercises.Fibonacci(7), 13L);
        Check("DistinctPreserveOrder", Exercises.DistinctPreserveOrder(new List<int> { 1, 2, 1, 3 }), new List<int> { 1, 2, 3 });
        Check("FizzBuzz(5)[2]", Exercises.FizzBuzz(5).Count >= 3 ? Exercises.FizzBuzz(5)[2] : "", "Fizz");
        Check("MinMax", Exercises.MinMax(new[] { 3, 1, 9 }), (1, 9));
        Check("ReverseWords", Exercises.ReverseWords("hello world"), "world hello");
        Check("CountChar('l' in hello)", Exercises.CountChar("hello", 'l'), 2);
        Check("SumDigits(\"a1b2c3\")", Exercises.SumDigits("a1b2c3"), 6);
        Check("IsAnagram", Exercises.IsAnagram("listen", "silent"), true);
        Check("LongestWord", Exercises.LongestWord("the quick brown fox"), "quick");
    }

    static void Check<T>(string name, T actual, T expected)
    {
        Console.WriteLine($"{name}: got {actual}, expected {expected} -> {(Equals(actual, expected) ? "OK" : "FAIL")}");
    }
}