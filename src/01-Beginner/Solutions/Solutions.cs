namespace Beginner.Solutions;

public static class Solutions
{
    public static int Max(int a, int b) => a >= b ? a : b;
    public static bool IsPalindrome(string s)
    {
        if (s is null) return false;
        var t = s.ToLowerInvariant();
        return t == new string(t.Reverse().ToArray());
    }
    public static int SumArray(int[]? nums) => nums is null ? 0 : nums.Sum();
    public static int CountVowels(string s)
    {
        if (s is null) return 0;
        var vowels = "aeiou";
        return s.ToLowerInvariant().Count(c => vowels.Contains(c));
    }
    public static long Factorial(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
        long r = 1;
        for (int i = 2; i <= n; i++) r *= i;
        return r;
    }
}