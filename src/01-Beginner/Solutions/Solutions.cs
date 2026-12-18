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
    public static string ReverseString(string s) => new string(s.Reverse().ToArray());
    public static bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i * i <= n; i++) if (n % i == 0) return false;
        return true;
    }
    public static int CountWords(string s) => string.IsNullOrWhiteSpace(s) ? 0 : s.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
    public static long Fibonacci(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
        long a = 0, b = 1;
        for (int i = 0; i < n; i++) (a, b) = (b, a + b);
        return a;
    }
    public static List<int> DistinctPreserveOrder(List<int> input)
    {
        var seen = new HashSet<int>();
        var res = new List<int>();
        foreach (var x in input) if (seen.Add(x)) res.Add(x);
        return res;
    }
    public static List<string> FizzBuzz(int n)
    {
        var res = new List<string>();
        for (int i = 1; i <= n; i++)
            res.Add((i % 3 == 0, i % 5 == 0) switch
            {
                (true, true) => "FizzBuzz",
                (true, false) => "Fizz",
                (false, true) => "Buzz",
                _ => i.ToString()
            });
        return res;
    }
    public static (int min, int max) MinMax(int[] nums)
    {
        if (nums is null || nums.Length == 0) return (0, 0);
        return (nums.Min(), nums.Max());
    }
    public static string ReverseWords(string s) => string.Join(" ", s.Split(' ', StringSplitOptions.RemoveEmptyEntries).Reverse());
    public static int CountChar(string s, char c) => s.Count(ch => ch == c);
    public static int SumDigits(string s) => s.Where(char.IsDigit).Sum(c => c - '0');
    public static bool IsAnagram(string a, string b)
    {
        if (a is null || b is null) return false;
        return string.Concat(a.OrderBy(c => c)).SequenceEqual(b.OrderBy(c => c));
    }
    public static string LongestWord(string s) =>
        s.Split(' ', StringSplitOptions.RemoveEmptyEntries).OrderByDescending(w => w.Length).FirstOrDefault() ?? "";
}