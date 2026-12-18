namespace Beginner.Exercises;

// Implement each method. They currently return a default so the project builds.
public static class Exercises
{
    // 1. Return the larger of two ints.
    public static int Max(int a, int b) => (a > b ) ? a : b; // TODO
    

    // 2. Return true if a string is a palindrome (ignore case).
    public static bool IsPalindrome(string s)  
    {
        if (s is null) return false;
        var t = s.ToLowerInvariant();
        return t == new string(t.Reverse().ToArray());
    }// TODO

    // 3. Sum all numbers in array; return 0 if null/empty.
    public static int SumArray(int[]? nums) => nums?.Sum() ?? 0; // TODO

    // 4. Count vowels (a,e,i,o,u) in a string (case-insensitive).
    public static int CountVowels(string s) => 0; // TODO

    // 5. Return factorial of n (n>=0). 0! = 1.
    public static long Factorial(int n) => 0; // TODO
}

public static class ExerciseRunner
{
    public static void RunAll()
    {
        Console.WriteLine("\n--- Exercises (your impl) ---");
        Check("Max(3,7)", Exercises.Max(3, 7), 7);
        Check("IsPalindrome(\"Level\")", Exercises.IsPalindrome("Level"), true);
        Check("SumArray([1,2,3])", Exercises.SumArray(new[] { 1, 2, 3 }), 6);
        Check("CountVowels(\"Hello\")", Exercises.CountVowels("Hello"), 2);
        Check("Factorial(5)", Exercises.Factorial(5), 120L);
    }

    static void Check<T>(string name, T actual, T expected)
    {
        Console.WriteLine($"{name}: got {actual}, expected {expected} -> {(Equals(actual, expected) ? "OK" : "FAIL")}");
    }
}