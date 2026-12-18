namespace Beginner.Exercises;

public static class Exercises
{
    // 1. Return the larger of two ints.
    public static int Max(int a, int b) => 0; // TODO

    // 2. Return true if a string is a palindrome (ignore case).
    public static bool IsPalindrome(string s) => false; // TODO

    // 3. Sum all numbers in array; return 0 if null/empty.
    public static int SumArray(int[]? nums) => 0; // TODO

    // 4. Count vowels (a,e,i,o,u) in a string (case-insensitive).
    public static int CountVowels(string s) => 0; // TODO

    // 5. Return factorial of n (n>=0). 0! = 1.
    public static long Factorial(int n) => 0; // TODO

    // 6. Reverse a string.
    public static string ReverseString(string s) => ""; // TODO

    // 7. Return true if n is prime.
    public static bool IsPrime(int n) => false; // TODO

    // 8. Count words in a sentence (split on spaces, ignore empties).
    public static int CountWords(string s) => 0; // TODO

    // 9. Return the nth Fibonacci number (F0=0, F1=1).
    public static long Fibonacci(int n) => 0; // TODO

    // 10. Remove duplicates from a list preserving order.
    public static List<int> DistinctPreserveOrder(List<int> input) => new(); // TODO

    // 11. FizzBuzz: return list of strings 1..n, "Fizz" mult3, "Buzz" mult5, "FizzBuzz" both.
    public static List<string> FizzBuzz(int n) => new(); // TODO

    // 12. Return min and max of array as tuple (0,0) if empty.
    public static (int min, int max) MinMax(int[] nums) => (0, 0); // TODO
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
    }

    static void Check<T>(string name, T actual, T expected)
    {
        Console.WriteLine($"{name}: got {actual}, expected {expected} -> {(Equals(actual, expected) ? "OK" : "FAIL")}");
    }
}